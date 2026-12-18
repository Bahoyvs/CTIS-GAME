using UnityEngine;
using UnityEngine.UI;
using CBuilding.UI;

namespace CBuilding.Bosses
{
    /// <summary>
    /// Screen-space boss bar (HP, Shield, Stagger). Lives on a Screen Space Overlay canvas
    /// inside the boss prefab, so it appears on every peer exactly while the boss is spawned.
    /// Polls three replicated values per frame: one boss, negligible cost.
    /// Fills: Image Type = Filled, Horizontal.
    /// </summary>
    public class BossHealthBarUI : MonoBehaviour
    {
        [SerializeField] private Image healthFill;
        [SerializeField] private Image shieldFill;
        [SerializeField] private Image staggerFill;
        [SerializeField] private Color staggerColor = new(1f, 0.8f, 0.2f);
        [SerializeField] private Color staggerImmuneColor = new(1f, 0.35f, 0.1f);

        private BossBase _boss;

        private void Awake()
        {
            _boss = GetComponentInParent<BossBase>();
            if (healthFill != null) healthFill.color = UIPalette.Health;
            if (shieldFill != null) shieldFill.color = UIPalette.Shield;
        }

        private void Update()
        {
            if (_boss == null) return;
            float max = Mathf.Max(1f, _boss.MaxHealth);
            if (healthFill != null) healthFill.fillAmount = _boss.NetHealth.Value / max;
            if (shieldFill != null) shieldFill.fillAmount = _boss.Shield != null ? Mathf.Clamp01(_boss.Shield.Current / max) : 0f;
            if (staggerFill != null)
            {
                staggerFill.fillAmount = _boss.StaggerFill;
                staggerFill.color = _boss.StaggerFill >= 1f ? staggerImmuneColor : staggerColor;
            }
        }
    }
}
