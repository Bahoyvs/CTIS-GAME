using CBuilding.Abilities;
using CBuilding.Abilities.Delivery;
using CBuilding.Core;
using UnityEngine;

namespace CBuilding.Heroes.Ironworks
{
    /// <summary>
    /// Ironworks' Primary Attack.
    ///  - Impact Slam: slams a spot in front of him; the enemy closest to that spot takes
    ///    <see cref="slamHit"/>, everyone else in the crack radius takes <see cref="slamSplash"/>
    ///    (GDD: 40% splash — set the splash DamageEffect to 40% of the hit's).
    ///  - Passive: while any deployment is active, a long-range push beam instead
    ///    (<see cref="beam"/>: Line delivery shape + Damage + Displacement Push). The first enemy on
    ///    the line is its primary target, everyone else on it is the splash.
    ///  - Stage upgrades (GDD 03-1; the beam inherits them): Stage 2 the primary target is Stunned;
    ///    Stage 3 it is Crushed instead, the splash Slows, and the slam's splash is bigger and stronger.
    ///    Stage = SectionManager.CurrentSection; Stage 1 (the MVP) is the base form.
    ///  - Overdrive: no Primary Attacks (also locked in AbilityController).
    /// The ComposedAbilitySO assets for slamHit/slamSplash are used for their effect lists
    /// only (their delivery is ignored).
    /// </summary>
    [RequireComponent(typeof(IronworksKit))]
    public class IronworksBasicAttack : MonoBehaviour, IBasicAttackBehaviour
    {
        [Header("Impact Slam")]
        public ComposedAbilitySO slamHit;
        public ComposedAbilitySO slamSplash;
        [Tooltip("Distance from Ironworks to the slam spot.")]
        [Min(0f)] public float slamReach = 1.6f;
        [Min(0.1f)] public float slamRadius = 1.5f;
        public LayerMask hitLayers = ~0;

        [Header("Passive beam (while a deployment is active)")]
        public ComposedAbilitySO beam;

        [Header("Stage 2 / Stage 3 upgrades (slam and beam)")]
        [Tooltip("Stage 2, primary target: Stun, shorter than the attack interval.")]
        public AbilityEffectSO stage2PrimaryEffect;
        [Tooltip("Stage 3, primary target: Crush (replaces the Stage 2 Stun).")]
        public AbilityEffectSO stage3PrimaryEffect;
        [Tooltip("Stage 3, splash targets: Slow.")]
        public AbilityEffectSO stage3SplashEffect;
        [Tooltip("Stage 3: slam splash radius (Stage 1-2 use Slam Radius).")]
        [Min(0.1f)] public float stage3SplashRadius = 1.8f;
        [Tooltip("Stage 3: slam splash damage multiplier.")]
        [Min(1f)] public float stage3SplashDamageMultiplier = 1.5f;

        /// <summary>Server-only, cosmetic: (caster, slam spot, slam direction, primary target or null, stage 1-3).</summary>
        public static event System.Action<GameObject, Vector3, Vector3, GameObject, int> OnSlam;
        /// <summary>Server-only, cosmetic: (caster, direction, beam length, distance along it of every enemy hit).</summary>
        public static event System.Action<GameObject, Vector3, float, float[]> OnBeamFired;

        private static readonly Collider[] Buffer = new Collider[64];
        private static readonly System.Collections.Generic.List<GameObject> Targets = new();
        private IronworksKit _kit;
        private AbilityController _abilities;

        private void Awake()
        {
            _kit = GetComponent<IronworksKit>();
            _abilities = GetComponent<AbilityController>();
        }

        /// <summary>Impact Slam's attack speed (the slamHit asset's attackInterval); the passive beam shares it.</summary>
        public float DefaultAttackInterval => slamHit != null ? slamHit.attackInterval : 0f;

        // Section 4 (the finale) keeps the Stage 3 form.
        private static int Stage => Mathf.Clamp(SectionManager.CurrentSection, 1, 3);

