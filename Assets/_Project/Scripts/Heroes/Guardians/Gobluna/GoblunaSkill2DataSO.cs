using CBuilding.Abilities;
using CBuilding.Abilities.Delivery;
using UnityEngine;

namespace CBuilding.Heroes.Gobluna
{
    /// <summary>
    /// Skill2: Green Fire Purge &amp; Stun. NO base cooldown — availability is gated
    /// entirely by GoblunaSkill2Controller's lock/resource state machine (see that class
    /// for the full design note). This asset only carries the composable cone and the
    /// runtime binding, mirroring BahadirSkill2DataSO's shape.
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Abilities/Heroes/Gobluna/Skill2", fileName = "Ability_Gobluna_Skill2")]
    public class GoblunaSkill2DataSO : AbilityDataSO
    {
        [Header("Composable cone (the Step-1 cast)")]
        [Tooltip("CA_Gobluna_S2_Cone — Arc delivery (~180°), ApplyStatus(Fx_GreenFire) → Enemies, TeamFilter = Enemies.")]
        public ComposedAbilitySO coneAbility;

        [Header("HUD art (GOB-UI-01 / UI-03)")]
        [Tooltip("Icon shown while Step 2 (the purge-stun) is armed: locked + bar full. Normal state uses 'icon'.")]
        public Sprite detonateIcon;
        [Tooltip("12 radial fill states, 0% -> 100%, drawn around the icon while Skill2 is locked.")]
        public Sprite[] fillRingStates;
        [Tooltip("Looping ring shown when the bar is full.")]
        public Sprite[] fullRingLoop;
        [Min(1f)] public float fullRingFps = 10f;

        /// <summary>Variant 1 = Step 2 armed (detonate icon).</summary>
        public override Sprite GetIcon(int variant) => variant == 1 && detonateIcon != null ? detonateIcon : icon;

        public override AbilityRuntime CreateRuntime() => new GoblunaSkill2Runtime();

        protected override void OnValidate()
        {
            base.OnValidate();
            mode = AbilityMode.Instant;
            cooldown = 0f; // the lock IS the cooldown
        }
    }
}
