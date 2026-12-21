using CBuilding.Abilities;
using CBuilding.Abilities.Delivery;
using UnityEngine;

namespace CBuilding.Heroes.Ironworks
{
    /// <summary>
    /// Ironworks' Primary Attack (MVP: base forms only, no Stage upgrades).
    ///  - Impact Slam: slams a spot in front of him; the enemy closest to that spot takes
    ///    <see cref="slamHit"/>, everyone else in the crack radius takes <see cref="slamSplash"/>
    ///    (GDD: 40% splash — set the splash DamageEffect to 40% of the hit's).
    ///  - Passive: while any deployment is active, a long-range push beam instead
    ///    (<see cref="beam"/>: Line delivery + Damage + Displacement Push).
    ///  - Overdrive: no Primary Attacks.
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

        /// <summary>Server-only, cosmetic: (caster, slam spot, slam direction, primary target or null).</summary>
        public static event System.Action<GameObject, Vector3, Vector3, GameObject> OnSlam;
        /// <summary>Server-only, cosmetic: (caster, beam origin, direction, visible length, true if it ended on an enemy).</summary>
        public static event System.Action<GameObject, Vector3, Vector3, float, bool> OnBeamFired;

        private static readonly Collider[] Buffer = new Collider[32];
        private IronworksKit _kit;
        private AbilityController _abilities;

        private void Awake()
        {
            _kit = GetComponent<IronworksKit>();
            _abilities = GetComponent<AbilityController>();
        }

        /// <summary>Impact Slam's attack speed (the slamHit asset's attackInterval); the passive beam shares it.</summary>
        public float DefaultAttackInterval => slamHit != null ? slamHit.attackInterval : 0f;

        /// <summary>SERVER-only (HeroController's validated attack path).</summary>
        public void Fire(HeroController hero, Vector3 aimPoint)
        {
            if (_kit.InOverdrive) return;

            if (_kit.HasActiveDeployment && beam != null)
            {
                beam.ExecuteDelivery(_abilities, aimPoint);
                RaiseBeamFired(hero, aimPoint);
                return;
            }

            Vector3 origin = hero.transform.position;
            Vector3 dir = aimPoint - origin;
            dir.y = 0f;
            dir = dir.sqrMagnitude > 0.01f ? dir.normalized : hero.transform.forward;
            Vector3 spot = origin + dir * slamReach;

            int n = Physics.OverlapSphereNonAlloc(spot, slamRadius, Buffer, hitLayers, QueryTriggerInteraction.Collide);

            // Primary target = valid enemy closest to the slam spot.
            GameObject primary = null;
            float best = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                GameObject root = AbilityTargeting.ResolveRoot(Buffer[i]);
                if (!AbilityTargeting.PassesFilter(root, gameObject, TeamFilter.Enemies)) continue;
                float sqr = (root.transform.position - spot).sqrMagnitude;
                if (sqr < best) { best = sqr; primary = root; }
            }

            if (primary != null && slamHit != null)
                AbilityTargeting.ApplyEffects(slamHit, primary, gameObject, primary.transform.position, origin);

            OnSlam?.Invoke(gameObject, spot, dir, primary);

            if (slamSplash == null) return;
            var done = new System.Collections.Generic.HashSet<GameObject> { primary };
            for (int i = 0; i < n; i++)
            {
                GameObject root = AbilityTargeting.ResolveRoot(Buffer[i]);
                if (root == null || !done.Add(root)) continue;
                if (!AbilityTargeting.PassesFilter(root, gameObject, TeamFilter.Enemies)) continue;
                AbilityTargeting.ApplyEffects(slamSplash, root, gameObject, Buffer[i].ClosestPoint(spot), spot);
            }
        }

        // Cosmetic only: where the beam visibly ends (first enemy on the line, else full length).
        private void RaiseBeamFired(HeroController hero, Vector3 aimPoint)
        {
            if (OnBeamFired == null) return;
            Vector3 origin = hero.transform.position;
            Vector3 dir = aimPoint - origin;
            dir.y = 0f;
            dir = dir.sqrMagnitude > 0.01f ? dir.normalized : hero.transform.forward;

            float length = 8f, radius = 0.5f;
            LayerMask layers = hitLayers;
            if (beam.delivery is LineDeliverySO line)
            {
                length = line.length;
                radius = Mathf.Max(0.1f, line.width * 0.25f);
                layers = line.hitLayers;
            }
            bool hit = Physics.SphereCast(origin + Vector3.up * 0.5f, radius, dir, out RaycastHit h, length, layers,
                QueryTriggerInteraction.Collide);
            OnBeamFired.Invoke(gameObject, origin, dir, hit ? Mathf.Max(0.3f, h.distance) : length, hit);
        }
    }
}
