using System.Collections;
using CBuilding.Abilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CBuilding.UI
{
    /// <summary>
    /// GS-16 — one ability circle: white vector icon on black disc, class-colored
    /// ring, clockwise radial cooldown mask, ready-pulse juice, charge pips/counter.
    ///
    /// Driven exclusively by AbilityBarController routing AbilityController's
    /// OnCooldownUpdated / OnChargesUpdated owner events (GS-9.5 mirror). Refunds
    /// and ReduceAllActive mid-cooldown simply produce a new event, which restarts
    /// the local animation at the corrected remaining time.
    ///
    /// Setup (prefab, back to front):
    ///   - "Ring":         circle outline sprite (colored by class at bind)
    ///   - "Disc":         solid black circle Image
    ///   - "Icon":         Image (sprite auto-pulled from AbilityDataSO.icon)
    ///   - "CooldownMask": circle Image, Type = Filled, Radial 360, Origin = Top,
    ///                     Clockwise = ON. fillAmount 1 -> 0 wipes away clockwise.
    ///   - "PulseRing":    duplicate of Ring, inactive by default
    ///   - "Pips":         up to N tiny squares, bottom-right exterior
    ///   - "Counter":      tiny TMP cyber-font text, bottom-right exterior
    /// </summary>
    public class AbilitySlotWidget : MonoBehaviour
    {
        [Header("Visuals")]
        [SerializeField] private Image ring;
        [SerializeField] private Image icon;
        [SerializeField] private Image cooldownMask;
        [SerializeField] private Image pulseRing;

        [Header("Custom Data (charges/stacks)")]
        [SerializeField] private Image[] stackPips;      // used when count fits the pip row
        [SerializeField] private TMP_Text stackCounter;  // fallback tiny cyber-font counter

        [Header("Juice")]
        [SerializeField] private float pulseDuration = 0.35f;
        [SerializeField] private float pulseScale = 1.55f;

        private Coroutine cooldownRoutine;
        private Coroutine pulseRoutine;
        private bool isCooling;
        private bool showCharges;

        public void Setup(AbilityDataSO data, Color classColor)
        {
            ring.color = classColor;
            icon.color = UIPalette.IconWhite;
            cooldownMask.color = UIPalette.CooldownMask;
            cooldownMask.fillAmount = 0f;
            cooldownMask.enabled = false;
            pulseRing.color = classColor;
            pulseRing.gameObject.SetActive(false);

            if (data != null && data.icon != null) icon.sprite = data.icon;

            readyFrames = data != null && data.readyFrames != null && data.readyFrames.Length > 0 ? data.readyFrames : null;
            readyFps = data != null ? Mathf.Max(1f, data.readyFps) : 10f;
            ringStates = null; ringFull = null; ringVisible = false;

            // Charges are only meaningful for ChargeBased abilities (Kerem's stacks).
            showCharges = data != null && data.mode == AbilityMode.ChargeBased;
            RedrawStacks(showCharges ? data.maxCharges : 0);

            isCooling = false;
            maskTaken = false;
            RefreshReadyFrame();
            RefreshRing();
        }

        /// <summary>Swap the icon (e.g. a two-form skill switching form).</summary>
        public void SetIcon(Sprite sprite)
        {
            if (iconFlipRoutine != null) { StopCoroutine(iconFlipRoutine); iconFlipRoutine = null; }
            if (sprite != null) icon.sprite = sprite;
        }

        /// <summary>Play a short icon animation (a form flip), then settle on <paramref name="final"/>.</summary>
        public void PlayIconTransition(Sprite[] frames, float fps, Sprite final)
        {
            if (frames == null || frames.Length == 0 || fps <= 0f || !isActiveAndEnabled) { SetIcon(final); return; }
            SetIcon(null);
            iconFlipRoutine = StartCoroutine(IconFlipRoutine(frames, fps, final));
        }

        private Coroutine iconFlipRoutine;

        /// <summary>Play frames in an Image laid over the icon, then remove it (the icon underneath is untouched).</summary>
        public void PlayIconOverlay(Sprite[] frames, float fps)
        {
            if (frames == null || frames.Length == 0 || fps <= 0f || !isActiveAndEnabled) return;
            var go = new GameObject("IconOverlay", typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(icon.transform, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            var img = go.GetComponent<Image>();
            img.raycastTarget = false;
            img.preserveAspect = icon.preserveAspect;
            StartCoroutine(IconOverlayRoutine(img, frames, fps));
        }

        private IEnumerator IconOverlayRoutine(Image img, Sprite[] frames, float fps)
        {
            var wait = new WaitForSecondsRealtime(1f / fps);
            foreach (var f in frames)
            {
                if (img == null) yield break;
                img.sprite = f;
                img.enabled = f != null;
                yield return wait;
            }
            if (img != null) Destroy(img.gameObject);
        }

        private IEnumerator IconFlipRoutine(Sprite[] frames, float fps, Sprite final)
        {
            var wait = new WaitForSecondsRealtime(1f / fps);
            foreach (var f in frames)
            {
                if (f != null) icon.sprite = f;
                yield return wait;
            }
            iconFlipRoutine = null;
            if (final != null) icon.sprite = final;
        }

        public void Clear()
        {
            if (cooldownRoutine != null) { StopCoroutine(cooldownRoutine); cooldownRoutine = null; }
            if (pulseRoutine != null) { StopCoroutine(pulseRoutine); pulseRoutine = null; }
            if (iconFlipRoutine != null) { StopCoroutine(iconFlipRoutine); iconFlipRoutine = null; }
            isCooling = false;
            readyFrames = null; ringStates = null; ringFull = null; ringVisible = false;
            StopOverlayRoutines();
            if (readyImg != null) readyImg.enabled = false;
            if (ringImg != null) ringImg.enabled = false;
        }

        // ================= Cooldown (event-driven) =================

        public void HandleCooldownUpdated(float remaining, float duration)
        {
            cooldownEnd = Time.time + remaining;
            cooldownSeconds = duration;
            if (maskTaken) return;
            if (cooldownRoutine != null) { StopCoroutine(cooldownRoutine); cooldownRoutine = null; }

            if (remaining <= 0f)
            {
                cooldownMask.fillAmount = 0f;
                cooldownMask.enabled = false;
                if (isCooling && isActiveAndEnabled) Pulse(); // cooling -> ready: single subtle pulse
                isCooling = false;
                RefreshReadyFrame();
                return;
            }

            isCooling = true;
            RefreshReadyFrame();
            if (!isActiveAndEnabled)
            {
                cooldownMask.enabled = true;
                cooldownMask.fillAmount = Mathf.Clamp01(remaining / Mathf.Max(duration, 0.01f));
                return; // can't run coroutines while inactive; next event corrects the fill
            }
            cooldownRoutine = StartCoroutine(CooldownRoutine(remaining, Mathf.Max(duration, 0.01f)));
        }

        // ---- Mask driven by a hero's own HUD part (KeremHud) ----

        private bool maskTaken;
        private float cooldownEnd, cooldownSeconds;

        /// <summary>From now on <see cref="SetMask"/> drives the dark mask; cooldown events are only remembered.</summary>
        public void TakeMask()
        {
            if (cooldownRoutine != null) { StopCoroutine(cooldownRoutine); cooldownRoutine = null; }
            maskTaken = true;
        }

        /// <summary>Back to the slot's own cooldown, wherever it is by now.</summary>
        public void ReleaseMask()
        {
            if (!maskTaken) return;
            maskTaken = false;
            isCooling = false;
            HandleCooldownUpdated(Mathf.Max(0f, cooldownEnd - Time.time), cooldownSeconds);
        }

        /// <summary>1 = all dark, 0 = ready. No ready pulse: whoever drives the mask shows that its own way.</summary>
        public void SetMask(float fill)
        {
            if (!maskTaken) return;
            bool cooling = fill > 0f;
            cooldownMask.enabled = cooling;
            cooldownMask.fillAmount = fill;
            if (cooling == isCooling) return;
            isCooling = cooling;
            RefreshReadyFrame();
        }

        // Event-initiated animation: counts the replicated remaining time down locally.
        // No gameplay state is polled — a refund/reduction triggers a fresh event.
        private IEnumerator CooldownRoutine(float remaining, float duration)
        {
            cooldownMask.enabled = true;

            while (remaining > 0f)
            {
                cooldownMask.fillAmount = Mathf.Clamp01(remaining / duration);
                yield return null;
                remaining -= Time.deltaTime;
            }

            cooldownMask.fillAmount = 0f;
            cooldownMask.enabled = false;
            cooldownRoutine = null;
            isCooling = false;
            RefreshReadyFrame();
            Pulse();
        }

        private void Pulse()
        {
            if (pulseRoutine != null) StopCoroutine(pulseRoutine);
            pulseRoutine = StartCoroutine(PulseRoutine());
        }

        private IEnumerator PulseRoutine()
        {
            pulseRing.gameObject.SetActive(true);
            var rt = pulseRing.rectTransform;
            Color baseColor = pulseRing.color;

            float t = 0f;
            while (t < pulseDuration)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / pulseDuration);
                rt.localScale = Vector3.one * Mathf.Lerp(1f, pulseScale, k);
                pulseRing.color = new Color(baseColor.r, baseColor.g, baseColor.b, 1f - k);
                yield return null;
            }

            rt.localScale = Vector3.one;
            pulseRing.color = baseColor;
            pulseRing.gameObject.SetActive(false);
            pulseRoutine = null;
        }

        // ================= Ready frame + radial fill ring (pixel-art overlays, 36x36 around a 32x32 icon) =================

        private const float OverlayScale = 36f / 32f;
        private Sprite[] readyFrames, ringStates, ringFull;
        private float readyFps = 10f, ringFullFps = 10f, ringFill;
        private bool ringVisible;
        private Image readyImg, ringImg;
        private Coroutine readyRoutine, ringRoutine;

        private void OnEnable()
        {
            RefreshReadyFrame();
            RefreshRing();
        }

        private void OnDisable() => StopOverlayRoutines();

        private void StopOverlayRoutines()
        {
            if (readyRoutine != null) { StopCoroutine(readyRoutine); readyRoutine = null; }
            if (ringRoutine != null) { StopCoroutine(ringRoutine); ringRoutine = null; }
        }

        private Image MakeOverlay(string objName)
        {
            var go = new GameObject(objName, typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(icon.transform, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            rt.localScale = new Vector3(OverlayScale, OverlayScale, 1f);
            var img = go.GetComponent<Image>();
            img.raycastTarget = false;
            img.preserveAspect = true;
            img.enabled = false;
            return img;
        }

        private void RefreshReadyFrame()
        {
            bool show = readyFrames != null && !isCooling && isActiveAndEnabled;
            if (!show)
            {
                if (readyRoutine != null) { StopCoroutine(readyRoutine); readyRoutine = null; }
                if (readyImg != null) readyImg.enabled = false;
                return;
            }
            if (readyImg == null) readyImg = MakeOverlay("ReadyFrame");
            readyImg.enabled = true;
            if (readyRoutine == null) readyRoutine = StartCoroutine(LoopFrames(readyImg, () => readyFrames, () => readyFps));
        }

        private IEnumerator LoopFrames(Image img, System.Func<Sprite[]> frames, System.Func<float> fps)
        {
            int i = 0;
            while (true)
            {
                var f = frames();
                if (f == null || f.Length == 0) yield break;
                img.sprite = f[i % f.Length];
                i++;
                yield return new WaitForSecondsRealtime(1f / Mathf.Max(1f, fps()));
            }
        }

        /// <summary>Radial progress ring around the icon (e.g. Gobluna's Step 2 bar). States are 0%..100%; fullLoop plays at 100%.</summary>
        public void SetFillRing(Sprite[] states, Sprite[] fullLoop, float fullFps)
        {
            ringStates = states != null && states.Length > 0 ? states : null;
            ringFull = fullLoop != null && fullLoop.Length > 0 ? fullLoop : null;
            ringFullFps = Mathf.Max(1f, fullFps);
            RefreshRing();
        }

        /// <summary>fill01 in 0..1; the ring is only drawn while <paramref name="visible"/>.</summary>
        public void SetFill(float fill01, bool visible)
        {
            ringFill = Mathf.Clamp01(fill01);
            ringVisible = visible;
            RefreshRing();
        }

        private void RefreshRing()
        {
            if (ringStates == null || !ringVisible || !isActiveAndEnabled)
            {
                if (ringRoutine != null) { StopCoroutine(ringRoutine); ringRoutine = null; }
                if (ringImg != null) ringImg.enabled = false;
                return;
            }
            if (ringImg == null) ringImg = MakeOverlay("FillRing");
            ringImg.enabled = true;

            if (ringFill >= 0.999f && ringFull != null)
            {
                if (ringRoutine == null) ringRoutine = StartCoroutine(LoopFrames(ringImg, () => ringFull, () => ringFullFps));
                return;
            }
            if (ringRoutine != null) { StopCoroutine(ringRoutine); ringRoutine = null; }
            int idx = Mathf.Clamp(Mathf.RoundToInt(ringFill * (ringStates.Length - 1)), 0, ringStates.Length - 1);
            ringImg.sprite = ringStates[idx];
        }

        // ================= Charges / stacks =================

        public void HandleChargesUpdated(int charges)
        {
            if (showCharges) RedrawStacks(charges);
        }

        /// <summary>The slot's plain pips and counter stay off (a hero's own HUD part draws the charges).</summary>
        public void HideCharges()
        {
            showCharges = false;
            RedrawStacks(0);
        }

        private void RedrawStacks(int count)
        {
            bool usePips = showCharges && count <= stackPips.Length;

            for (int i = 0; i < stackPips.Length; i++)
                stackPips[i].gameObject.SetActive(usePips && i < count);

            bool useCounter = showCharges && !usePips && count > 0;
            stackCounter.gameObject.SetActive(useCounter);
            if (useCounter) stackCounter.text = count.ToString();
        }
    }
}
