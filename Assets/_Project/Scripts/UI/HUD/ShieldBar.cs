using UnityEngine;
using UnityEngine.UI;

namespace CBuilding.UI
{
    /// <summary>
    /// GS-16 — thin flat shield bar directly under the health bar. Matte #00F3FF.
    /// Snaps instantly on change — shields feel binary/mechanical, in contrast to
    /// the chunked organic depletion of health.
    /// Driven by PlayerHUDController from BaseHero.OnShieldChanged.
    /// </summary>
    public class ShieldBar : MonoBehaviour
    {
        [SerializeField] private Image fill;

        private void Awake() => fill.color = UIPalette.Shield;

        public void SetNormalized(float value) => fill.fillAmount = Mathf.Clamp01(value);
    }
}
