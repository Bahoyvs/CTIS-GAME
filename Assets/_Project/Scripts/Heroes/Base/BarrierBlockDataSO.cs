using System;
using CBuilding.Abilities;
using CBuilding.Core;
using UnityEngine;

namespace CBuilding.Heroes
{
    /// <summary>
    /// GDD Barrier Block: Right Click instant parry, 1.5 s cooldown, halved on a successful
    /// Block. Assign to a Barrier's Feature slot (HeroController routes Right Click there
    /// only for HeroRole.Barrier). Set <see cref="AbilityDataSO.cooldown"/> = 1.5.
    ///
    /// INTERFACE FOR OTHER SYSTEMS (bosses, hero Features):
    ///  - Nothing to call. Any hit that goes through BaseHero.TakeDamage during the parry
    ///    window is negated automatically (projectiles, melee, boss abilities alike).
    ///    DoT ticks, hazards and heals are never blocked.
    ///  - <see cref="OnBlocked"/> (server, static) fires once per negated hit:
    ///    (blocker hero, the hit, damage negated). A boss checks info.Instigator == itself.
    ///  - <see cref="IsBlocking"/> answers "is this hero inside a parry window right now".
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Abilities/Heroes/Barrier Block", fileName = "Ability_Block")]
    public class BarrierBlockDataSO : AbilityDataSO
    {
        [Header("Block")]
        [Tooltip("Parry window length in seconds (GDD: TBD).")]
        [Min(0.05f)] public float parryWindow = 0.35f;

        /// <summary>Server-only: (blocker, blocked hit, damage negated).</summary>
        public static event Action<BaseHero, DamageInfo, float> OnBlocked;

        /// <summary>Server-only.</summary>
        public static bool IsBlocking(GameObject hero) =>
            hero != null && hero.TryGetComponent(out AbilityController ac) &&
            Runtime.ActiveWindows.TryGetValue(ac, out float end) && Time.time < end;

        public override AbilityRuntime CreateRuntime() => new Runtime();

        protected override void OnValidate()
        {
            base.OnValidate();
            mode = AbilityMode.Instant;
        }

        private class Runtime : AbilityRuntime, IDamageModifier
        {
            internal static readonly System.Collections.Generic.Dictionary<AbilityController, float> ActiveWindows = new();

            private BaseHero _hero;
            private float _windowEnd;
            private bool _succeededThisWindow;

            // After multipliers (so the reported amount is what would have landed), before clamps.
            public int Priority => 250;

            protected override void OnInitialize()
            {
                _hero = Controller.GetComponent<BaseHero>();
                var pipeline = Controller.GetComponent<DamageModifierPipeline>();
                if (pipeline != null) pipeline.Register(this);
                else Debug.LogError("[BarrierBlock] Hero needs a DamageModifierPipeline (comes with StatusEffectController).", Controller);
            }

            public override void Execute()
            {
                _windowEnd = Time.time + ((BarrierBlockDataSO)Data).parryWindow;
                _succeededThisWindow = false;
                ActiveWindows[Controller] = _windowEnd;
            }

            public float Modify(in DamageInfo info, float currentAmount)
            {
                if (Time.time >= _windowEnd || currentAmount <= 0f) return currentAmount;
                if ((info.Flags & (DamageFlags.Healing | DamageFlags.DoT | DamageFlags.Hazard)) != 0) return currentAmount;

                if (!_succeededThisWindow)
                {
                    _succeededThisWindow = true;
                    // Commit already ran with the full cooldown on cast; refunding half = halved cooldown.
                    Controller.Cooldowns.Refund(Slot, Data.cooldown * 0.5f);
                }

                if (_hero != null)
                    CombatLogManager.LogAction(_hero.DisplayName, "blocked", $"{currentAmount:F0} damage", _hero.transform.position);
                OnBlocked?.Invoke(_hero, info, currentAmount);
                return 0f;
            }
        }
    }
}
