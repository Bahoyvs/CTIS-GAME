using CBuilding.Abilities;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.Heroes.Ironworks
{
    /// <summary>
    /// Base for Ironworks' Skill 1/2 deployments (Hex Barrier, Magnetic Pylon).
    /// GDD: picked up by walking over and recasting the skill (IronworksDeployDataSO),
    /// which triggers <see cref="OnPickedUp"/>; destroyed ones give no pickup bonus.
    /// PREFAB: this subclass + NetworkObject + visual, in the Network Prefabs list.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    public abstract class IronworksDeployment : NetworkBehaviour
    {
        /// <summary>Server-only, cosmetic: (owner kit, deployment position) when a deployment is picked up.</summary>
        public static event System.Action<IronworksKit, Vector3> DeploymentPickedUp;

        public IronworksKit Kit { get; private set; }
        public AbilitySlot Slot { get; private set; }

        /// <summary>Server-only. Call BEFORE Spawn().</summary>
        public void ServerInit(IronworksKit kit, AbilitySlot slot)
        {
            Kit = kit;
            Slot = slot;
        }

        public void ServerPickUp()
        {
            if (!IsServer || !IsSpawned) return;
            DeploymentPickedUp?.Invoke(Kit, transform.position);
            OnPickedUp();
            ServerDestroy();
        }

        public void ServerDestroy()
        {
            if (IsServer && IsSpawned) NetworkObject.Despawn(true);
        }

        public override void OnNetworkSpawn()
        {
            if (IsServer && Kit != null) Kit.ServerRegisterDeployment(Slot, this);
        }

        public override void OnNetworkDespawn()
        {
            if (IsServer && Kit != null) Kit.ServerUnregisterDeployment(this);
        }

        /// <summary>Server: pickup bonus.</summary>
        protected abstract void OnPickedUp();
    }
}
