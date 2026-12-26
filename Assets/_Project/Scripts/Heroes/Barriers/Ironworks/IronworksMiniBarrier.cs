using Unity.Netcode;
using UnityEngine;

namespace CBuilding.Heroes.Ironworks
{
    /// <summary>
    /// Ultimate mini-barrier dropped behind Ironworks while he runs in Overdrive. Blocking
    /// enemies is the prefab's carving NavMeshObstacle; this only despawns it on time.
    /// PREFAB: this + NetworkObject + NavMeshObstacle (Carve) + visual, in Network Prefabs.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    public class IronworksMiniBarrier : NetworkBehaviour
    {
        private float _despawnAt = float.MaxValue;

        /// <summary>Server-only, cosmetic: fires right before it despawns on time.</summary>
        public event System.Action ServerEnding;

        /// <summary>Server-only, before Spawn().</summary>
        public void ServerSetLifetime(float seconds) => _despawnAt = Time.time + seconds;

        private void Update()
        {
            if (!IsServer || !IsSpawned || Time.time < _despawnAt) return;
            ServerEnding?.Invoke();
            NetworkObject.Despawn(true);
        }
    }
}
