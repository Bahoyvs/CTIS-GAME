using System;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.Heroes.Bahadir
{
    /// <summary>
    /// Skill 1 Form 0 ride (GDD): double-pressing Skill 1 while the "0" flies makes Bahadır hop
    /// onto it and ride it to where it stops. The server decides (BahadirSkill1Runtime.TryRecast);
    /// the move itself is owner-authoritative like every hero move, so it's sent to the owner as a
    /// forced lunge at the 0's speed. He rides through enemies (the 0 just stunned them), not walls.
    /// Sits on the Bahadır hero prefab.
    /// </summary>
    [RequireComponent(typeof(HeroController))]
    public class BahadirZeroRide : NetworkBehaviour
    {
        /// <summary>Server: (Bahadır, from, to) a ride started. VFX hook (B-05 hop + trail).</summary>
        public static event Action<GameObject, Vector3, Vector3> OnRideStarted;

        [Tooltip("Shortest a ride can take, so a ride at the end of the 0's path still reads as a hop.")]
        [Min(0.05f)] [SerializeField] private float minRideSeconds = 0.12f;

        /// <summary>Server: ride from where he stands to <paramref name="destination"/> at <paramref name="speed"/>.</summary>
        public void ServerRide(Vector3 destination, float speed)
        {
            if (!IsServer) return;
            OnRideStarted?.Invoke(gameObject, transform.position, destination);
            RideRpc(destination, speed);
        }

        [Rpc(SendTo.Owner)]
        private void RideRpc(Vector3 destination, float speed)
        {
            Vector3 path = destination - transform.position;
            path.y = 0f;
            float distance = path.magnitude;
            if (distance < 0.2f || speed <= 0f) return;

            float duration = Mathf.Max(minRideSeconds, distance / speed);
            if (TryGetComponent(out BahadirGhostController ghost)) ghost.OwnerGhostFor(duration + 0.1f);
            GetComponent<HeroController>().StartAttackLunge(path, distance, duration);
        }
    }
}
