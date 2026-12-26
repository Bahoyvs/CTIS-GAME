using System.Collections.Generic;
using CBuilding.Core;
using CBuilding.StatusEffects;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.Heroes.Ironworks
{
    /// <summary>
    /// Skill 1 — Hex Barrier (GDD). A player barrier with Fortification Points (FP) that
    /// keeps enemies and enemy skills out:
    ///  - Enemy movement: a carving NavMeshObstacle on the prefab (no code).
    ///  - Enemy damage: heroes inside get a damage guard; any hit whose source is OUTSIDE
    ///    the barrier is eaten by FP instead. FP 0 = the barrier falls.
    ///  - Enemy projectiles stop at the wall (EnemyProjectile) and enemy debuffs from outside
    ///    don't land on heroes inside (StatusEffectController.ApplyEffect), both via <see cref="FindBlocking"/>.
    /// Pickup: heroes inside gain <see cref="pickupDamageReduction"/> (GDD: 30% DR, short).
    ///
    /// For bosses (T2): <see cref="Active"/> lists live barriers; use <see cref="Contains"/>,
    /// <see cref="ServerAbsorb"/> (e.g. rocks hitting a barrier) and <see cref="ServerBreak"/>
    /// (Demolition's dash). Attacks that pass through barriers (Seismic Expanse) carry
    /// DamageFlags.IgnoresBarriers.
    /// </summary>
    public class IronworksHexBarrier : IronworksDeployment
    {
        public static readonly List<IronworksHexBarrier> Active = new();

        [Min(0.5f)] public float radius = 3f;
        [Tooltip("Fortification Points (GDD: TBD).")]
        [Min(1f)] public float maxFortificationPoints = 300f;
        [Tooltip("Effect_Ironworks_HexDR — incomingDamageMultiplier 0.7, short duration, not a debuff.")]
        public EffectDataSO pickupDamageReduction;

        private readonly NetworkVariable<float> _fp = new(
            0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        private readonly Dictionary<BaseHero, Guard> _guarded = new();
        private float _nextScan;
        private bool _broken;

        public NetworkVariable<float> FortificationPoints => _fp;

        /// <summary>Server-only, cosmetic: an attack came from <c>source</c> and FP soaked some of it.</summary>
        public event System.Action<Vector3> ServerAbsorbedHit;

        /// <summary>Server-only: it fell (FP gone, or broken by a boss) rather than being picked up.</summary>
        public bool Broken => _broken;

        public bool Contains(Vector3 point)
        {
            Vector3 d = point - transform.position;
            d.y = 0f;
            return d.sqrMagnitude <= radius * radius;
        }

        /// <summary>The live barrier that <paramref name="target"/> is inside of and <paramref name="from"/> is outside of, or null.</summary>
        public static IronworksHexBarrier FindBlocking(Vector3 target, Vector3 from)
        {
            foreach (IronworksHexBarrier b in Active)
                if (b != null && b.IsSpawned && b.Contains(target) && !b.Contains(from)) return b;
            return null;
        }

        /// <summary>True when a barrier stands between an enemy skill at <paramref name="from"/> and <paramref name="target"/>.</summary>
        public static bool Blocks(Vector3 target, Vector3 from) => FindBlocking(target, from) != null;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            Active.Add(this);
            if (IsServer) _fp.Value = maxFortificationPoints;
        }

        public override void OnNetworkDespawn()
        {
            base.OnNetworkDespawn();
            Active.Remove(this);
            foreach (var kv in _guarded) if (kv.Key != null) kv.Key.GetComponent<DamageModifierPipeline>()?.Unregister(kv.Value);
            _guarded.Clear();
        }

        /// <summary>Server: FP soaks <paramref name="amount"/>; returns what got through.</summary>
        public float ServerAbsorb(float amount, Vector3? source = null)
        {
            if (!IsServer || !IsSpawned) return amount;
            float soaked = Mathf.Min(_fp.Value, amount);
            _fp.Value -= soaked;
            if (soaked > 0f) ServerAbsorbedHit?.Invoke(source ?? transform.position);
            // Falls next frame: despawning here would unregister guards mid damage-pipeline loop.
            if (_fp.Value <= 0f) _broken = true;
            return amount - soaked;
        }

        public void ServerBreak()
        {
            _broken = true;
            ServerDestroy();
        }

        private void Update()
        {
            if (!IsServer) return;
            if (_broken) { ServerBreak(); return; }
            if (Time.time < _nextScan) return;
            _nextScan = Time.time + 0.2f;

            foreach (BaseHero hero in BaseHero.ActiveHeroes)
            {
                if (hero == null) continue;
                bool inside = hero.IsAlive && Contains(hero.transform.position);
                bool guarded = _guarded.ContainsKey(hero);
                if (inside == guarded) continue;

                var pipeline = hero.GetComponent<DamageModifierPipeline>();
                if (pipeline == null) continue;
                if (inside)
                {
                    var g = new Guard(this);
                    _guarded[hero] = g;
                    pipeline.Register(g);
                }
                else
                {
                    pipeline.Unregister(_guarded[hero]);
                    _guarded.Remove(hero);
                }
            }
        }

        protected override void OnPickedUp()
        {
            if (pickupDamageReduction == null) return;
            foreach (BaseHero hero in BaseHero.ActiveHeroes)
            {
                if (hero != null && hero.IsAlive && Contains(hero.transform.position) &&
                    hero.TryGetComponent(out StatusEffectController status))
                    status.ApplyEffect(pickupDamageReduction, Kit != null ? Kit.gameObject : null);
            }
        }

        private class Guard : IDamageModifier
        {
            private readonly IronworksHexBarrier _barrier;
            public Guard(IronworksHexBarrier barrier) => _barrier = barrier;

            public int Priority => 240; // before Block: the barrier takes the hit first

            public float Modify(in DamageInfo info, float currentAmount)
            {
                if (_barrier == null || !_barrier.IsSpawned) return currentAmount;
                if ((info.Flags & (DamageFlags.Healing | DamageFlags.DoT | DamageFlags.IgnoresBarriers)) != 0) return currentAmount;
                if (info.Instigator != null && info.Instigator.GetComponent<BaseHero>() != null) return currentAmount;

                // Projectiles report the shooter as instigator, so "outside" = where the attack came from.
                Vector3 source = info.Instigator != null ? info.Instigator.transform.position : info.HitPoint;
                return _barrier.Contains(source) ? currentAmount : _barrier.ServerAbsorb(currentAmount, source);
            }
        }
    }
}
