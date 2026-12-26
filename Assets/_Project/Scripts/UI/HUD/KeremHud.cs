using System.Collections.Generic;
using CBuilding.Abilities;
using CBuilding.Heroes;
using CBuilding.VFX;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CBuilding.UI
{
    /// <summary>
    /// Kerem's own HUD parts, on Hero_Kerem and shown only to the player who plays him. AbilityBarController hands it the bar:
    ///   - the first circle, empty on him otherwise, shows his attack (I01), and Seize (I02) while there is something to seize;
    ///   - charges under Arcane (6 orbs) and Convergence (3 diamonds), filling as they come back (U01);
    ///   - the Singularity bar (U02) and the second press's icon (I07) during Ultimate Mode;
    ///   - the aim cursor, a closing claw while Seize is possible (U03).
    /// The art is set by CBuilding/Heroes/Apply Kerem VFX.
    /// </summary>
    public class KeremHud : MonoBehaviour
    {
        [Header("Icons")]
        [SerializeField] private Sprite primaryIcon;
        [SerializeField] private Sprite seizeIcon;

        [Header("Charges: 0 empty, 1-8 filling, 9 full, then the flash of a gained one")]
        [SerializeField] private Sprite[] orbPip;
        [SerializeField] private Sprite[] diamondPip;
        [Tooltip("HUD pixels per art pixel; the canvas is 1080 high.")]
        [SerializeField] private int pipScale = 2;

        [Header("Singularity bar")]
        [SerializeField] private Sprite barFrame;
        [SerializeField] private Sprite[] barFill;
        [SerializeField] private Sprite[] barTip;
        [SerializeField] private Sprite[] barFull;
        [SerializeField] private int barScale = 3;
        [Tooltip("Height of its middle above the bottom of the screen.")]
        [SerializeField] private float barHeight = 170f;

        [Header("Cursor: rows of 32x32 frames")]
        [SerializeField] private Texture2D aimCursor;
        [SerializeField] private Texture2D clawCursor;
        [SerializeField] private float clawFps = 15f;

        private const float ArtFps = 30f;
        private const int PipFull = 9;
        private const float FillFrom = -38f, FillTo = 38f; // ui-sing-bar.js: where 0 and 1 end, in art pixels from its middle

        /// <summary>One skill's charges, as the owner sees them.</summary>
        private class Charges
        {
            public AbilitySlot Slot;
            public AbilitySlotWidget Widget;
            public Sprite[] Art;
            public Image[] Pips;
            public float[] GainedAt;
            public int Count;
            public float RefillEnd, RefillSeconds, EventRemaining, EventSeconds;
            public float LockSeconds, LockEnd; // the pause between two casts
        }

        private readonly List<Charges> _charges = new();
        private AbilityBarController _bar;
        private AbilityController _abilities;
        private HeroController _hero;
        private KeremBasicAttackController _attack;
        private KeremUltimateController _ultimate;
        private AbilitySlotWidget _firstSlot, _ultSlot;
        private RectTransform _singularity;
        private Image _fill, _tip, _full;
        private float _shownBar;
        private bool _inMode, _showsSeize;
        private Texture2D[] _aimFrames, _clawFrames;
        private Texture2D _cursor;

        public void Bind(AbilityBarController bar, AbilityController abilities)
        {
            Unbind();
            _bar = bar;
            _abilities = abilities;
            _hero = GetComponent<HeroController>();
            _attack = GetComponent<KeremBasicAttackController>();
            _ultimate = GetComponent<KeremUltimateController>();

            _firstSlot = bar.GetWidget(AbilitySlot.Feature);
            _firstSlot.SetIcon(primaryIcon);
            _showsSeize = false;
            _ultSlot = bar.GetWidget(AbilitySlot.Ultimate);
            _inMode = false;

            var arcane = abilities.GetAssignedData(AbilitySlot.Skill1) as KeremSkill1DataSO;
            AddCharges(AbilitySlot.Skill1, orbPip, arcane != null ? arcane.internalCooldown : 0f);
            AddCharges(AbilitySlot.Skill2, diamondPip, 0f);
            abilities.OnCooldownUpdated += HandleCooldown;
            abilities.OnChargesUpdated += HandleCharges;

            BuildBar();
            _aimFrames = Cut(aimCursor);
            _clawFrames = Cut(clawCursor);
        }

        public void Unbind()
        {
            if (_bar == null) return;
            _bar = null;
            if (_abilities != null)
            {
                _abilities.OnCooldownUpdated -= HandleCooldown;
                _abilities.OnChargesUpdated -= HandleCharges;
            }
            foreach (Charges c in _charges)
            {
                if (c.Widget != null) c.Widget.ReleaseMask();
                foreach (Image pip in c.Pips) if (pip != null) Destroy(pip.gameObject);
            }
            _charges.Clear();
            if (_ultSlot != null) _ultSlot.ReleaseMask();
            if (_singularity != null) Destroy(_singularity.gameObject);
            SetCursor(null);
            foreach (Texture2D t in _aimFrames) Destroy(t);
            foreach (Texture2D t in _clawFrames) Destroy(t);
        }

        private void OnDestroy() => Unbind();
        private void OnDisable() => SetCursor(null);

        private void Update()
        {
            if (_bar == null) return;
            foreach (Charges c in _charges) Draw(c);
            DrawSingularity();

            bool holding = _attack.GrabbedIds.Count > 0;
            bool canSeize = _hero.IsAlive && (holding || KeremSigilVfx.CanSeizeAt(_hero.AimPoint, _attack.GrabRadius));
            if (canSeize != _showsSeize)
            {
                _showsSeize = canSeize;
                _firstSlot.SetIcon(canSeize ? seizeIcon : primaryIcon);
            }

            if (PointsAtMenu()) SetCursor(null);
            else if (!canSeize || _clawFrames.Length == 0) SetCursor(_aimFrames.Length > 0 ? _aimFrames[0] : null);
            else SetCursor(_clawFrames[holding ? Mathf.Min(5, _clawFrames.Length - 1) : Frame(_clawFrames.Length, clawFps)]); // 5 = shut
        }

        private static int Frame(int count, float fps) => (int)(Time.unscaledTime * fps) % count;

        // ---------------------------------------------------------------- charges

        private void AddCharges(AbilitySlot slot, Sprite[] art, float lockSeconds)
        {
            AbilityDataSO data = _abilities.GetAssignedData(slot);
            AbilitySlotWidget widget = _bar.GetWidget(slot);
            if (data == null || art.Length <= PipFull) return;

            widget.HideCharges();
            widget.TakeMask();
            var c = new Charges
            {
                Slot = slot, Widget = widget, Art = art, LockSeconds = lockSeconds, Count = data.maxCharges,
                Pips = new Image[data.maxCharges], GainedAt = new float[data.maxCharges],
            };
            // rows of three under the circle
            float pitch = 11f * pipScale, top = -((RectTransform)widget.transform).rect.height * 0.5f - 7f * pipScale;
            for (int i = 0; i < c.Pips.Length; i++)
            {
                int inRow = Mathf.Min(3, c.Pips.Length - i / 3 * 3);
                c.Pips[i] = MakeImage("Charge " + (i + 1), widget.transform, art[PipFull], pipScale);
                c.Pips[i].rectTransform.anchoredPosition = new Vector2((i % 3 - (inRow - 1) * 0.5f) * pitch, top - i / 3 * pitch);
                c.GainedAt[i] = float.NegativeInfinity;
            }
            _charges.Add(c);
        }

        // Both come from the same server message, the cooldown first.
        private void HandleCooldown(AbilitySlot slot, float remaining, float duration)
        {
            foreach (Charges c in _charges)
                if (c.Slot == slot) { c.EventRemaining = remaining; c.EventSeconds = duration; }
        }

        private void HandleCharges(AbilitySlot slot, int count)
        {
            foreach (Charges c in _charges)
            {
                if (c.Slot != slot) continue;
                count = Mathf.Clamp(count, 0, c.Pips.Length);
                for (int i = c.Count; i < count; i++) c.GainedAt[i] = Time.time;
                if (count < c.Count) c.LockEnd = Time.time + c.LockSeconds;
                c.Count = count;
                // A charge that just came back is announced with 0 left, though the next one is already on its way.
                c.RefillSeconds = Mathf.Max(0.01f, c.EventSeconds);
                c.RefillEnd = Time.time + (c.EventRemaining > 0f ? c.EventRemaining : c.EventSeconds);
            }
        }

        private static void Draw(Charges c)
        {
            float left = Mathf.Clamp01((c.RefillEnd - Time.time) / Mathf.Max(0.01f, c.RefillSeconds));
            for (int i = 0; i < c.Pips.Length; i++)
            {
                int frame = i > c.Count ? 0 : PipFull;
                if (i == c.Count) frame = Mathf.Min(PipFull - 1, (int)((1f - left) * PipFull));
                else if (i < c.Count)
                {
                    int flash = PipFull + 1 + (int)((Time.time - c.GainedAt[i]) * ArtFps);
                    if (flash > PipFull && flash < c.Art.Length) frame = flash;
                }
                c.Pips[i].sprite = c.Art[frame];
            }
            // The circle is only dark when a press would do nothing: no charge left, or still between two casts.
            float pause = c.LockSeconds > 0f ? Mathf.Clamp01((c.LockEnd - Time.time) / c.LockSeconds) : 0f;
            c.Widget.SetMask(c.Count == 0 ? left : pause);
        }

        // ---------------------------------------------------------------- Singularity

        private void BuildBar()
        {
            _singularity = MakeImage("SingularityBar", _bar.transform.parent, barFrame, barScale).rectTransform;
            _singularity.anchorMin = _singularity.anchorMax = new Vector2(0.5f, 0f);
            _singularity.anchoredPosition = new Vector2(0f, barHeight);
            _fill = MakeImage("Fill", _singularity, barFill[0], barScale);
            _fill.type = Image.Type.Filled;
            _fill.fillMethod = Image.FillMethod.Horizontal;
            _tip = MakeImage("Tip", _singularity, barTip[0], barScale);
            _full = MakeImage("Full", _singularity, barFull[0], barScale);
            _singularity.gameObject.SetActive(false);
        }

        private void DrawSingularity()
        {
            bool inMode = _ultimate.NetInMode.Value;
            if (inMode != _inMode)
            {
                _inMode = inMode;
                _shownBar = 0f;
                _singularity.gameObject.SetActive(inMode);
                AbilityDataSO data = _abilities.GetAssignedData(AbilitySlot.Ultimate);
                _ultSlot.SetIcon(data.GetIcon(inMode ? 1 : 0));
                if (inMode) _ultSlot.TakeMask();
                else _ultSlot.ReleaseMask(); // and shows the real cooldown, which starts now
            }
            if (!inMode) return;

            float bar = _ultimate.NetBar.Value;
            bool full = bar >= 1f;
            _ultSlot.SetMask(1f - bar);
            _shownBar = full ? 1f : Mathf.MoveTowards(_shownBar, bar, Time.deltaTime * (bar < _shownBar ? 5f : 1.5f));

            float edge = full ? _fill.sprite.rect.width * 0.5f : Mathf.Round(Mathf.Lerp(FillFrom, FillTo, _shownBar));
            _fill.sprite = barFill[Frame(barFill.Length, ArtFps)];
            _fill.fillAmount = 0.5f + edge / _fill.sprite.rect.width;
            _tip.enabled = !full && _shownBar > 0.02f;
            _tip.sprite = barTip[Frame(barTip.Length, ArtFps)];
            _tip.rectTransform.anchoredPosition = new Vector2(edge * barScale, 0f);
            _full.enabled = full;
            _full.sprite = barFull[Frame(barFull.Length, ArtFps)];
        }

        private static Image MakeImage(string objName, Transform parent, Sprite sprite, int scale)
        {
            var img = new GameObject(objName, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            img.rectTransform.SetParent(parent, false);
            img.sprite = sprite;
            img.raycastTarget = false;
            img.rectTransform.sizeDelta = sprite.rect.size * scale;
            return img;
        }

        // ---------------------------------------------------------------- cursor

        /// <summary>The system cursor takes whole textures, so the strip is cut into one per frame.</summary>
        private static Texture2D[] Cut(Texture2D strip)
        {
            if (strip == null) return System.Array.Empty<Texture2D>();
            int size = strip.height;
            var frames = new Texture2D[strip.width / size];
            for (int i = 0; i < frames.Length; i++)
            {
                frames[i] = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, name = strip.name + " " + i };
                frames[i].SetPixels(strip.GetPixels(i * size, 0, size, size));
                frames[i].Apply();
            }
            return frames;
        }

        private void SetCursor(Texture2D texture)
        {
            if (_cursor == texture) return;
            _cursor = texture;
            Cursor.SetCursor(texture, texture != null ? new Vector2(texture.width, texture.height) * 0.5f : Vector2.zero, CursorMode.Auto);
        }

        /// <summary>Over a button the normal pointer comes back.</summary>
        private static bool PointsAtMenu()
        {
            EventSystem events = EventSystem.current;
            if (events == null || !events.IsPointerOverGameObject()) return false;
            return events.currentInputModule is UnityEngine.InputSystem.UI.InputSystemUIInputModule module &&
                   module.GetLastRaycastResult(UnityEngine.InputSystem.Mouse.current != null ? UnityEngine.InputSystem.Mouse.current.deviceId : -1).gameObject is GameObject hit &&
                   hit != null && hit.GetComponentInParent<Selectable>() != null;
        }
    }
}
