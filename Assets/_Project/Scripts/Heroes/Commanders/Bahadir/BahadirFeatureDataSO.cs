using CBuilding.Abilities;
using CBuilding.Abilities.Delivery;
using UnityEngine;

namespace CBuilding.Heroes.Bahadir
{
    /// <summary>
    /// Feature — Infiltration (GDD: a modification of his Roll). Every Roll casts it
    /// (BahadirRollController): a self stealth+speed buff, and while Stealth is up every enemy
    /// Bahadır passes through gets stunned. The buff and the pass-through-stun payloads are both
    /// composable (CA_Bahadir_Feature_Buff / CA_Bahadir_Feature_PassStun); this asset exists only
    /// because something has to re-fire the pass-through delivery while Stealth lasts.
    ///
    /// Instant, not Channel: AbilityController allows one channel at a time and blocks every
    /// other cast during it, which would lock Skill 1/2 and the Ultimate for the whole stealth.
    /// The Roll cooldown is what paces Infiltration, so keep <see cref="AbilityDataSO.cooldown"/> at 0.
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Abilities/Heroes/Bahadir/Feature", fileName = "Ability_Bahadir_Feature")]
    public class BahadirFeatureDataSO : AbilityDataSO
    {
        [Header("Composable payloads (Delivery + Effects + TeamFilter, built in the Inspector)")]
        [Tooltip("Self, instant: CA_Bahadir_Feature_Buff (Stealth + SpeedBuff, TeamFilter = Self).")]
        public ComposedAbilitySO buffAbility;
        [Tooltip("PointArea, re-fired on a tick: CA_Bahadir_Feature_PassStun (Stun that skips Stage Bosses, TeamFilter = Enemies).")]
        public ComposedAbilitySO passThroughStunAbility;

        [Header("Pass-through tick (runs while Stealth is on)")]
        [Min(0.05f)] public float passThroughTickInterval = 0.1f;
        [Tooltip("Safety cap on the pass-through ticking; match the Stealth effect's duration.")]
        [Min(0.1f)] public float passThroughMaxDuration = 4f;

        public override AbilityRuntime CreateRuntime() => new BahadirFeatureRuntime();

        protected override void OnValidate()
        {
            base.OnValidate();
            mode = AbilityMode.Instant;
        }
    }
}
