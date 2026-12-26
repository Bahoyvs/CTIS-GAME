using System;
using CBuilding.Abilities;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.Heroes.Bahadir
{
    /// <summary>
    /// Bahadır's Packet Stacks (GDD Network Sync passive): +2 for each Skill 1, Skill 2 or Ultimate
    /// use, +1 for each Roll, max 10 (gains above the cap are lost, and none during a Ping session).
    /// Server-authoritative; the count replicates to everyone for the HUD meter.
    ///
    /// Gains are here; Ping (BahadirPing) spends them with <see cref="ServerSpend"/>, refunds with
    /// <see cref="ServerRefund"/> and runs the session flag with <see cref="ServerSetSession"/>.
    /// </summary>
    public class BahadirPacketStacks : NetworkBehaviour
    {
        public const int Max = 10;

        [SerializeField] private int gainPerSkill = 2;
        [SerializeField] private int gainPerRoll = 1;

        private readonly NetworkVariable<int> _stacks = new(0);
        private readonly NetworkVariable<bool> _inSession = new(false);
        private AbilityController _abilities;

        /// <summary>Server: (Bahadır, stacks actually gained) a skill or Roll gave stacks. VFX hook (N-03).</summary>
        public static event Action<GameObject, int> OnGained;

        public int Stacks => _stacks.Value;
        public bool InSession => _inSession.Value;

        /// <summary>Any peer: (previous, current).</summary>
        public event Action<int, int> OnStacksChanged;
        public event Action<bool> OnSessionChanged;

        private void Awake() => _abilities = GetComponent<AbilityController>();

        public override void OnNetworkSpawn()
        {
            _stacks.OnValueChanged += HandleStacks;
            _inSession.OnValueChanged += HandleSession;
            if (IsServer && _abilities != null) _abilities.OnAbilityActivated += HandleActivated;
        }

        public override void OnNetworkDespawn()
        {
            _stacks.OnValueChanged -= HandleStacks;
            _inSession.OnValueChanged -= HandleSession;
            if (_abilities != null) _abilities.OnAbilityActivated -= HandleActivated;
        }

        private void HandleStacks(int previous, int current) => OnStacksChanged?.Invoke(previous, current);
        private void HandleSession(bool previous, bool current) => OnSessionChanged?.Invoke(current);

        // OnAbilityActivated is announced to everyone, the server included.
        private void HandleActivated(AbilitySlot slot)
        {
            if (slot == AbilitySlot.Skill1 || slot == AbilitySlot.Skill2 || slot == AbilitySlot.Ultimate)
                ServerAdd(gainPerSkill);
        }

        /// <summary>Owner: he rolled (BahadirRollController).</summary>
        public void OwnerReportRoll()
        {
            if (IsOwner) ReportRollRpc();
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void ReportRollRpc() => ServerAdd(gainPerRoll);

        public void ServerAdd(int amount)
        {
            if (!IsServer || amount <= 0 || _inSession.Value) return;
            int before = _stacks.Value;
            _stacks.Value = Mathf.Min(Max, before + amount);
            if (_stacks.Value > before) OnGained?.Invoke(gameObject, _stacks.Value - before);
        }

        /// <summary>Server: give back stacks spent on Pings that never dropped (works during a session; still capped).</summary>
        public void ServerRefund(int amount)
        {
            if (!IsServer || amount <= 0) return;
            _stacks.Value = Mathf.Min(Max, _stacks.Value + amount);
        }

        /// <summary>Server: spend stacks; false when there aren't enough.</summary>
        public bool ServerSpend(int amount = 1)
        {
            if (!IsServer || amount <= 0 || _stacks.Value < amount) return false;
            _stacks.Value -= amount;
            return true;
        }

        public void ServerSetSession(bool on)
        {
            if (IsServer) _inSession.Value = on;
        }
    }
}
