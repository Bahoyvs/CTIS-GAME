using System.Collections;
using CBuilding.Abilities;
using CBuilding.Abilities.Delivery;
using CBuilding.Core;
using UnityEngine;

namespace CBuilding.Heroes
{
    /// <summary>
    /// Kerem Skill 1 (Arcane): a few rapid small explosions around the target the orb passes
    /// through, each hitting every valid target in the radius (the pierced enemy included).
    /// They follow the target; if it dies, the rest go off where it was.
    /// Own overlap buffer: this runs inside AbilityProjectile's hit loop, so it must not
    /// share that loop's static buffer.
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Abilities/Heroes/Kerem/Micro Explosion", fileName = "Fx_Kerem_MicroExplosion")]
    public class KeremMicroExplosionEffectSO : AbilityEffectSO
    {
        [Min(0.1f)] public float radius = 1.8f;
        [Tooltip("Damage of EACH explosion.")]
        [Min(0f)] public float damage = 4f;
        [Tooltip("Explosions per pierced enemy. The orb prefab's AbilityProjectileVfx shows as many (hitRepeats).")]
        [Min(1)] public int count = 3;
        [Tooltip("Seconds between two explosions.")]
        [Min(0.02f)] public float interval = 0.12f;
        public LayerMask hitLayers = 1 << 8; // Enemy

        private static readonly Collider[] Buffer = new Collider[32];

        protected override void OnApply(in EffectContext ctx)
        {
            Vector3 center = ctx.Target.transform.position;
            Explode(center, ctx.Caster);

            // Runs on Kerem: the orb may be gone before the last explosion.
            if (count > 1 && ctx.Caster.TryGetComponent<AbilityController>(out var runner))
                runner.StartCoroutine(Repeat(ctx.Target, center, ctx.Caster));
        }

        private IEnumerator Repeat(GameObject target, Vector3 center, GameObject caster)
        {
            var body = target.GetComponent<IDamageable>();
            for (int i = 1; i < count; i++)
            {
                yield return new WaitForSeconds(interval);
                if (target != null && body != null && body.IsAlive) center = target.transform.position;
                Explode(center, caster);
            }
        }

        private void Explode(Vector3 center, GameObject caster)
        {
            int hits = Physics.OverlapSphereNonAlloc(center, radius, Buffer, hitLayers, QueryTriggerInteraction.Collide);

            for (int i = 0; i < hits; i++)
            {
                GameObject root = AbilityTargeting.ResolveRoot(Buffer[i]);
                if (!AbilityTargeting.PassesFilter(root, caster, appliesTo)) continue;
                if (!root.TryGetComponent<IDamageable>(out var damageable)) continue;

                // A collider-rich enemy may appear twice; acceptable for a micro-burst.
                damageable.TakeDamage(new DamageInfo(
                    damage, Buffer[i].ClosestPoint(center), root.transform.position - center, 0f,
                    caster, DamageFlags.Ability));
            }
        }
    }
}
