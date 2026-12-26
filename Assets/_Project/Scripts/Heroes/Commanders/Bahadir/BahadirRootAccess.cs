using System;
using System.Collections.Generic;
using CBuilding.Abilities.Delivery;
using CBuilding.Core;
using CBuilding.Enemies;
using CBuilding.StatusEffects;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

namespace CBuilding.Heroes.Bahadir
{
    /// <summary>
    /// Rootkit → Root Access (GDD): once the hack completes, for a while:
    ///   - two Firewalls orbit Bahadır; an enemy projectile that touches one is Blocked;
    ///   - he and nearby allies gain movement speed; only his Roll cooldown is reduced;
    ///   - his Roll becomes a teleport of the same range that goes through walls (lands on the
    ///     nearest valid spot); Infiltration still applies, and every enemy on the straight line
    ///     between start and end is Stunned (not Stage Bosses).
    ///
    /// Server runs the timer, the Firewalls and the speed pulses; the owner runs the teleport
    /// (movement is owner-authoritative) and reports it so the server stuns the line.
    /// Sits on the Bahadır hero prefab.
    /// </summary>
    public class BahadirRootAccess : NetworkBehaviour
    {
        /// <summary>Server: (Bahadır, seconds) Root Access began. VFX hook (R-10/R-11).</summary>
        public static event Action<GameObject, float> OnStarted;
        /// <summary>Server: (Bahadır) Root Access ended.</summary>
        public static event Action<GameObject> OnEnded;
        /// <summary>Server: (Bahadır, from, to) a Root Access Roll teleported him. VFX hook (F-06..F-08).</summary>
        public static event Action<GameObject, Vector3, Vector3> OnTeleported;
        /// <summary>Server: (Bahadır, where) a Firewall Blocked an enemy projectile. VFX hook (R-13).</summary>
        public static event Action<GameObject, Vector3> OnFirewallBlocked;

        [Header("Status")]
        [Tooltip("Fx_RootAccess — shows Root Access on every peer (icon). Removed when it ends.")]
        [SerializeField] private EffectDataSO rootAccessStatus;

        [Header("Speed (him + nearby allies)")]
        [Tooltip("Fx_SpeedBuff_RootAccess — short; re-applied every pulse while in range.")]
        [SerializeField] private EffectDataSO speedBuff;
        [Min(0f)] [SerializeField] private float speedRadius = 6f;
        [Min(0.05f)] [SerializeField] private float speedPulseInterval = 0.5f;

        [Header("Roll")]
        [Tooltip("His Roll cooldown is multiplied by this during Root Access (TBD).")]
        [Range(0.05f, 1f)] [SerializeField] private float rollCooldownMultiplier = 0.5f;
        [Tooltip("Fx_ApplyStun_Enemies_NoBoss — what the enemies on the teleport line get.")]
        [SerializeField] private ApplyStatusEffectSO teleportLineStun;
        [Tooltip("Half-width of the teleport line that stuns.")]
        [Min(0.1f)] [SerializeField] private float lineHalfWidth = 0.8f;
        [Tooltip("How far from the aimed spot a valid standing position may be searched for.")]
        [Min(0.5f)] [SerializeField] private float landingSearchRadius = 4f;

        [Header("Firewalls")]
        [Min(1)] [SerializeField] private int firewallCount = 2;
        [Min(0.3f)] [SerializeField] private float firewallOrbitRadius = 1.4f;
        [SerializeField] private float firewallDegreesPerSecond = 180f;
        [Tooltip("An enemy projectile this close to a Firewall is Blocked.")]
        [Min(0.1f)] [SerializeField] private float firewallBlockRadius = 0.7f;

        private readonly NetworkVariable<bool> _active = new(false);
        private readonly NetworkVariable<double> _startServerTime = new(0d);
        private readonly List<EnemyProjectile> _projectileBuffer = new();

        private float _endTime;
        private float _pulseTimer;
        private StatusEffectController _status;
        private HeroController _hero;

        /// <summary>All peers: Root Access is on.</summary>
        public bool IsActive => _active.Value;
        public int FirewallCount => firewallCount;

        private void Awake()
        {
            _status = GetComponent<StatusEffectController>();
            _hero = GetComponent<HeroController>();
        }

        public override void OnNetworkSpawn()
        {
            _active.OnValueChanged += HandleActiveChanged;
            HandleActiveChanged(false, _active.Value);
        }

        public override void OnNetworkDespawn()
        {
            _active.OnValueChanged -= HandleActiveChanged;
            if (IsServer && _active.Value) ServerEnd();
        }

        private void HandleActiveChanged(bool previous, bool current)
        {
            if (IsOwner && _hero != null) _hero.RollCooldownMultiplier = current ? rollCooldownMultiplier : 1f;
        }

        /// <summary>All peers: where Firewall <paramref name="index"/> is now (VFX can draw it from this).</summary>
        public Vector3 FirewallPosition(int index)
        {
            double elapsed = NetworkManager != null ? NetworkManager.ServerTime.Time - _startServerTime.Value : 0d;
            float angle = (float)(elapsed * firewallDegreesPerSecond) + index * 360f / Mathf.Max(1, firewallCount);
            return transform.position + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * firewallOrbitRadius;
        }

