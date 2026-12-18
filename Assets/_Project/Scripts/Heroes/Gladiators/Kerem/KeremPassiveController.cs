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
    ///   2. every running cooldown / charge clock is reduced by cooldownReduction,
    ///   3. one spirit is released per filled mark segment on the corpse. A spirit jumps
    ///      to the nearest different enemy, deals Damage + Slow (spiritAbility's effects),
    ///      and jumps again every spiritInterval for spiritLifetime. If its host dies, its
    ///      lifetime is renewed. Max maxSpirits alive.
    /// Kills are queued and resolved in Update: an explosion can kill again, and resolving
    /// it inside the kill event would re-enter the shared delivery overlap buffer.
    /// </summary>
    [RequireComponent(typeof(AbilityController))]
    public class KeremPassiveController : NetworkBehaviour
    {
        [Header("Explosion")]
        [Tooltip("CA_Kerem_Passive_Explosion — Point Area (castRange large, so it centers on the corpse) + Damage.")]
        [SerializeField] private ComposedAbilitySO explosionAbility;
        [Tooltip("GDD TBD (~0.2 s): reduction of every running cooldown / charge clock per kill.")]
        [Min(0f)] [SerializeField] private float cooldownReduction = 0.2f;

        [Header("Spirits")]
        [Tooltip("CA_Kerem_Passive_Spirit — only its effects are used (Damage + Slow); delivery is ignored.")]
        [SerializeField] private ComposedAbilitySO spiritAbility;
        [Min(0.5f)] [SerializeField] private float spiritRange = 8f;
        [Min(0.1f)] [SerializeField] private float spiritInterval = 3f;
        [Min(0.1f)] [SerializeField] private float spiritLifetime = 12f;
        [Min(0)] [SerializeField] private int maxSpirits = 8;

        private class Spirit
        {
            public BaseEnemy Host;
            public Vector3 Position;
            public float ExpireTime;
            public float NextJumpTime;
        }

        private readonly List<Spirit> _spirits = new();
        private readonly Queue<(Vector3 pos, int segments, BaseEnemy enemy)> _pendingKills = new();
        private AbilityController _abilities;

        /// <summary>Server: active spirit count (Ultimate/UI hooks, debugging).</summary>
        public int SpiritCount => _spirits.Count;

        private void Awake() => _abilities = GetComponent<AbilityController>();

        public override void OnNetworkSpawn()
        {
            if (IsServer) TeamEventBus.OnAllyKilledEnemy += HandleKill;
        }

        public override void OnNetworkDespawn()
        {
            if (IsServer) TeamEventBus.OnAllyKilledEnemy -= HandleKill;
            _spirits.Clear();
            _pendingKills.Clear();
        }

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

            while (_pendingKills.Count > 0)
            {
                var (pos, segments, enemy) = _pendingKills.Dequeue();
                if (explosionAbility != null) explosionAbility.ExecuteDelivery(_abilities, pos);
                _abilities.Cooldowns.ReduceAllActive(cooldownReduction);

                // Spirits riding the dead enemy get a fresh lifetime and jump now.
                foreach (Spirit s in _spirits)
                {
                    if (s.Host != enemy) continue;
                    s.ExpireTime = Time.time + spiritLifetime;
                    s.NextJumpTime = Time.time;
                }

                for (int i = 0; i < segments && _spirits.Count < maxSpirits; i++)
                {
                    _spirits.Add(new Spirit
                    {
                        Host = enemy, Position = pos,
                        ExpireTime = Time.time + spiritLifetime, NextJumpTime = Time.time,
                    });
                }
            }

            TickSpirits();
        }

        private void TickSpirits()
        {
            if (_spirits.Count == 0) return;

            _spirits.RemoveAll(s => Time.time >= s.ExpireTime);

            BaseEnemy[] enemies = null; // fetched lazily: jumps are rare (every 3 s per spirit)
            foreach (Spirit s in _spirits)
            {
                if (s.Host != null && s.Host.IsAlive) s.Position = s.Host.transform.position;
                if (Time.time < s.NextJumpTime) continue;

                enemies ??= FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None);
                BaseEnemy target = FindJumpTarget(s, enemies);
                s.NextJumpTime = Time.time + spiritInterval;
                if (target == null) continue; // nothing in range: stay put, retry next interval

                s.Host = target;
                s.Position = target.transform.position;
                if (spiritAbility != null)
                    AbilityTargeting.ApplyEffects(spiritAbility, target.gameObject, gameObject, s.Position, s.Position);
                // Hook: spirit jump VFX.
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
