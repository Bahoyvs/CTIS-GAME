using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace CBuilding.UI
{
    /// <summary>
    /// Small, non-interactive passive icon left of the ability bar (the Passive has no
    /// cooldown circle). Idle = dimmed; <see cref="Flash"/> = a short bright scale-punch
    /// when the hero's IPassiveProcSource reports a proc (Gobluna: Siphoner healed someone).
    ///
    /// Either placed in the scene and assigned to AbilityBarController.passiveIcon, or
    /// built at runtime by <see cref="CreateNextTo"/> — so no scene edit is required.
    /// </summary>
    public class PassiveIconWidget : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [Range(0f, 1f)] [SerializeField] private float idleAlpha = 0.55f;
        [SerializeField] private float flashDuration = 0.35f;
        [SerializeField] private float flashScale = 1.3f;

        private Coroutine flashRoutine;

        public void Show(Sprite sprite)
        {
            gameObject.SetActive(true);
            icon.sprite = sprite;
            icon.preserveAspect = true;
            ResetVisual();
        }

        public void Hide()
        {
            if (flashRoutine != null) { StopCoroutine(flashRoutine); flashRoutine = null; }
            gameObject.SetActive(false);
        }

        public void Flash()
        {
            if (!isActiveAndEnabled) return;
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(FlashRoutine());
        }

        private IEnumerator FlashRoutine()
        {
            float t = 0f;
            while (t < flashDuration)
            {
                t += Time.unscaledDeltaTime;
                float k = 1f - Mathf.Clamp01(t / flashDuration); // 1 -> 0
                k *= k;                                           // fast attack, soft decay
                transform.localScale = Vector3.one * Mathf.Lerp(1f, flashScale, k);
                SetAlpha(Mathf.Lerp(idleAlpha, 1f, k));
                yield return null;
            }
            ResetVisual();
            flashRoutine = null;
        }

        private void ResetVisual()
        {
            transform.localScale = Vector3.one;
            SetAlpha(idleAlpha);
        }

        private void SetAlpha(float a)
        {
            Color c = icon.color;
            c.a = a;
            icon.color = c;
        }

        /// <summary>
        /// Builds a passive icon as a sibling of <paramref name="anchorSlot"/>, sized
        /// <paramref name="scale"/> × the slot and placed <paramref name="gap"/> px to its left.
        /// If the parent drives layout (LayoutGroup), the icon becomes its first child instead.
        /// </summary>
        public static PassiveIconWidget CreateNextTo(Component anchorSlot, float scale, float gap)
        {
            var anchor = (RectTransform)anchorSlot.transform;
            var go = new GameObject("PassiveIcon", typeof(RectTransform), typeof(Image), typeof(PassiveIconWidget));
            var rt = (RectTransform)go.transform;
            rt.SetParent(anchor.parent, false);

            Vector2 size = anchor.rect.size * scale;
            var image = go.GetComponent<Image>();
            image.raycastTarget = false;
            image.color = UIPalette.IconWhite;

            if (anchor.parent != null && anchor.parent.GetComponent<LayoutGroup>() != null)
            {
                rt.SetAsFirstSibling();
                rt.sizeDelta = size; // for a layout that leaves its children's size alone, as the HUD's does
                var le = go.AddComponent<LayoutElement>();
                le.preferredWidth = size.x;
                le.preferredHeight = size.y;
            }
            else
            {
                rt.anchorMin = anchor.anchorMin;
                rt.anchorMax = anchor.anchorMax;
                rt.pivot = new Vector2(1f, 0.5f);
                rt.sizeDelta = size;
                // Right edge of the icon sits `gap` px left of the slot's left edge, vertically centred on it.
                float slotLeft = anchor.anchoredPosition.x - anchor.rect.width * anchor.pivot.x;
                float slotMidY = anchor.anchoredPosition.y + anchor.rect.height * (0.5f - anchor.pivot.y);
                rt.anchoredPosition = new Vector2(slotLeft - gap, slotMidY);
            }

            var widget = go.GetComponent<PassiveIconWidget>();
            widget.icon = image;
            return widget;
        }
    }
}