        // ---------------------------------------------------------------- Server

        public void ServerBegin(float seconds)
        {
            if (!IsServer || seconds <= 0f) return;
            _endTime = Time.time + seconds;
            _pulseTimer = 0f;
            _startServerTime.Value = NetworkManager.ServerTime.Time;
            _active.Value = true;
            if (rootAccessStatus != null && _status != null) _status.ApplyEffect(rootAccessStatus, gameObject);
            OnStarted?.Invoke(gameObject, seconds);
        }

        private void ServerEnd()
        {
            _active.Value = false;
            if (rootAccessStatus != null && _status != null) _status.RemoveEffect(rootAccessStatus);
            OnEnded?.Invoke(gameObject);
        }

        private void Update()
        {
            if (!IsServer || !_active.Value) return;
            if (Time.time >= _endTime) { ServerEnd(); return; }

            _pulseTimer -= Time.deltaTime;
            if (_pulseTimer <= 0f)
            {
                _pulseTimer = speedPulseInterval;
                PulseSpeed();
            }

            BlockProjectiles();
        }

        private void PulseSpeed()
        {
            if (speedBuff == null) return;
            float rangeSq = speedRadius * speedRadius;
            foreach (BaseHero hero in TeamRoster.GetAllHeroes())
            {
                if ((hero.transform.position - transform.position).sqrMagnitude > rangeSq) continue;
                if (hero.TryGetComponent(out StatusEffectController status)) status.ApplyEffect(speedBuff, gameObject);
            }
        }

        private void BlockProjectiles()
        {
            if (EnemyProjectile.Active.Count == 0) return;
            _projectileBuffer.Clear();
            _projectileBuffer.AddRange(EnemyProjectile.Active); // blocking edits the live list

            float blockSq = firewallBlockRadius * firewallBlockRadius;
            for (int i = 0; i < firewallCount; i++)
            {
                Vector3 wall = FirewallPosition(i);
                foreach (EnemyProjectile shot in _projectileBuffer)
                {
                    if (shot == null || !shot.IsSpawned) continue;
                    Vector3 d = shot.transform.position - wall;
                    d.y = 0f;
                    if (d.sqrMagnitude > blockSq) continue;
                    OnFirewallBlocked?.Invoke(gameObject, shot.transform.position);
                    shot.ServerBlock();
                }
            }
        }

        // ---------------------------------------------------------------- Teleport Roll (owner)

        /// <summary>
        /// OWNER, from BahadirRollController: during Root Access the Roll is a teleport. True =
        /// he teleported (the roll's dash is cancelled); false = roll normally.
        /// </summary>
        public bool OwnerTryTeleport(HeroController hero, Vector3 direction)
        {
            if (!IsOwner || !_active.Value || hero == null) return false;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) return false;
            direction.Normalize();

            Vector3 from = transform.position;
            Vector3 aimed = from + direction * hero.RollDistance;
            if (!TryFindLanding(from, aimed, out Vector3 landing)) return false;

            hero.OwnerCancelRollDash();
            hero.OwnerTeleport(landing);
            ReportTeleportRpc(from, landing);
            return true;
        }

        /// <summary>Nearest valid standing spot to <paramref name="aimed"/> (walls don't matter: it's a teleport).</summary>
        private bool TryFindLanding(Vector3 from, Vector3 aimed, out Vector3 landing)
        {
            landing = from;
            // Keep his height above the floor the same as now (the transform may not sit on the NavMesh).
            float heightOffset = NavMesh.SamplePosition(from, out NavMeshHit here, 2f, NavMesh.AllAreas) ? from.y - here.position.y : 0f;

            // Search outward from the aimed spot, then step back toward him if nothing is near it.
            for (int step = 0; step <= 4; step++)
            {
                Vector3 probe = Vector3.Lerp(aimed, from, step / 4f);
                if (!NavMesh.SamplePosition(probe, out NavMeshHit hit, landingSearchRadius, NavMesh.AllAreas)) continue;
                landing = hit.position + Vector3.up * heightOffset;
                return true;
            }
            return false;
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void ReportTeleportRpc(Vector3 from, Vector3 to)
        {
            if (!_active.Value) return;
            OnTeleported?.Invoke(gameObject, from, to);
            if (teleportLineStun == null) return;

            float widthSq = lineHalfWidth * lineHalfWidth;
            foreach (BaseEnemy enemy in EnemyRegistry.GetAllAlive())
            {
                if (DistanceSqToSegmentXZ(enemy.transform.position, from, to) > widthSq) continue;
                var ctx = new EffectContext(enemy.gameObject, gameObject, enemy.transform.position, from);
                teleportLineStun.Apply(in ctx); // skips Stage Bosses and Bodyguards
            }
        }

        private static float DistanceSqToSegmentXZ(Vector3 p, Vector3 a, Vector3 b)
        {
            Vector2 p2 = new(p.x, p.z), a2 = new(a.x, a.z), b2 = new(b.x, b.z);
            Vector2 ab = b2 - a2;
            float t = ab.sqrMagnitude > 0.0001f ? Mathf.Clamp01(Vector2.Dot(p2 - a2, ab) / ab.sqrMagnitude) : 0f;
            return (a2 + ab * t - p2).sqrMagnitude;
        }
    }
}
