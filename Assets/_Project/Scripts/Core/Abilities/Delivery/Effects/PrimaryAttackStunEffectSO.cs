using CBuilding.Core;
using CBuilding.Data;
using CBuilding.Enemies;
using CBuilding.StatusEffects;
using UnityEngine;

namespace CBuilding.Abilities.Delivery
{
    /// <summary>
    /// A Stun that comes from a Primary Attack (Trinity Brawler's 3rd hit; later Impact
    /// Slam S2, Flak Shot S3, Duelist's Advance S3). GDD 03-1 §Rules: "Stuns from Primary
    /// Attacks do not affect Stage Bosses; against bosses they deal a small bonus damage
    /// instead." Non-boss targets get the status normally.
    /// TODO (GDD): Elite enemies have diminishing returns against Primary Attack Stuns.
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Abilities/Effects/Primary Attack Stun", fileName = "Fx_PrimaryStun")]
    public class PrimaryAttackStunEffectSO : AbilityEffectSO
    {
        [Tooltip("The Stun status (EffectDataSO with controlFlags = Stun) applied to non-boss targets.")]
        public EffectDataSO stunEffect;
        [Tooltip("Flat damage dealt to a Stage Boss instead of the Stun.")]
        [Min(0f)] public float bossBonusDamage = 50f;

        protected override void OnApply(in EffectContext ctx)
        {
            if (ctx.Target.TryGetComponent<BaseEnemy>(out var enemy) && enemy.Tier == EnemyTier.Boss)
            {
                if (bossBonusDamage > 0f && ctx.Target.TryGetComponent<IDamageable>(out var damageable))
                {
                    Vector3 dir = ctx.Target.transform.position - ctx.CastOrigin;
                    damageable.TakeDamage(new DamageInfo(
                        bossBonusDamage * ctx.DamageMultiplier, ctx.HitPoint, dir, 0f, ctx.Caster, DamageFlags.Ability));
                }
                return;
            }

            if (stunEffect != null && ctx.Target.TryGetComponent<StatusEffectController>(out var status))
                status.ApplyEffect(stunEffect, ctx.Caster);
        }
    }
}
