using CBuilding.Abilities.Delivery;
using CBuilding.Core;
using UnityEngine;

namespace CBuilding.Heroes
{
    /// <summary>
    /// Kerem Skill 1 (Arcane): a small explosion around the target the orb passes through,
    /// hitting every valid target in the radius (the pierced enemy included).
    /// Own overlap buffer: this runs inside AbilityProjectile's hit loop, so it must not
    /// share that loop's static buffer.
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Abilities/Heroes/Kerem/Micro Explosion", fileName = "Fx_Kerem_MicroExplosion")]
    public class KeremMicroExplosionEffectSO : AbilityEffectSO
    {
        [Min(0.1f)] public float radius = 1.8f;
        [Min(0f)] public float damage = 12f;
        public LayerMask hitLayers = 1 << 8; // Enemy

        private static readonly Collider[] Buffer = new Collider[32];

        protected override void OnApply(in EffectContext ctx)
        {
            Vector3 center = ctx.Target.transform.position;
            int count = Physics.OverlapSphereNonAlloc(center, radius, Buffer, hitLayers, QueryTriggerInteraction.Collide);

            for (int i = 0; i < count; i++)
            {
                GameObject root = AbilityTargeting.ResolveRoot(Buffer[i]);
                if (!AbilityTargeting.PassesFilter(root, ctx.Caster, appliesTo)) continue;
                if (!root.TryGetComponent<IDamageable>(out var damageable)) continue;

                // A collider-rich enemy may appear twice; acceptable for a micro-burst.
                damageable.TakeDamage(new DamageInfo(
                    damage, Buffer[i].ClosestPoint(center), root.transform.position - center, 0f,
                    ctx.Caster, DamageFlags.Ability));
            }
            // Hook: micro-explosion VFX.
        }
    }
}
