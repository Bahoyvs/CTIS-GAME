using CBuilding.Core;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Client-side pixel art effects for an AbilityProjectile (Pierce Bolt and anything built
    /// like it). Sits on the projectile prefab next to AbilityProjectile:
    ///   - muzzle: played once where the projectile spawns, on every client;
    ///   - flightVisual: a looping PixelFxSprite child that follows the flight direction;
    ///   - hit: played each time the projectile hits an enemy and keeps going;
    ///   - end: played where it dissipates (wall, max range or last pierce).
    /// AbilityProjectile is server-only, so hits and the end reach clients through the
    /// ClientRpcs below. Any slot may be left empty. Never touches gameplay.
    /// </summary>
    public class AbilityProjectileVfx : NetworkBehaviour
    {
        [SerializeField] private PixelFxSprite muzzle;
        [Tooltip("The looping in-flight sprite: a child of this prefab.")]
        [SerializeField] private PixelFxSprite flightVisual;
        [SerializeField] private PixelFxSprite hit;
        [Tooltip("Other versions of the hit: each one played picks at random among these and Hit, so a crowd doesn't pop in step.")]
        [SerializeField] private PixelFxSprite[] hitVariants = System.Array.Empty<PixelFxSprite>();
        [SerializeField] private PixelFxSprite end;
        [Tooltip("The hit is shown this much later: for a big hit radius, when the visible projectile arrives.")]
        [Min(0f)] [SerializeField] private float hitDelay;
        [Tooltip("How many hits are shown per enemy, one after the other (Kerem's Arcane: rapid micro-explosions).")]
        [Min(1)] [SerializeField] private int hitRepeats = 1;
        [Tooltip("Seconds between two of them.")]
        [Min(0f)] [SerializeField] private float hitRepeatInterval = 0.12f;
        [Tooltip("The repeats land up to this far from the first one.")]
        [Min(0f)] [SerializeField] private float hitRepeatScatter;
        [Tooltip("Play the hit on the target's body (its sprite's centre) instead of where the projectile touched it.")]
        [SerializeField] private bool hitOnTargetBody;
        [Tooltip("Play the hit where the projectile's path crosses the target's body, and the end at the front of the last " +
                 "target's body. For projectiles whose hit radius is much bigger than they look.")]
        [SerializeField] private bool hitOnPath;
        [Tooltip("Skip the hit effect on the last target, where only the end effect should play (Kerem: pierce, then shatter).")]
        [SerializeField] private bool hitOnlyWhenPiercing;
        [Tooltip("Screen shake on every client near the throw (Bahadır's Form 0). 0 = none.")]
        [Min(0f)] [SerializeField] private float spawnShake;
        [Tooltip("Only cameras within this distance of the throw shake.")]
        [Min(0f)] [SerializeField] private float spawnShakeMaxDistance = 18f;

        public override void OnNetworkSpawn()
        {
            PixelFxSprite.Spawn(muzzle, transform.position, transform.forward);
            if (flightVisual != null) flightVisual.SetDirection(transform.forward);

            if (spawnShake > 0f && GameFeelManager.Instance != null && Camera.main != null)
            {
                Vector3 d = Camera.main.transform.position - transform.position;
                d.y = 0f; // top-down camera: compare ground distance, not height
                if (d.magnitude <= spawnShakeMaxDistance) GameFeelManager.Instance.RequestScreenShake(spawnShake);
            }
        }

        private void LateUpdate()
        {
            // Follows a retarget snap too (the rotation is replicated).
            if (flightVisual != null) flightVisual.SetDirection(transform.forward);
        }

        /// <summary>Server: the projectile hit an enemy at this point. last: it ends here instead of going through.</summary>
        public void ServerPlayHit(Vector3 position, GameObject target = null, bool last = false)
        {
            if (hit == null || (last && hitOnlyWhenPiercing)) return;
            if (hitOnTargetBody && target != null)
            {
                var body = target.GetComponentInChildren<SpriteRenderer>();
                if (body != null) position = body.transform.position;
            }
            if (hitOnPath) position = OnPath(target, 0f);
            PlayHitClientRpc(position, transform.forward);
        }

        /// <summary>Where the flight path passes the target, stopping this far before its middle.</summary>
        private Vector3 OnPath(GameObject target, float before)
        {
            if (target == null) return transform.position;
            Vector3 dir = transform.forward;
            return transform.position + dir * Mathf.Max(0f, Vector3.Dot(target.transform.position - transform.position, dir) - before);
        }

        /// <summary>Server: the projectile is about to despawn at this point (lastTarget: because it hit this one).</summary>
        public void ServerPlayEnd(Vector3 position, GameObject lastTarget = null)
        {
            if (hitOnPath && lastTarget != null) position = OnPath(lastTarget, 0.2f);
            if (flightVisual != null) flightVisual.gameObject.SetActive(false);
            if (end != null) PlayEndClientRpc(position, transform.forward);
        }

        [ClientRpc]
        private void PlayHitClientRpc(Vector3 position, Vector3 direction)
        {
            int pick = Random.Range(0, hitVariants.Length + 1);
            for (int i = 0; i < hitRepeats; i++)
            {
                int version = (pick + i) % (hitVariants.Length + 1); // the repeats don't all look the same
                Vector2 off = i == 0 ? Vector2.zero : Random.insideUnitCircle * hitRepeatScatter;
                PixelFxSprite fx = PixelFxSprite.Spawn(version == 0 ? hit : hitVariants[version - 1],
                    position + new Vector3(off.x, 0f, off.y), direction);
                if (fx != null) fx.Delay(hitDelay + i * hitRepeatInterval);
            }
        }

        [ClientRpc]
        private void PlayEndClientRpc(Vector3 position, Vector3 direction)
        {
            if (flightVisual != null) flightVisual.gameObject.SetActive(false);
            PixelFxSprite.Spawn(end, position, direction);
        }
    }
}
