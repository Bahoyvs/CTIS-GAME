using CBuilding.Abilities;
using CBuilding.StatusEffects;
using UnityEngine;

namespace CBuilding.Heroes.Ironworks
{
    /// <summary>
    /// Ultimate — Overdrive Overlord (GDD). Values only; IronworksKit runs the mode.
    /// No Primary Attacks during it (IronworksBasicAttack). Deployments can still be picked up.
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Abilities/Heroes/Ironworks/Ultimate", fileName = "Ability_Ironworks_Ult")]
    public class IronworksUltimateDataSO : AbilityDataSO
    {
        [Header("Overdrive")]
        [Min(0.5f)] public float duration = 8f;
        [Min(1f)] public float moveSpeedMultiplier = 1.5f;
        [Tooltip("GDD: passive Shield interval 6 s → 3 s.")]
        [Min(0.1f)] public float passiveShieldInterval = 3f;
        [Tooltip("GDD: absorbed-damage heal 10% → 25%.")]
        [Range(0f, 1f)] public float absorbHealFraction = 0.25f;
        [Tooltip("GDD TBD: Skills 1 and 2 may be disabled if too strong.")]
        public bool disableSkillsDuringOverdrive = false;

        [Header("Taunt (every 3 s, nearby enemies)")]
        [Min(0.1f)] public float tauntInterval = 3f;
        [Min(0.5f)] public float tauntRadius = 7f;
        [Min(0.1f)] public float tauntDuration = 3f;

        [Header("Mini-barriers")]
        public IronworksMiniBarrier miniBarrierPrefab;
        [Min(0.5f)] public float miniBarrierSpacing = 2f;
        [Min(0.1f)] public float miniBarrierLifetime = 3f;

        [Header("Cheat death")]
        [Tooltip("GDD: returns with 1 HP and a Shield of 50% max HP.")]
        [Range(0f, 2f)] public float cheatDeathShieldFraction = 0.5f;
        [Tooltip("HUD marker (Royal Reboot icon) while cheat death is still available. No gameplay effect; keep its duration = the Overdrive duration.")]
        public EffectDataSO cheatDeathReadyEffect;

        public override AbilityRuntime CreateRuntime() => new Runtime();

        protected override void OnValidate()
        {
            base.OnValidate();
            mode = AbilityMode.Instant;
        }

        private class Runtime : AbilityRuntime
        {
            private IronworksKit _kit;

            protected override void OnInitialize() => _kit = Controller.GetComponent<IronworksKit>();

            public override bool CanActivate() => _kit != null && !_kit.InOverdrive;

            public override void Execute() => _kit.ServerBeginOverdrive((IronworksUltimateDataSO)Data);
        }
    }
}
