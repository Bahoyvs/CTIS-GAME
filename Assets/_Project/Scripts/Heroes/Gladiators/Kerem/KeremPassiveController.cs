using System;
using System.Collections.Generic;
using CBuilding.Abilities;
using CBuilding.Abilities.Delivery;
using CBuilding.Core;
using CBuilding.Enemies;
using CBuilding.StatusEffects;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.Heroes
{
    /// <summary>
    /// Kerem Passive — Chain Malfunction (server-only, sibling of AbilityController).
    /// On a Kerem kill:
    ///   1. the enemy explodes (explosionAbility fired at the corpse),
    ///   2. the charge clocks of Skill 1 and Skill 2 are reduced by cooldownReduction,
    ///   3. one spirit is released per filled mark segment on the corpse. A spirit jumps
    ///      to the nearest different enemy, deals Damage + Slow (spiritAbility's effects),
    ///      and jumps again every spiritInterval for spiritLifetime. If its host dies, its
    ///      lifetime is renewed. Max maxSpirits alive.
    /// Kills are queued and resolved in Update: an explosion can kill again, and resolving
    /// it inside the kill event would re-enter the shared delivery overlap buffer.
    /// </summary>
    [RequireComponent(typeof(AbilityController))]
    public class KeremPassiveController : NetworkBehaviour, IPassiveProcSource
    {
        [Header("Explosion")]
        [Tooltip("CA_Kerem_Passive_Explosion — Point Area (castRange large, so it centers on the corpse) + Damage.")]
        [SerializeField] private ComposedAbilitySO explosionAbility;
        [Tooltip("GDD TBD (~0.2 s): reduction of Skill 1's and Skill 2's charge clocks per kill.")]
        [Min(0f)] [SerializeField] private float cooldownReduction = 0.2f;

        [Header("Spirits")]
        [Tooltip("CA_Kerem_Passive_Spirit — only its effects are used (Damage + Slow); delivery is ignored.")]
        [SerializeField] private ComposedAbilitySO spiritAbility;
        [Min(0.5f)] [SerializeField] private float spiritRange = 8f;
        [Min(0.1f)] [SerializeField] private float spiritInterval = 3f;
        [Min(0.1f)] [SerializeField] private float spiritLifetime = 12f;
        [Min(0)] [SerializeField] private int maxSpirits = 8;

        /// <summary>What clients need to draw one spirit (KeremPassiveVfx). Written only when it is born, jumps or is renewed.</summary>
        public struct SpiritState : INetworkSerializable, IEquatable<SpiritState>
        {
            public ushort Id;
            public ulong HostId;      // NetworkObjectId of the enemy it last jumped to
            public Vector3 From, To;  // that jump
            public byte Jumps, Renewals; // counters: a change means it happened again

            public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
            {
                serializer.SerializeValue(ref Id);
                serializer.SerializeValue(ref HostId);
                serializer.SerializeValue(ref From);
                serializer.SerializeValue(ref To);
                serializer.SerializeValue(ref Jumps);
                serializer.SerializeValue(ref Renewals);
            }

            public bool Equals(SpiritState o) => Id == o.Id && HostId == o.HostId && From == o.From && To == o.To
                                                 && Jumps == o.Jumps && Renewals == o.Renewals;
        }

        private class Spirit
        {
            public SpiritState State;
            public BaseEnemy Host;
            public Vector3 Position;
            public float ExpireTime;
            public float NextJumpTime;
        }

        private readonly List<Spirit> _spirits = new();
        private readonly Queue<(Vector3 pos, int segments, BaseEnemy enemy)> _pendingKills = new();
        private readonly List<ulong> _burstIds = new();
        private readonly List<Vector3> _burstPoints = new();
        private AbilityController _abilities;
        private ushort _nextSpiritId;
        private bool _spiritsChanged, _cooldownMoved;

        private readonly NetworkList<SpiritState> _spiritStates = new(
            readPerm: NetworkVariableReadPermission.Everyone,
            writePerm: NetworkVariableWritePermission.Server);

        /// <summary>Every client: the living spirits.</summary>
        public NetworkList<SpiritState> SpiritStates => _spiritStates;

        /// <summary>Every client: these enemies (NetworkObjectIds, positions) exploded, in chain order. Cosmetic.</summary>
        public event Action<ulong[], Vector3[]> OnMalfunction;

        /// <summary>Every client: a kill shortened at least one running cooldown. Cosmetic.</summary>
        public event Action OnRecharged;

        /// <summary>Owner: a kill set the passive off (the HUD's passive icon flashes).</summary>
        public event Action OnPassiveProc;

        /// <summary>Server: active spirit count (Ultimate/UI hooks, debugging).</summary>
        public int SpiritCount => _spirits.Count;

        private void Awake() => _abilities = GetComponent<AbilityController>();

        public override void OnNetworkSpawn()
        {
            if (!IsServer) return;
            TeamEventBus.OnAllyKilledEnemy += HandleKill;
            _abilities.Cooldowns.OnCooldownChanged += NoteCooldownMoved;
        }

        public override void OnNetworkDespawn()
        {
            if (IsServer)
            {
                TeamEventBus.OnAllyKilledEnemy -= HandleKill;
                _abilities.Cooldowns.OnCooldownChanged -= NoteCooldownMoved;
            }
            _spirits.Clear();
            _pendingKills.Clear();
        }

        private void NoteCooldownMoved(AbilitySlot slot, float remaining, float duration) => _cooldownMoved = true;

        private void HandleKill(GameObject killer, BaseEnemy enemy)
        {
            if (killer != gameObject || enemy == null) return;

            int segments = 0;
            if (enemy.TryGetComponent<StatusEffectController>(out var status))
            {
                var mark = status.GetActiveEffectOfType<StackingMarkStatus>();
                if (mark != null && mark.IsFrom(gameObject)) segments = mark.Stacks;
            }
            _pendingKills.Enqueue((enemy.transform.position, segments, enemy));
        }

        private void Update()
        {
            if (!IsServer) return;

            bool recharged = false;
            while (_pendingKills.Count > 0)
            {
                var (pos, segments, enemy) = _pendingKills.Dequeue();
                _burstIds.Add(enemy != null ? enemy.NetworkObjectId : 0);
                _burstPoints.Add(pos);
                if (explosionAbility != null) explosionAbility.ExecuteDelivery(_abilities, pos);
                _cooldownMoved = false;
                _abilities.Cooldowns.ReduceActive(AbilitySlot.Skill1, cooldownReduction);
                _abilities.Cooldowns.ReduceActive(AbilitySlot.Skill2, cooldownReduction);
                recharged |= _cooldownMoved;

                // Spirits riding the dead enemy get a fresh lifetime and jump now.
                foreach (Spirit s in _spirits)
                {
                    if (s.Host != enemy) continue;
                    s.ExpireTime = Time.time + spiritLifetime;
                    s.NextJumpTime = Time.time;
                    s.State.Renewals++;
                    _spiritsChanged = true;
                }

                for (int i = 0; i < segments && _spirits.Count < maxSpirits; i++)
                {
                    _spirits.Add(new Spirit
                    {
                        Host = enemy, Position = pos,
                        ExpireTime = Time.time + spiritLifetime, NextJumpTime = Time.time,
                        State = new SpiritState { Id = _nextSpiritId++, From = pos, To = pos },
                    });
                    _spiritsChanged = true;
                }
            }
            if (_burstIds.Count > 0)
            {
                MalfunctionClientRpc(_burstIds.ToArray(), _burstPoints.ToArray(), recharged);
                _burstIds.Clear();
                _burstPoints.Clear();
            }

            TickSpirits();
            if (_spiritsChanged) SyncSpirits();
        }

        [ClientRpc]
        private void MalfunctionClientRpc(ulong[] enemyIds, Vector3[] at, bool recharged)
        {
            OnMalfunction?.Invoke(enemyIds, at);
            if (IsOwner) OnPassiveProc?.Invoke();
            if (recharged) OnRecharged?.Invoke();
        }

        /// <summary>Copies the spirits to the replicated list, touching only entries that changed.</summary>
        private void SyncSpirits()
        {
            _spiritsChanged = false;
            for (int i = _spiritStates.Count - 1; i >= 0; i--)
            {
                ushort id = _spiritStates[i].Id;
                if (!_spirits.Exists(s => s.State.Id == id)) _spiritStates.RemoveAt(i);
            }
            foreach (Spirit s in _spirits)
            {
                int at = -1;
                for (int i = 0; i < _spiritStates.Count; i++) if (_spiritStates[i].Id == s.State.Id) at = i;
                if (at < 0) _spiritStates.Add(s.State);
                else if (!_spiritStates[at].Equals(s.State)) _spiritStates[at] = s.State;
            }
        }

        private void TickSpirits()
        {
            if (_spirits.Count == 0) return;

            if (_spirits.RemoveAll(s => Time.time >= s.ExpireTime) > 0) _spiritsChanged = true;

            BaseEnemy[] enemies = null; // fetched lazily: jumps are rare (every 3 s per spirit)
            foreach (Spirit s in _spirits)
            {
                if (s.Host != null && s.Host.IsAlive) s.Position = s.Host.transform.position;
                if (Time.time < s.NextJumpTime) continue;

                enemies ??= FindObjectsByType<BaseEnemy>();
                BaseEnemy target = FindJumpTarget(s, enemies);
                s.NextJumpTime = Time.time + spiritInterval;
                if (target == null) continue; // nothing in range: stay put, retry next interval

                s.Host = target;
                s.State.HostId = target.NetworkObjectId;
                s.State.From = s.Position;
                s.Position = target.transform.position;
                s.State.To = s.Position;
                s.State.Jumps++;
                _spiritsChanged = true;
                if (spiritAbility != null)
                    AbilityTargeting.ApplyEffects(spiritAbility, target.gameObject, gameObject, s.Position, s.Position);
            }
        }

        /// <summary>Nearest living enemy in range other than the current host; prefers one no other spirit rides.</summary>
        private BaseEnemy FindJumpTarget(Spirit spirit, BaseEnemy[] enemies)
        {
            BaseEnemy best = null, bestFree = null;
            float bestSqr = spiritRange * spiritRange, bestFreeSqr = bestSqr;

            foreach (BaseEnemy e in enemies)
            {
                if (e == null || !e.IsAlive || e.IsSpawning || e == spirit.Host) continue;
                float sqr = (e.transform.position - spirit.Position).sqrMagnitude;
                if (sqr > bestSqr && sqr > bestFreeSqr) continue;

                if (sqr <= bestSqr) { best = e; bestSqr = sqr; }
                if (sqr <= bestFreeSqr && !_spirits.Exists(o => o != spirit && o.Host == e)) { bestFree = e; bestFreeSqr = sqr; }
            }
            return bestFree != null ? bestFree : best;
        }
    }
}
