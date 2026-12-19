using System;
using System.Collections.Generic;
using CBuilding.Abilities.Delivery;
using CBuilding.Core;
using CBuilding.Enemies;
using CBuilding.StatusEffects;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.Heroes.Bahadir
{
    /// <summary>
    /// Network Sync passive — Ping and Packet Drop (GDD).
    ///
    /// PING: while he has 5+ Packet Stacks (or a Ping session is running) his Primary Attack is
    /// Ping. Each click spends 1 stack and marks the enemy nearest the cursor inside a small circle;
    /// holding repeats it every <see cref="pingInterval"/>. No enemy there → a normal Pierce Bolt
    /// (no stack spent) — except during the Rootkit hack, where the Primary Attack is locked and only
    /// Ping works. The first Ping starts the session; it lasts until his stacks reach 0 and he gains
    /// no stacks meanwhile. Walking, Rolling and skills don't interrupt it.
    ///
    /// PACKET DROP: at 0 stacks, after <see cref="dropStartDelay"/>, one Drop per Ping falls in
    /// click order, <see cref="dropInterval"/> apart. Each locks onto its target's position as it
    /// starts falling and lands <see cref="dropFallTime"/> later: small area damage, enemies only
    /// (through their damage pipeline, so Spyware applies; never Bodyguards or allies). Not a
    /// projectile: nothing intercepts it.
    ///
    /// REFUNDS: a Pinged enemy that dies or despawns before the Drops launch gives its stacks back;
    /// once the countdown started, its Drop lands at its last position. A floor transition clears
    /// every pending Ping, refunds it and ends the session.
    ///
    /// Owner handles the input (IPrimaryAttackOverride + hold repeat); the server decides
    /// everything. <see cref="Marks"/> replicates the per-enemy counter for the ring above it.
    /// </summary>
    [RequireComponent(typeof(BahadirPacketStacks))]
    public class BahadirPing : NetworkBehaviour, IPrimaryAttackOverride
    {
        public struct PingMark : INetworkSerializable, IEquatable<PingMark>
        {
            public ulong EnemyId; // NetworkObjectId
            public byte Count;

            public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
            {
                serializer.SerializeValue(ref EnemyId);
                serializer.SerializeValue(ref Count);
            }

            public bool Equals(PingMark other) => EnemyId == other.EnemyId && Count == other.Count;
        }

        /// <summary>Server: (Bahadır, enemy, its Ping count now) a Ping landed. VFX hook (N-04/N-06).</summary>
        public static event Action<GameObject, BaseEnemy, int> OnPinged;
        /// <summary>Server: (Bahadır, where, fall seconds, radius) a Drop started falling. VFX hook (N-08/N-09).</summary>
        public static event Action<GameObject, Vector3, float, float> OnDropStarted;
        /// <summary>Server: (Bahadır, where, radius) a Drop landed. VFX hook (N-10/N-11).</summary>
        public static event Action<GameObject, Vector3, float> OnDropLanded;
        /// <summary>Server: (Bahadır, stacks) Ping stacks came back (early death / floor change). VFX hook.</summary>
        public static event Action<GameObject, int> OnRefunded;
        /// <summary>Server: (Bahadır, from) one Ping stack came back from a dead/despawned target at that spot. VFX hook.</summary>
        public static event Action<GameObject, Vector3> OnStackReturned;

        [Header("Ping (TBD values)")]
        [Tooltip("Stacks needed to start a Ping session.")]
        [Min(1)] [SerializeField] private int sessionThreshold = 5;
        [Tooltip("Invisible circle around the cursor (ground plane): the nearest enemy inside it is Pinged.")]
        [Min(0.1f)] [SerializeField] private float cursorRadius = 1.5f;
        [Tooltip("Holding the Primary Attack repeats Ping this often.")]
        [Min(0.05f)] [SerializeField] private float pingInterval = 0.2f;

        [Header("Packet Drop (TBD values)")]
        [Min(0f)] [SerializeField] private float dropStartDelay = 0.5f;
        [Min(0f)] [SerializeField] private float dropInterval = 0.12f;
        [Min(0f)] [SerializeField] private float dropFallTime = 0.4f;
        [Min(0.1f)] [SerializeField] private float dropRadius = 1.5f;
        [Tooltip("Flat damage per Drop (Stage Bosses take the same).")]
        [Min(0f)] [SerializeField] private float dropDamage = 20f;

        private class Click
        {
            public BaseEnemy Enemy;
            public Vector3 LastPosition;
        }

        private struct Falling
        {
            public Vector3 Position;
            public float LandTime;
        }

        private NetworkList<PingMark> _marks;
        private BahadirPacketStacks _stacks;
        private HeroController _hero;
        private StatusEffectController _status;

        // Server
        private readonly List<Click> _pending = new();   // this session's Pings, click order
        private readonly List<Click> _launching = new(); // the Drops counting down / about to fall
        private readonly List<Falling> _falling = new();
        private float _launchTime;
        private float _serverNextPing;

        // Owner
        private float _ownerNextPing;
        private bool _ownerPingHeld; // this press started as a Ping (a held normal attack never turns into Pings)

        /// <summary>All peers: per-enemy Ping counts not dropped yet (the counter ring above each).</summary>
        public NetworkList<PingMark> Marks => _marks;

        /// <summary>All peers: his Primary Attack is Ping right now.</summary>
        /// <summary>The circle round the cursor a Ping looks for an enemy in (the cursor VFX shows it).</summary>
        public float CursorRadius => cursorRadius;

        public bool PingMode => _stacks != null && (_stacks.InSession || _stacks.Stacks >= sessionThreshold);

        private void Awake()
        {
            _marks = new NetworkList<PingMark>();
            _stacks = GetComponent<BahadirPacketStacks>();
            _hero = GetComponent<HeroController>();
            _status = GetComponent<StatusEffectController>();
        }

        public override void OnNetworkSpawn()
        {
            if (IsServer) FloorTransitionZone.OnServerFloorTransition += HandleFloorTransition;
        }

        public override void OnNetworkDespawn()
        {
            if (IsServer) FloorTransitionZone.OnServerFloorTransition -= HandleFloorTransition;
        }

        // ---------------------------------------------------------------- Owner input

        public bool OwnerTryHandlePress(HeroController hero)
        {
            if (!IsOwner || hero == null || !hero.IsAlive || !PingMode) return false;
            _ownerPingHeld = true;
            OwnerPing(hero);
            return true;
        }

        private void OwnerPing(HeroController hero)
        {
            _ownerNextPing = Time.time + pingInterval;
            PingRpc(hero.AimPoint);
        }

        private void Update()
        {
            if (IsOwner && _hero != null)
            {
                if (!_hero.IsAttackHeld || !_hero.IsAlive || !PingMode) _ownerPingHeld = false;
                else if (_ownerPingHeld && Time.time >= _ownerNextPing) OwnerPing(_hero);
            }

            if (IsServer) ServerTick();
        }

        // ---------------------------------------------------------------- Server: Ping

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void PingRpc(Vector3 cursor)
        {
            if (_hero == null || !_hero.IsAlive) return;

            // The owner's view of the stacks can lag a frame: the server decides the mode.
            if (!PingMode)
            {
                _hero.ServerTryBasicAttack(cursor);
                return;
            }

            if (Time.time < _serverNextPing) return; // 10% tolerance for clock jitter below
            BaseEnemy target = FindEnemyUnderCursor(cursor);
            if (target == null)
            {
                _hero.ServerTryBasicAttack(cursor); // locked during the Rootkit hack → nothing
                return;
            }

            if (!_stacks.ServerSpend(1)) return;
            _serverNextPing = Time.time + pingInterval * 0.9f;
            _stacks.ServerSetSession(true);
            if (_status != null) _status.ServerBreakStealth(); // a Primary Attack reveals him

            _pending.Add(new Click { Enemy = target, LastPosition = target.transform.position });
            int count = ChangeMark(target.NetworkObjectId, +1);
            OnPinged?.Invoke(gameObject, target, count);

            if (_stacks.Stacks == 0) BeginLaunch();
        }

        private BaseEnemy FindEnemyUnderCursor(Vector3 cursor)
        {
            BaseEnemy best = null;
            float bestSq = cursorRadius * cursorRadius;
            foreach (BaseEnemy enemy in EnemyRegistry.GetAllAlive())
            {
                if (enemy.IsHeroAlly || enemy.IsSpawning) continue; // Bodyguards can't be Pinged
                Vector3 d = enemy.transform.position - cursor;
                d.y = 0f;
                if (d.sqrMagnitude <= bestSq) { bestSq = d.sqrMagnitude; best = enemy; }
            }
            return best;
        }

        private void BeginLaunch()
        {
            _stacks.ServerSetSession(false); // stacks hit 0: the session is over, the Drops take it from here
            _launching.AddRange(_pending);
            _pending.Clear();
            _launchTime = Time.time + dropStartDelay;
        }

        // ---------------------------------------------------------------- Server: tick

        private void ServerTick()
        {
            RefundDeadPending();

            // Drops waiting to fall: keep following their target, then lock and fall in click order.
            for (int i = 0; i < _launching.Count; i++)
                if (IsAlive(_launching[i].Enemy)) _launching[i].LastPosition = _launching[i].Enemy.transform.position;

            while (_launching.Count > 0 && Time.time >= _launchTime)
            {
                Click click = _launching[0];
                _launching.RemoveAt(0);
                _launchTime += dropInterval;

                Vector3 at = IsAlive(click.Enemy) ? click.Enemy.transform.position : click.LastPosition;
                if (click.Enemy != null) ChangeMark(click.Enemy.NetworkObjectId, -1);
                _falling.Add(new Falling { Position = at, LandTime = Time.time + dropFallTime });
                OnDropStarted?.Invoke(gameObject, at, dropFallTime, dropRadius);
            }

            for (int i = _falling.Count - 1; i >= 0; i--)
            {
                if (Time.time < _falling[i].LandTime) continue;
                Land(_falling[i].Position);
                _falling.RemoveAt(i);
            }
        }

        /// <summary>Before the Drops launch, a dead/despawned target gives its stacks back.</summary>
        private void RefundDeadPending()
        {
            int refund = 0;
            for (int i = _pending.Count - 1; i >= 0; i--)
            {
                Click click = _pending[i];
                if (IsAlive(click.Enemy)) { click.LastPosition = click.Enemy.transform.position; continue; }
                _pending.RemoveAt(i);
                if (click.Enemy != null) ChangeMark(click.Enemy.NetworkObjectId, -1);
                OnStackReturned?.Invoke(gameObject, click.LastPosition);
                refund++;
            }
            if (refund == 0) return;
            _stacks.ServerRefund(refund);
            OnRefunded?.Invoke(gameObject, refund);
        }

        private void Land(Vector3 at)
        {
            float radiusSq = dropRadius * dropRadius;
            foreach (BaseEnemy enemy in EnemyRegistry.GetAllAlive())
            {
                // Enemies only: no Bodyguards, no heroes (no friendly fire).
                if (!AbilityTargeting.PassesFilter(enemy.gameObject, gameObject, TeamFilter.Enemies)) continue;
                Vector3 d = enemy.transform.position - at;
                d.y = 0f;
                if (d.sqrMagnitude > radiusSq) continue;
                enemy.TakeDamage(new DamageInfo(dropDamage, enemy.transform.position,
                    d.sqrMagnitude > 0.0001f ? d.normalized : Vector3.zero, 0f, gameObject));
            }
            OnDropLanded?.Invoke(gameObject, at, dropRadius);
        }

        private void HandleFloorTransition()
        {
            int refund = _pending.Count + _launching.Count;
            _pending.Clear();
            _launching.Clear();
            _marks.Clear();
            _stacks.ServerSetSession(false); // nothing pending: he starts the new floor out of Ping mode
            if (refund == 0) return;
            _stacks.ServerRefund(refund);
            OnRefunded?.Invoke(gameObject, refund);
        }

        // ---------------------------------------------------------------- Marks

        /// <summary>Server: adds <paramref name="delta"/> to an enemy's counter; returns the new count.</summary>
        private int ChangeMark(ulong enemyId, int delta)
        {
            for (int i = 0; i < _marks.Count; i++)
            {
                if (_marks[i].EnemyId != enemyId) continue;
                int count = _marks[i].Count + delta;
                if (count <= 0) _marks.RemoveAt(i);
                else _marks[i] = new PingMark { EnemyId = enemyId, Count = (byte)Mathf.Min(count, 255) };
                return Mathf.Max(0, count);
            }
            if (delta <= 0) return 0;
            _marks.Add(new PingMark { EnemyId = enemyId, Count = (byte)delta });
            return delta;
        }

        private static bool IsAlive(BaseEnemy enemy) => enemy != null && enemy.IsSpawned && enemy.IsAlive;
    }
}
