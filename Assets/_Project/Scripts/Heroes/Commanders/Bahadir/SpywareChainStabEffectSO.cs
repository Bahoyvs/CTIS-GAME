using System;
using System.Collections.Generic;
using CBuilding.Abilities.Delivery;
using CBuilding.Enemies;
using CBuilding.StatusEffects;
using UnityEngine;

namespace CBuilding.Heroes.Bahadir
{
    /// <summary>
    /// Skill 1 Form 1 chain (GDD): when the "1" stabs an enemy that carries Spyware, every
    /// other enemy carrying Spyware within <see cref="chainRange"/> of it is stabbed at the
    /// same time. Sits in CA_Bahadir_Form1's effect list, so it runs on the very enemy the
    /// projectile hit. Put it FIRST in that list: a killing blow would end the target's Spyware.
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Abilities/Heroes/Bahadir/Spyware Chain Stab", fileName = "Fx_SpywareChainStab")]
    public class SpywareChainStabEffectSO : AbilityEffectSO
    {
        /// <summary>Server-side VFX hook: (caster, the Spyware carriers that were stabbed, the hit target first).</summary>
        public static event Action<GameObject, List<BaseEnemy>> OnChainStab;

        [Tooltip("Spyware carriers within this distance of the stabbed target are stabbed too.")]
        [Min(0.5f)] public float chainRange = 8f;
        [Tooltip("What each chained carrier gets (the target itself already got the Form 1 hit).")]
        public AbilityEffectSO[] chainEffects;

        protected override void OnApply(in EffectContext ctx)
        {
            if (!ctx.Target.TryGetComponent(out BaseEnemy target)) return;
            if (!ctx.Target.TryGetComponent(out StatusEffectController status)
                || status.GetActiveEffectOfType<SpywareMarkStatus>() == null) return;

            var stabbed = new List<BaseEnemy> { target };
            float rangeSq = chainRange * chainRange;
            foreach (BaseEnemy carrier in EnemyRegistry.GetAllWithEffect<SpywareMarkStatus>())
            {
                if (carrier == target) continue;
                Vector3 d = carrier.transform.position - target.transform.position;
                d.y = 0f;
                if (d.sqrMagnitude <= rangeSq) stabbed.Add(carrier);
            }
            if (stabbed.Count < 2) return; // no other carrier in range: a plain Form 1 hit

            OnChainStab?.Invoke(ctx.Caster, stabbed);

            for (int i = 1; i < stabbed.Count; i++)
            {
                var chainCtx = new EffectContext(stabbed[i].gameObject, ctx.Caster,
                    stabbed[i].transform.position, ctx.Caster.transform.position);
                foreach (var effect in chainEffects)
                    effect?.Apply(in chainCtx);
            }
        }
    }
}
