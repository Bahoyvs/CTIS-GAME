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
        [SerializeField] private PixelFxSprite end;
        [Tooltip("Play the hit on the target's body (its sprite's centre) instead of where the projectile touched it.")]
        [SerializeField] private bool hitOnTargetBody;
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

        /// <summary>Server: the projectile went through an enemy at this point.</summary>
        public void ServerPlayHit(Vector3 position, GameObject target = null)
        {
            if (hit == null) return;
            if (hitOnTargetBody && target != null)
            {
                var body = target.GetComponentInChildren<SpriteRenderer>();
                if (body != null) position = body.transform.position;
            }
            PlayHitClientRpc(position, transform.forward);
        }

        /// <summary>Server: the projectile is about to despawn at this point.</summary>
        public void ServerPlayEnd(Vector3 position)
        {
            if (flightVisual != null) flightVisual.gameObject.SetActive(false);
            if (end != null) PlayEndClientRpc(position, transform.forward);
        }

        [ClientRpc]
        private void PlayHitClientRpc(Vector3 position, Vector3 direction)
        {
            PixelFxSprite.Spawn(hit, position, direction);
        }

        [ClientRpc]
        private void PlayEndClientRpc(Vector3 position, Vector3 direction)
        {
            if (flightVisual != null) flightVisual.gameObject.SetActive(false);
            PixelFxSprite.Spawn(end, position, direction);
        }
    }
}
