using Unity.Netcode;
using UnityEngine;
using CBuilding.Core;

namespace CBuilding.Bosses
{
    /// <summary>
    /// Wall Weaver's Siphon Bulwark: a child of the boss prefab placed in front of it, with a
    /// collider on the Enemy layer. While raised it is its own IDamageable, so hero projectiles
    /// stop on it (AbilityTargeting resolves this component before the boss) and drain its
    /// Fortification Points. Lowered = IsAlive false: hits pass through as if it weren't there.
    /// SERVER owns FP; clients read the NetworkVariables for the visual and the FP bar.
    /// </summary>
    public class SiphonBulwark : NetworkBehaviour, IDamageable
    {
        [SerializeField] private GameObject visual;

        private readonly NetworkVariable<float> _netFp = new(
            0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        public bool IsAlive => _netFp.Value > 0f;
        public float Fp => _netFp.Value;

        public override void OnNetworkSpawn()
        {
            _netFp.OnValueChanged += HandleFpChanged;
            HandleFpChanged(0f, _netFp.Value);
        }

        public override void OnNetworkDespawn() => _netFp.OnValueChanged -= HandleFpChanged;

        private void HandleFpChanged(float previous, float current)
        {
            if (visual != null) visual.SetActive(current > 0f);
        }

        /// <summary>Server. Raises the barrier with full FP.</summary>
        public void Raise(float fp)
        {
            if (!IsServer) return;
            _netFp.Value = fp;
        }

        /// <summary>Server. Lowers it and returns the FP that was left.</summary>
        public float Lower()
        {
            float left = _netFp.Value;
            if (IsServer) _netFp.Value = 0f;
            return left;
        }

        public void TakeDamage(in DamageInfo info)
        {
            if (!IsServer || !IsAlive || info.IsHealing) return;
            _netFp.Value = Mathf.Max(0f, _netFp.Value - info.Amount);
        }

        public void Die() => Lower();
    }
}
