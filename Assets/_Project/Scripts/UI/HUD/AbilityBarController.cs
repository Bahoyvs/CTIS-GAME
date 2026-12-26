using CBuilding.Abilities;
using CBuilding.Data;
using CBuilding.Heroes;
using CBuilding.Heroes.Gobluna;
using UnityEngine;

namespace CBuilding.UI
{
    /// <summary>
    /// GS-16 — bottom-center ability bar. Left to right: RMB (Feature), Q (Skill1),
    /// E (Skill2), F (Ultimate). Passive/FinalPassive have no HUD circle — the Passive
    /// gets a small icon left of RMB (HeroStatsData.PassiveIcon) that flashes on procs.
    /// A Commander's Feature is his Roll (Shift), so for Commanders the first circle shows
    /// the Roll cooldown instead of the Feature slot's own cooldown.
    ///
    /// Subscribes once to the local AbilityController's owner-side mirror events
    /// and routes them to the matching widget. Purely event-driven.
    /// </summary>
    public class AbilityBarController : MonoBehaviour
    {
        [Header("Order: RMB (Feature), Q (Skill1), E (Skill2), F (Ultimate)")]
        [SerializeField] private AbilitySlotWidget rmbSlot;
        [SerializeField] private AbilitySlotWidget qSlot;
        [SerializeField] private AbilitySlotWidget eSlot;
        [SerializeField] private AbilitySlotWidget fSlot;

        [Header("Passive icon (left of RMB; built at runtime if not assigned)")]
        [SerializeField] private PassiveIconWidget passiveIcon;
        [Tooltip("Passive icon size relative to an ability circle.")]
        [Range(0.3f, 1f)] [SerializeField] private float passiveIconScale = 0.7f;
        [SerializeField] private float passiveIconGap = 12f;
        private IPassiveProcSource boundPassive;

        private AbilityController bound;
        private HeroController boundRollHero; // set only for Commanders
        private GoblunaSkill2Controller boundS2; // set only for Gobluna
        private GoblunaSkill2DataSO s2Data;
        private bool s2Armed;
        private KeremHud boundKerem; // set only for Kerem

        public void Bind(AbilityController abilities, HeroRole role, HeroController hero = null)
        {
            Unbind();
            if (abilities == null) return;

            bound = abilities;
            Color classColor = UIPalette.GetClassColor(role);

            rmbSlot.Setup(bound.GetAssignedData(AbilitySlot.Feature), classColor);
            qSlot.Setup(bound.GetAssignedData(AbilitySlot.Skill1), classColor);
            eSlot.Setup(bound.GetAssignedData(AbilitySlot.Skill2), classColor);
            fSlot.Setup(bound.GetAssignedData(AbilitySlot.Ultimate), classColor);

            bound.OnCooldownUpdated += HandleCooldownUpdated;
            bound.OnChargesUpdated += HandleChargesUpdated;
            bound.OnSlotVariantChanged += HandleSlotVariantChanged;

            boundS2 = abilities.GetComponent<GoblunaSkill2Controller>();
            if (boundS2 != null)
            {
                s2Data = bound.GetAssignedData(AbilitySlot.Skill2) as GoblunaSkill2DataSO;
                if (s2Data != null) eSlot.SetFillRing(s2Data.fillRingStates, s2Data.fullRingLoop, s2Data.fullRingFps);
                boundS2.NetResource.OnValueChanged += HandleS2Resource;
                boundS2.NetLocked.OnValueChanged += HandleS2Locked;
                RefreshS2();
            }

            if (role == HeroRole.Commander && hero != null)
            {
                boundRollHero = hero;
                boundRollHero.OnRollCooldownStarted += HandleRollCooldownStarted;
            }

            boundKerem = abilities.GetComponent<KeremHud>();
            if (boundKerem != null) boundKerem.Bind(this, abilities);

            BindPassive(abilities);
        }

        // ---- Passive icon ----