        /// <summary>SERVER-only (HeroController's validated attack path).</summary>
        public void Fire(HeroController hero, Vector3 aimPoint)
        {
            if (_kit.InOverdrive) return;

            Vector3 origin = hero.transform.position;
            Vector3 dir = aimPoint - origin;
            dir.y = 0f;
            dir = dir.sqrMagnitude > 0.01f ? dir.normalized : hero.transform.forward;

            if (_kit.HasActiveDeployment && beam != null) FireBeam(origin, dir);
            else FireSlam(origin, dir);
        }

        private void FireSlam(Vector3 origin, Vector3 dir)
        {
            int stage = Stage;
            Vector3 spot = origin + dir * slamReach;

            // Primary target = valid enemy closest to the slam spot.
            CollectTargets(Physics.OverlapSphereNonAlloc(spot, slamRadius, Buffer, hitLayers, QueryTriggerInteraction.Collide));
            GameObject primary = null;
            float best = float.MaxValue;
            foreach (GameObject root in Targets)
            {
                float sqr = (root.transform.position - spot).sqrMagnitude;
                if (sqr < best) { best = sqr; primary = root; }
            }

            if (primary != null && slamHit != null)
            {
                AbilityTargeting.ApplyEffects(slamHit, primary, gameObject, primary.transform.position, origin);
                ApplyStageEffect(primary, true, stage, origin);
            }

            OnSlam?.Invoke(gameObject, spot, dir, primary, stage);

            if (slamSplash == null) return;
            if (stage >= 3)
                CollectTargets(Physics.OverlapSphereNonAlloc(spot, stage3SplashRadius, Buffer, hitLayers, QueryTriggerInteraction.Collide));
            float multiplier = stage >= 3 ? stage3SplashDamageMultiplier : 1f;
            foreach (GameObject root in Targets)
            {
                if (root == primary) continue;
                AbilityTargeting.ApplyEffects(slamSplash, root, gameObject, root.transform.position, spot, multiplier);
                ApplyStageEffect(root, false, stage, spot);
            }
        }

        private void FireBeam(Vector3 origin, Vector3 dir)
        {
            float length = 10f, width = 1.2f, height = 2f;
            LayerMask layers = hitLayers;
            if (beam.delivery is LineDeliverySO line)
            {
                length = line.length;
                width = line.width;
                height = line.height;
                layers = line.hitLayers;
            }

            CollectTargets(Physics.OverlapBoxNonAlloc(origin + dir * (length * 0.5f),
                new Vector3(width, height, length) * 0.5f, Buffer, Quaternion.LookRotation(dir), layers,
                QueryTriggerInteraction.Collide));

            // Primary target = first enemy on the line.
            GameObject primary = null;
            float best = float.MaxValue;
            var hits = new float[Targets.Count];
            for (int i = 0; i < Targets.Count; i++)
            {
                float along = Mathf.Clamp(Vector3.Dot(Targets[i].transform.position - origin, dir), 0f, length);
                hits[i] = along;
                if (along < best) { best = along; primary = Targets[i]; }
            }

            int stage = Stage;
            foreach (GameObject root in Targets)
            {
                AbilityTargeting.ApplyEffects(beam, root, gameObject, root.transform.position, origin);
                ApplyStageEffect(root, root == primary, stage, origin);
            }
            OnBeamFired?.Invoke(gameObject, dir, length, hits);
        }

        /// <summary>Fills <see cref="Targets"/> with the distinct living enemies among the first n Buffer entries.</summary>
        private void CollectTargets(int n)
        {
            Targets.Clear();
            for (int i = 0; i < n; i++)
            {
                GameObject root = AbilityTargeting.ResolveRoot(Buffer[i]);
                if (AbilityTargeting.PassesFilter(root, gameObject, TeamFilter.Enemies) && !Targets.Contains(root))
                    Targets.Add(root);
            }
        }

        private static bool IsAlive(GameObject target) => target.TryGetComponent(out IDamageable d) && d.IsAlive;

        private void ApplyStageEffect(GameObject target, bool isPrimary, int stage, Vector3 origin)
        {
            AbilityEffectSO effect = isPrimary
                ? (stage >= 3 ? stage3PrimaryEffect : stage == 2 ? stage2PrimaryEffect : null)
                : (stage >= 3 ? stage3SplashEffect : null);
            if (effect == null || !IsAlive(target)) return; // the hit may have killed it
            effect.Apply(new EffectContext(target, gameObject, target.transform.position, origin));
        }
    }
}
