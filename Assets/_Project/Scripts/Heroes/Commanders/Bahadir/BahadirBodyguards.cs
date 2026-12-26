using System;
using System.Collections.Generic;
using CBuilding.Abilities.Delivery;
using CBuilding.Core;
using CBuilding.Data;
using CBuilding.Enemies;
using CBuilding.StatusEffects;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.Heroes.Bahadir
{
    /// <summary>
    /// Skill 1 Form 0 → Bodyguard (GDD): a Bugged enemy that later receives Bahadır's Spyware
    /// becomes his Bodyguard, taking slow damage over time until it dies. Elites and Stage
    /// Bosses cannot become Bodyguards.
    ///
    /// A Bodyguard stands by Bahadır and moves with him: the first one in front of him (toward
    /// the nearest threat, or the way he is walking), the next ones spread around him. Hostile
    /// damage coming at Bahadır from a side a Bodyguard covers is Blocked (it never lands).
    /// It no longer attacks or chases anyone; heroes' hits and abilities skip it.
    ///
    /// SERVER-ONLY logic. Sits on the Bahadır hero prefab next to DamageModifierPipeline.
    /// Clients see a Bodyguard through <see cref="bodyguardEffect"/> in its replicated status list.
    /// </summary>
    public class BahadirBodyguards : NetworkBehaviour, IDamageModifier
    {
        /// <summary>Server: (Bahadır, enemy) an enemy became his Bodyguard. VFX hook (B-06).</summary>
        public static event Action<GameObject, BaseEnemy> OnBodyguardConverted;
        /// <summary>Server: (Bahadır, enemy) a Bodyguard died. VFX hook (B-08).</summary>
        public static event Action<GameObject, BaseEnemy> OnBodyguardDied;
        /// <summary>Server: (Bahadır, Bodyguard, where) a Bodyguard blocked a hit aimed at him.</summary>
        public static event Action<GameObject, BaseEnemy, Vector3> OnHitBlocked;

        [Header("Statuses")]
        [Tooltip("Fx_Bugged — what Form 0 leaves on the enemies it passes through.")]
        [SerializeField] private EffectDataSO buggedEffect;
        [Tooltip("Fx_Bodyguard — marks a Bodyguard on every client (overlay/icon). Long duration; the decay kills it first.")]
        [SerializeField] private EffectDataSO bodyguardEffect;

        [Header("Lifetime (slow damage over time)")]
        [Tooltip("A Bodyguard loses its max HP over this many seconds (TBD).")]
        [Min(0.5f)] [SerializeField] private float lifetimeSeconds = 8f;
        [Min(0.05f)] [SerializeField] private float decayTickInterval = 0.5f;

        [Header("Guarding")]
        [Tooltip("How far from Bahadır a Bodyguard stands.")]
        [Min(0.5f)] [SerializeField] private float guardDistance = 1.6f;
        [Tooltip("Spots around Bahadır, in degrees from 'front'. The first Bodyguard takes the first one.")]
        [SerializeField] private float[] guardAngles = { 0f, 60f, -60f, 180f, 120f, -120f };
        [Tooltip("Nearest hostile enemy within this range defines 'front'.")]
        [Min(1f)] [SerializeField] private float threatRange = 12f;
        [Tooltip("A Bodyguard blocks hits whose attacker is within this angle of it, seen from Bahadır.")]
        [Range(5f, 180f)] [SerializeField] private float coverHalfAngle = 45f;
        [Tooltip("A Bodyguard further than this from Bahadır (still catching up) blocks nothing.")]
        [Min(0.5f)] [SerializeField] private float maxCoverDistance = 3f;

        public int Priority => 0; // a blocked hit is gone before any other modifier looks at it

        private class Guard : IEnemyBrainOverride
        {
            public BahadirBodyguards Owner;
            public BaseEnemy Enemy;
            public float DecayTimer;
            public readonly List<Behaviour> DisabledModules = new();

            public void ServerTick(BaseEnemy enemy) => Owner.TickGuard(this);
        }

        private readonly List<Guard> _guards = new();
        private DamageModifierPipeline _pipeline;
        private Vector3 _lastPosition;
        private Vector3 _walkDirection = Vector3.forward;
        private Vector3 _front = Vector3.forward;
        private float _frontRefreshTimer;

        public int Count => _guards.Count;

        private void Awake() => _pipeline = GetComponent<DamageModifierPipeline>();

        public override void OnNetworkSpawn()
        {
            if (!IsServer) { enabled = false; return; }
            ApplyStatusEffectSO.OnAnyStatusApplied += HandleStatusApplied;
            _pipeline?.Register(this);
            _lastPosition = transform.position;
        }

        public override void OnNetworkDespawn()
        {
            if (!IsServer) return;
            ApplyStatusEffectSO.OnAnyStatusApplied -= HandleStatusApplied;
            _pipeline?.Unregister(this);
            for (int i = _guards.Count - 1; i >= 0; i--) Release(_guards[i]);
        }

        // ---------------------------------------------------------------- Conversion

        private void HandleStatusApplied(EffectDataSO effect, GameObject caster, GameObject target)
        {
            if (caster != gameObject || effect is not SpywareMarkEffectSO || target == null) return;
            if (!target.TryGetComponent(out BaseEnemy enemy) || !enemy.IsAlive || enemy.IsHeroAlly) return;
            if (enemy.Tier != EnemyTier.Normal) return; // Elites and Stage Bosses can't be Bodyguards
            if (!target.TryGetComponent(out StatusEffectController status) || buggedEffect == null
                || !status.HasEffect(buggedEffect)) return;

            Convert(enemy, status, effect);
        }

        private void Convert(BaseEnemy enemy, StatusEffectController status, EffectDataSO spyware)
        {
            // The Spyware is spent on the conversion: a Bodyguard decays to death on its own, and
            // that death must not return a Spyware (free cooldown cut).
            status.RemoveEffect(buggedEffect);
            status.RemoveEffect(spyware);
            if (bodyguardEffect != null) status.ApplyEffect(bodyguardEffect, gameObject);

            var guard = new Guard { Owner = this, Enemy = enemy, DecayTimer = decayTickInterval };

            // Roster modules (auras, slams, kiting...) run on their own Update: switch them off
            // so a Bodyguard can't hurt heroes. Restored when it's released.
            foreach (var module in enemy.GetComponents<Behaviour>())
            {
                if (module == null || !module.enabled || module.GetType().Namespace != "CBuilding.Enemies.Roster") continue;
                module.enabled = false;
                guard.DisabledModules.Add(module);
            }

            enemy.ServerSetBrainOverride(guard);
            enemy.OnDied += HandleGuardDied;
            _guards.Add(guard);
            OnBodyguardConverted?.Invoke(gameObject, enemy);
        }

        private void HandleGuardDied(BaseEnemy enemy)
        {
            int i = _guards.FindIndex(g => g.Enemy == enemy);
            if (i < 0) return;
            Release(_guards[i]);
            OnBodyguardDied?.Invoke(gameObject, enemy);
        }

        private void Release(Guard guard)
        {
            _guards.Remove(guard);
            if (guard.Enemy == null) return;
            guard.Enemy.OnDied -= HandleGuardDied;
            if (guard.Enemy.BrainOverride == guard) guard.Enemy.ServerSetBrainOverride(null);
            foreach (var module in guard.DisabledModules)
                if (module != null) module.enabled = true;
        }

        // ---------------------------------------------------------------- Guarding

        private void Update()
        {
            // (Server only: disabled elsewhere.)
            Vector3 moved = transform.position - _lastPosition;
            moved.y = 0f;
            if (moved.sqrMagnitude > 0.0004f) _walkDirection = moved.normalized;
            _lastPosition = transform.position;

            if (_guards.Count == 0) return;

            _frontRefreshTimer -= Time.deltaTime;
            if (_frontRefreshTimer <= 0f)
            {
                _frontRefreshTimer = 0.2f;
                _front = NearestThreatDirection() ?? _walkDirection;
            }
        }

        private Vector3? NearestThreatDirection()
        {
            BaseEnemy best = null;
            float bestSq = threatRange * threatRange;
            foreach (BaseEnemy enemy in EnemyRegistry.GetAllAlive())
            {
                if (enemy.IsHeroAlly) continue;
                float sq = (enemy.transform.position - transform.position).sqrMagnitude;
                if (sq < bestSq) { bestSq = sq; best = enemy; }
            }
            if (best == null) return null;
            Vector3 d = best.transform.position - transform.position;
            d.y = 0f;
            return d.sqrMagnitude > 0.0001f ? d.normalized : (Vector3?)null;
        }

        private void TickGuard(Guard guard)
        {
            BaseEnemy enemy = guard.Enemy;

            int slot = _guards.IndexOf(guard);
            float angle = guardAngles.Length > 0 ? guardAngles[slot % guardAngles.Length] : 0f;
            Vector3 spot = transform.position + Quaternion.Euler(0f, angle, 0f) * _front * guardDistance;
            enemy.ServerMoveTo(spot);
            enemy.ServerFace(_front);

            guard.DecayTimer -= Time.deltaTime;
            if (guard.DecayTimer > 0f) return;
            guard.DecayTimer += decayTickInterval;
            float amount = enemy.MaxHealth * decayTickInterval / lifetimeSeconds;
            // No instigator: friendly-fire rules would drop a hero-sourced hit on a Bodyguard.
            enemy.TakeDamage(new DamageInfo(amount, enemy.transform.position, Vector3.zero, 0f, null, DamageFlags.DoT));
        }

        // ---------------------------------------------------------------- Blocking (IDamageModifier)

        public float Modify(in DamageInfo info, float currentAmount)
        {
            if (_guards.Count == 0 || currentAmount <= 0f || info.IsHealing || info.Instigator == null) return currentAmount;
            if (info.Instigator.GetComponentInParent<BaseHero>() != null) return currentAmount;

            Vector3 toAttacker = info.Instigator.transform.position - transform.position;
            toAttacker.y = 0f;
            if (toAttacker.sqrMagnitude < 0.0001f) return currentAmount;

            foreach (Guard guard in _guards)
            {
                if (guard.Enemy == null || !guard.Enemy.IsAlive) continue;
                Vector3 toGuard = guard.Enemy.transform.position - transform.position;
                toGuard.y = 0f;
                if (toGuard.sqrMagnitude > maxCoverDistance * maxCoverDistance) continue;
                if (Vector3.Angle(toAttacker, toGuard) > coverHalfAngle) continue;

                OnHitBlocked?.Invoke(gameObject, guard.Enemy, guard.Enemy.transform.position);
                return 0f;
            }
            return currentAmount;
        }
    }
}
