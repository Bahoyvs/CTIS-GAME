using CBuilding.Abilities;
using CBuilding.Abilities.Delivery;
using CBuilding.StatusEffects;
using UnityEngine;

namespace CBuilding.Heroes
{
    /// <summary>
    /// Kerem Ultimate — Singularity. First press: leap (burning zone at the start, burning
    /// trail while airborne, push on landing) into Ultimate Mode. While in the mode a
    /// second press, once the Singularity bar is full, unleashes a big explosion and
    /// empties the bar. All state lives on <see cref="KeremUltimateController"/>; the real
    /// cooldown starts when the mode ends, so the slot's own cooldown is forced to 0.
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Abilities/Heroes/Kerem/Ultimate", fileName = "Ability_Kerem_Ultimate")]
    public class KeremUltimateDataSO : AbilityDataSO
    {
        [Header("Cooldown (starts when Ultimate Mode ends)")]
        [Min(0f)] public float ultimateCooldown = 60f;

        [Header("Leap")]
        [Min(1f)] public float leapRange = 9f;
        [Min(0.05f)] public float leapDuration = 0.45f;
        [Tooltip("Self Root for the leap so WASD doesn't fight it (duration ≈ leapDuration).")]
        public EffectDataSO leapRootEffect;
        [Tooltip("Zone (castRange 0) left where Kerem took off.")]
        public ComposedAbilitySO originBurnAbility;
        [Tooltip("Small, short-lived zone (castRange 0) dropped along the leap path.")]
        public ComposedAbilitySO trailBurnAbility;
        [Min(0.02f)] public float trailDropInterval = 0.07f;
        [Tooltip("Point Area (castRange 0) + Displacement Push, fired on landing.")]
        public ComposedAbilitySO landingPushAbility;

        [Header("Ultimate Mode")]
        [Tooltip("GDD TBD — provisional.")]
        [Min(1f)] public float modeDuration = 12f;
        [Tooltip("Zone (castRange 0) left as a burning trace by Kerem's hits during the mode.")]
        public ComposedAbilitySO burningTraceAbility;
        [Tooltip("Min seconds between burning traces (burn ticks never leave one).")]
        [Min(0.05f)] public float traceInterval = 0.3f;

        [Header("Singularity bar (0..1)")]
        public float fillPerDamage = 0.004f;
        public float fillPerSkillUse = 0.12f;
        public float fillPerMeter = 0.02f;
        [Tooltip("Point Area (castRange 0, large radius) + heavy Damage + Displacement Push.")]
        public ComposedAbilitySO explosionAbility;
        [Tooltip("HUD icon while Ultimate Mode is on: the second press (I07).")]
        public Sprite explosionIcon;
        [Tooltip("The breath between the second press and the explosion, while everything is pulled into him (K42). 0 = at once.")]
        [Min(0f)] public float explosionWindup = 0.35f;

        public override AbilityRuntime CreateRuntime() => new Runtime();

        /// <summary>1 = the explosion of the second press.</summary>
        public override Sprite GetIcon(int variant) => variant == 1 && explosionIcon != null ? explosionIcon : icon;

        protected override void OnValidate()
        {
            base.OnValidate();
            mode = AbilityMode.Instant;
            cooldown = 0f; // KeremUltimateController commits ultimateCooldown itself
        }

        private class Runtime : AbilityRuntime
        {
            private KeremUltimateController _ult;

            protected override void OnInitialize() => _ult = Controller.GetComponent<KeremUltimateController>();

            public override bool CanActivate() => _ult != null && _ult.ServerCanActivate();

            public override void Execute() => _ult.ServerActivate((KeremUltimateDataSO)Data, Controller.CurrentAimPoint);
        }
    }
}
