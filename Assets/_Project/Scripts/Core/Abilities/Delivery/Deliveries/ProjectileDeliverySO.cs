using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.Abilities.Delivery
{
    /// <summary>
    /// Spawns 1..N networked projectiles toward the aim point.
    ///   Kerem S1  = count 1 + explosionRadius (exploding energy ball)
    ///   Gobluna S1= count 3, small spreadAngle, pierceCount 99 (piercing arrows,
    ///               effects: Damage→Enemies + Heal→Allies)
    ///   TL S2     = count 8, radialSpread (vines in all directions)
    ///   AP S1     = count 1 (marking bullet → mark via ApplyStatusEffectSO)
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Abilities/Deliveries/Projectile", fileName = "Del_Projectile")]
    public class ProjectileDeliverySO : AbilityDeliverySO
    {
        [Header("Prefab (AbilityProjectile + NetworkObject + NetworkTransform, in Network Prefabs list)")]
        public NetworkObject projectilePrefab;

        [Header("Volley")]
        [Min(1)] public int count = 1;
        [Tooltip("Total fan angle for count > 1. Ignored when radialSpread is on.")]
        [Range(0f, 180f)] public float spreadAngle = 20f;
        [Tooltip("Distribute projectiles over a full 360° circle (TL's 8-way vines).")]
        public bool radialSpread = false;
        [Tooltip("> 0 = the volley flies PARALLEL (all along the aim direction), side by side this many world units apart, instead of fanning out. Ignored when radialSpread is on. Gobluna S1: 3 parallel darts.")]
        [Min(0f)] public float parallelSpacing = 0f;

        [Header("Flight")]
        [Min(0.1f)] public float speed = 14f;
        [Min(0.5f)] public float maxRange = 12f;
        [Tooltip("How many targets one projectile can hit before despawning. 1 = stops on first hit; 99 ≈ full pierce. GS-17's maxPierceHits — 'pierce 1, dissipate on the 2nd hit' = 2. (Kerem basic attack, Pierce Bolt S1→S2.)")]
        [Min(1)] public int pierceCount = 1;
        [Tooltip("Extra damage for each enemy already pierced, as a fraction: 0.15 = 1st hit x1, 2nd x1.15, 3rd x1.30... (Pierce Bolt S2). 0 = off.")]
        [Min(0f)] public float damageBonusPerPierce = 0f;
        [Tooltip("If > 0: on each hit (and at max range), also detonate an AoE of this radius.")]
        [Min(0f)] public float explosionRadius = 0f;
        [Tooltip("Damage scale for enemies caught in the explosion (the enemy that was hit directly is never hit twice). Flak Shot: 0.3 = 30% splash. 1 = full damage.")]
        [Range(0f, 1f)] public float explosionDamageMultiplier = 1f;
        [Tooltip("Off = the explosion only happens on a hit or a wall, not when the projectile fizzles at max range (Flak Shot detonates on the first enemy it strikes).")]
        public bool explodeAtMaxRange = true;
        public LayerMask hitLayers = ~0;

        [Header("Walls (GS-17 §7.2 — Pierce Bolt S3)")]
        [Tooltip("If off, the projectile detonates when it touches wallLayers. On = flies through terrain.")]
        public bool canPierceWalls = false;
        [Tooltip("Terrain/obstacle layers that block non-wall-piercing projectiles. None = walls never block (legacy behavior).")]
        public LayerMask wallLayers = 0;

        [Header("Approach retarget (GS-17 §7.2 / rec #12 — Rapid Needle S3)")]
        [Tooltip("Cone-limited retarget-on-approach, NOT true homing: the projectile flies straight and only snaps toward a nearby enemy near the END of its path if it is about to miss. Keeps aim meaningful; forgives near-misses.")]
        public bool retargetOnApproach = false;
        [Tooltip("Retarget only activates in the last fraction of maxRange (0.25 = final quarter).")]
        [Range(0.05f, 1f)] public float retargetWindowFraction = 0.25f;
        [Tooltip("Max angle off the flight direction a snap candidate may sit at.")]
        [Range(1f, 90f)] public float retargetConeDeg = 30f;
        [Tooltip("Max distance to a snap candidate.")]
        [Min(0.1f)] public float retargetRadius = 2.5f;

        public override void Execute(in AbilityCastContext ctx)
        {
            if (projectilePrefab == null)
            {
                Debug.LogWarning($"[{name}] No projectilePrefab assigned.");
                return;
            }

            Vector3 baseDir = ctx.AimPoint - ctx.Origin;
            baseDir.y = 0f;
            baseDir = baseDir.sqrMagnitude > 0.01f ? baseDir.normalized : ctx.Caster.transform.forward;

            bool parallel = !radialSpread && parallelSpacing > 0f && count > 1;
            Vector3 side = Vector3.Cross(Vector3.up, baseDir); // right of the aim direction

            // Shared by the whole volley, so effects can tell a target's first hit from the rest.
            var volleyHits = count > 1 ? new HashSet<GameObject>() : null;

            for (int i = 0; i < count; i++)
            {
                float angle;
                Vector3 lateral = Vector3.zero;
                if (parallel)
                {
                    // Side by side, centred on the aim line: -(n-1)/2 .. +(n-1)/2 spacings.
                    angle = 0f;
                    lateral = side * ((i - (count - 1) * 0.5f) * parallelSpacing);
                }
                else if (radialSpread)
                {
                    angle = (360f / count) * i;
                }
                else
                {
                    // Fan centered on the aim direction: -spread/2 .. +spread/2
                    angle = count > 1 ? Mathf.Lerp(-spreadAngle * 0.5f, spreadAngle * 0.5f, i / (count - 1f)) : 0f;
                }

                Vector3 dir = Quaternion.Euler(0f, angle, 0f) * baseDir;
                Vector3 spawnPos = ctx.Origin + dir * 0.6f + lateral + Vector3.up * 0.5f;

                NetworkObject instance = Object.Instantiate(
                    projectilePrefab, spawnPos, Quaternion.LookRotation(dir));

                if (instance.TryGetComponent<AbilityProjectile>(out var projectile))
                {
                    projectile.ServerConfigure(ctx.Ability, this, ctx.Caster, dir, volleyHits); // BEFORE Spawn
                }
                instance.Spawn(true);
            }
        }
    }
}