        private void BindPassive(AbilityController abilities)
        {
            // A passive AbilityDataSO's icon wins; otherwise the hero sheet's PassiveIcon.
            AbilityDataSO passiveData = abilities.GetAssignedData(AbilitySlot.Passive);
            Sprite sprite = passiveData != null ? passiveData.icon : null;
            if (sprite == null && abilities.TryGetComponent<BaseHero>(out var hero) &&
                hero.Stats != null && hero.Stats.BaseStats != null)
            {
                sprite = hero.Stats.BaseStats.PassiveIcon;
            }

            if (sprite == null)
            {
                if (passiveIcon != null) passiveIcon.Hide();
                return;
            }

            if (passiveIcon == null) passiveIcon = PassiveIconWidget.CreateNextTo(rmbSlot, passiveIconScale, passiveIconGap);
            passiveIcon.Show(sprite);

            boundPassive = abilities.GetComponent<IPassiveProcSource>();
            if (boundPassive != null) boundPassive.OnPassiveProc += HandlePassiveProc;
        }

        private void HandlePassiveProc()
        {
            if (passiveIcon != null) passiveIcon.Flash();
        }

        public void Unbind()
        {
            if (bound != null)
            {
                bound.OnCooldownUpdated -= HandleCooldownUpdated;
                bound.OnChargesUpdated -= HandleChargesUpdated;
                bound.OnSlotVariantChanged -= HandleSlotVariantChanged;
                bound = null;
            }
            if (boundS2 != null)
            {
                boundS2.NetResource.OnValueChanged -= HandleS2Resource;
                boundS2.NetLocked.OnValueChanged -= HandleS2Locked;
                boundS2 = null; s2Data = null; s2Armed = false;
            }
            if (boundKerem != null) boundKerem.Unbind();
            boundKerem = null;
            if (boundRollHero != null)
            {
                boundRollHero.OnRollCooldownStarted -= HandleRollCooldownStarted;
                boundRollHero = null;
            }
            if (boundPassive != null)
            {
                boundPassive.OnPassiveProc -= HandlePassiveProc;
                boundPassive = null;
            }
            if (passiveIcon != null) passiveIcon.Hide();
            rmbSlot.Clear();
            qSlot.Clear();
            eSlot.Clear();
            fSlot.Clear();
        }

        // Gobluna Skill2: the Step-2 bar is a ring around the E icon; armed (locked + full) swaps in the detonate icon.
        private void HandleS2Resource(float prev, float next) => RefreshS2();
        private void HandleS2Locked(bool prev, bool next) => RefreshS2();

        private void RefreshS2()
        {
            if (boundS2 == null) return;
            float fill = boundS2.ResourceMax > 0f ? boundS2.NetResource.Value / boundS2.ResourceMax : 0f;
            bool locked = boundS2.NetLocked.Value;
            eSlot.SetFill(fill, locked);

            bool armed = locked && fill >= 0.999f;
            if (s2Data != null && armed != s2Armed)
            {
                s2Armed = armed;
                eSlot.SetIcon(s2Data.GetIcon(armed ? 1 : 0));
            }
        }

        private void HandleCooldownUpdated(AbilitySlot slot, float remaining, float duration)
        {
            if (slot == AbilitySlot.Feature && boundRollHero != null) return; // Roll owns that circle
            var widget = GetWidget(slot);
            if (widget != null) widget.HandleCooldownUpdated(remaining, duration);
        }

        private void HandleRollCooldownStarted(float remaining, float duration) =>
            rmbSlot.HandleCooldownUpdated(remaining, duration);

        private void HandleChargesUpdated(AbilitySlot slot, int charges)
        {
            var widget = GetWidget(slot);
            if (widget != null) widget.HandleChargesUpdated(charges);
        }

        private void HandleSlotVariantChanged(AbilitySlot slot, int variant)
        {
            var widget = GetWidget(slot);
            var data = bound != null ? bound.GetAssignedData(slot) : null;
            if (widget != null && data != null)
                widget.PlayIconTransition(data.GetIconTransition(variant), data.IconTransitionFps, data.GetIcon(variant));
        }

        /// <summary>Play a short animation over a slot's icon (e.g. a cooldown refund flash).</summary>
        public void PlaySlotFlash(AbilitySlot slot, Sprite[] frames, float fps)
        {
            var widget = GetWidget(slot);
            if (widget != null) widget.PlayIconOverlay(frames, fps);
        }

        public AbilitySlotWidget GetWidget(AbilitySlot slot) => slot switch
        {
            AbilitySlot.Feature  => rmbSlot,
            AbilitySlot.Skill1   => qSlot,
            AbilitySlot.Skill2   => eSlot,
            AbilitySlot.Ultimate => fSlot,
            _ => null // Passive / FinalPassive: no HUD circle
        };

        private void OnDestroy() => Unbind();
    }
}
