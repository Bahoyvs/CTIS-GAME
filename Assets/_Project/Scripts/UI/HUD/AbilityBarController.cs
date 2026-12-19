using CBuilding.Abilities;
using CBuilding.Data;
using CBuilding.Heroes;
using UnityEngine;

namespace CBuilding.UI
{
    /// <summary>
    /// GS-16 — bottom-center ability bar. Left to right: RMB (Feature), Q (Skill1),
    /// E (Skill2), F (Ultimate). Passive/FinalPassive have no HUD circle.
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

        private AbilityController bound;
        private HeroController boundRollHero; // set only for Commanders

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

            if (role == HeroRole.Commander && hero != null)
            {
                boundRollHero = hero;
                boundRollHero.OnRollCooldownStarted += HandleRollCooldownStarted;
            }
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
            if (boundRollHero != null)
            {
                boundRollHero.OnRollCooldownStarted -= HandleRollCooldownStarted;
                boundRollHero = null;
            }
            rmbSlot.Clear();
            qSlot.Clear();
            eSlot.Clear();
            fSlot.Clear();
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

        private AbilitySlotWidget GetWidget(AbilitySlot slot) => slot switch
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
