using System;
using System.Collections.Generic;
using CBuilding.Core;
using CBuilding.Data;
using CBuilding.Enemies;
using CBuilding.Heroes;
using CBuilding.Heroes.Ironworks;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.StatusEffects
{
    /// <summary>
    /// GS-5.2 — the single status-effect component for every damage-receiving entity
    /// (hero, enemy, boss unit). Server-authoritative: effects are applied, ticked and
    /// expired on the server; clients receive a synced summary (control flags + active
    /// effect list) for input gating, VFX and UI.
    ///
    /// PREFAB SETUP: add next to BaseHero / BaseEnemy. DamageModifierPipeline is
    /// auto-added and shared with TakeDamage/ServerHeal (GS-5.4).
    ///
    /// Consumers:
    ///  - Movement reads MoveSpeedMultiplier and CanMove.
    ///  - AbilityController (GS-9) reads CanUseAbilities.
    ///  - BossGroupController (GS-13.3) subscribes to OnControlFlagsChanged to freeze
    ///    boss cooldowns while stunned.
    ///  - Boss Stagger (T2) uses the stun hook: OnStunApplied fills the bar,
    ///    GrantStunImmunity(MvpTuningSO.BossStaggerImmunity) when it is full.
    ///
    /// Stun Safety Rule (heroes only, GDD Global Combat Rules): StunSafetyThreshold s of
    /// Stun inside a rolling StunSafetyWindow s → break free + StunSafetyImmunity s of
    /// Stun immunity. "Stun" = an effect with ControlFlags.Stun and without Freeze
    /// (Frozen / Ice Shell is excepted by the GDD).
    /// </summary>
    [RequireComponent(typeof(DamageModifierPipeline))]
    public class StatusEffectController : NetworkBehaviour
    {
        /// <summary>Client-visible summary of one active effect (UI icons, timers).</summary>
        public struct ActiveEffectSync : INetworkSerializable, IEquatable<ActiveEffectSync>
        {
            public int EffectHash;
            public float ExpiryServerTime; // NetworkManager.ServerTime based
            public int Stacks;

            public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
            {
                serializer.SerializeValue(ref EffectHash);
                serializer.SerializeValue(ref ExpiryServerTime);
                serializer.SerializeValue(ref Stacks);
            }

            public bool Equals(ActiveEffectSync other) =>
                EffectHash == other.EffectHash &&
                Mathf.Approximately(ExpiryServerTime, other.ExpiryServerTime) &&
                Stacks == other.Stacks;
        }

        private class ActiveEffect
        {
            public EffectDataSO Data;
            public IStatusEffect Runtime;
            public StatusEffectContext Context;
            public float Remaining;
            public float TickTimer;
            public int Stacks = 1;
        }

        private readonly List<ActiveEffect> _active = new();

        private readonly NetworkVariable<ControlFlags> _controlFlags = new(
            ControlFlags.None,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server);

        private readonly NetworkList<ActiveEffectSync> _syncedEffects = new(
            readPerm: NetworkVariableReadPermission.Everyone,
            writePerm: NetworkVariableWritePermission.Server);

        // ---- Public query surface (valid on server and clients) ----

        public ControlFlags Flags => _controlFlags.Value;
        public bool CanMove => (Flags & (ControlFlags.Stun | ControlFlags.Root | ControlFlags.Freeze | ControlFlags.Isolate)) == 0;
        public bool CanUseAbilities => (Flags & (ControlFlags.Stun | ControlFlags.Silence | ControlFlags.Freeze | ControlFlags.Isolate)) == 0;
        public bool IsStunned => (Flags & (ControlFlags.Stun | ControlFlags.Freeze)) != 0;
        public bool IsStealthed => (Flags & ControlFlags.Stealth) != 0;

        // Replicated: hero movement is owner-authoritative, so a client-owned hero needs the value too.
        private readonly NetworkVariable<float> _moveSpeedMultiplier = new(
            1f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        /// <summary>Server-computed product of all active moveSpeedMultipliers (valid on every peer).</summary>
        public float MoveSpeedMultiplier => _moveSpeedMultiplier.Value;

        public NetworkList<ActiveEffectSync> SyncedEffects => _syncedEffects;

        /// <summary>(previous, current) — raised on server and clients.</summary>
        public event Action<ControlFlags, ControlFlags> OnControlFlagsChanged;

        /// <summary>Server-only. Raised on apply/expire with the effect data.</summary>
        public event Action<EffectDataSO> OnEffectApplied;
        public event Action<EffectDataSO> OnEffectExpired;

        // ---- Stun hook (Stun Safety Rule + Boss Stagger) ----

        /// <summary>Server-only. Raised when a Stun effect is applied or re-applied (not when blocked by immunity). Args: effect, source.</summary>
        public event Action<EffectDataSO, GameObject> OnStunApplied;

        /// <summary>
        /// Server-only. Raised for every Stun applied to any controller (target, effect, source).
        /// Lets a caster react to stuns it caused without knowing its targets (e.g. Bahadır's
        /// pass-through stun VFX).
        /// </summary>
        public static event Action<StatusEffectController, EffectDataSO, GameObject> OnAnyStunApplied;

        /// <summary>Server-only. True while new Stuns are ignored.</summary>
        public bool IsStunImmune => Time.time < _stunImmuneUntil;

        /// <summary>
        /// Server-only. GDD general rule: a hidden character who uses a skill or a Primary Attack
        /// becomes visible — every active effect that grants Stealth ends now.
        /// </summary>
        public void ServerBreakStealth()
        {
            if (!IsServer || !IsStealthed) return;
            bool removed = false;
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if ((_active[i].Data.controlFlags & ControlFlags.Stealth) == 0) continue;
                ExpireEffect(_active[i], rebuild: false);
                removed = true;
            }
            if (removed) RebuildAggregatesAndSync();
        }

        /// <summary>
        /// Server-only. Ends every active Stun now and ignores new Stuns for <paramref name="seconds"/>
        /// (extends, never shortens, an existing immunity). Used by the Stun Safety Rule and Boss Stagger.
        /// </summary>
        public void GrantStunImmunity(float seconds)
        {
            if (!IsServer) return;
            _stunImmuneUntil = Mathf.Max(_stunImmuneUntil, Time.time + seconds);
            bool removed = false;
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (!IsStun(_active[i].Data)) continue;
                ExpireEffect(_active[i], rebuild: false);
                removed = true;
            }
            if (removed) RebuildAggregatesAndSync();
        }

        private static bool IsStun(EffectDataSO data) =>
            (data.controlFlags & ControlFlags.Stun) != 0 && (data.controlFlags & ControlFlags.Freeze) == 0;

        private bool _stunSafetyEnabled;            // heroes only (bosses use Stagger instead)
        private float _stunImmuneUntil;
        private bool _hasStun;                      // cached by RebuildAggregatesAndSync
        private float _stunStart = -1f;             // start of the ongoing Stun, -1 if none
        private readonly List<Vector2> _stunSpans = new(); // finished Stuns (start, end) inside the window

        private void Awake()
        {
            _stunSafetyEnabled = GetComponent<BaseHero>() != null;
        }

        private void TickStunSafety()
        {
            float now = Time.time;
            if (_hasStun && _stunStart < 0f) _stunStart = now;
            else if (!_hasStun && _stunStart >= 0f)
            {
                _stunSpans.Add(new Vector2(_stunStart, now));
                _stunStart = -1f;
            }

            var tuning = MvpTuningSO.Current;
            float from = now - tuning.StunSafetyWindow;
            for (int i = _stunSpans.Count - 1; i >= 0; i--)
            {
                if (_stunSpans[i].y <= from) _stunSpans.RemoveAt(i);
            }
            if (!_hasStun) return;

            float total = now - Mathf.Max(_stunStart, from);
            foreach (var span in _stunSpans) total += span.y - Mathf.Max(span.x, from);
            if (total < tuning.StunSafetyThreshold) return;

            _stunSpans.Clear();
            _stunStart = -1f;
            GrantStunImmunity(tuning.StunSafetyImmunity);
        }

        public override void OnNetworkSpawn()
        {
            _controlFlags.OnValueChanged += RaiseFlagsChanged;
        }

        public override void OnNetworkDespawn()
        {
            _controlFlags.OnValueChanged -= RaiseFlagsChanged;
        }

        private void RaiseFlagsChanged(ControlFlags previous, ControlFlags current)
        {
            OnControlFlagsChanged?.Invoke(previous, current);
        }

        // ---- Server API ----

        /// <summary>
        /// Server-only. Applies an effect, resolving the data's StackingPolicy (GS-5.2).
        /// An enemy's debuff is stopped by a Hex Barrier standing between it and the hero, unless
        /// <paramref name="ignoresBarriers"/> (Seismic Expanse, ground zones already under the hero).
        /// </summary>
        public void ApplyEffect(EffectDataSO data, GameObject source = null, bool ignoresBarriers = false)
        {
            if (!IsServer)
            {
                Debug.LogWarning("[StatusEffectController] ApplyEffect is server-only.");
                return;
            }
            if (data == null) return;
            if (!ignoresBarriers && data.isDebuff && _stunSafetyEnabled && source != null &&
                source.GetComponent<BaseEnemy>() != null &&
                IronworksHexBarrier.Blocks(transform.position, source.transform.position)) return;
            bool isStun = IsStun(data);
            if (isStun && IsStunImmune) return;

            var existing = FindActive(data);
            if (existing != null)
            {
                switch (data.stackingPolicy)
                {
                    case StackingPolicy.Ignore:
                        return;

                    case StackingPolicy.Refresh:
                        existing.Remaining = data.duration;
                        break;

                    case StackingPolicy.StackDuration:
                        existing.Remaining += data.duration;
                        break;

                    case StackingPolicy.StackIntensity:
                        existing.Remaining = data.duration;
                        if (existing.Stacks < data.maxStacks)
                        {
                            existing.Stacks++;
                            existing.Runtime.OnStacksChanged(existing.Context, existing.Stacks);
                        }
                        break;
                }
                RebuildAggregatesAndSync();
                if (isStun) { OnStunApplied?.Invoke(data, source); OnAnyStunApplied?.Invoke(this, data, source); }
                return;
            }

            var context = new StatusEffectContext(this, source);
            var effect = new ActiveEffect
            {
                Data = data,
                Runtime = data.CreateRuntime(),
                Context = context,
                Remaining = data.duration,
                TickTimer = data.tickInterval,
            };

            _active.Add(effect);
            effect.Runtime.OnApply(context);
            OnEffectApplied?.Invoke(data);
            RebuildAggregatesAndSync();
            if (isStun) { OnStunApplied?.Invoke(data, source); OnAnyStunApplied?.Invoke(this, data, source); }
        }

        /// <summary>Server-only. Removes one effect by data reference (dispels, AllyRescue interactions).</summary>
        public bool RemoveEffect(EffectDataSO data)
        {
            if (!IsServer) return false;

            var effect = FindActive(data);
            if (effect == null) return false;

            ExpireEffect(effect);
            return true;
        }

        /// <summary>Server-only. Removes all debuffs (cleanse items / abilities).</summary>
        public void CleanseDebuffs()
        {
            if (!IsServer) return;

            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (_active[i].Data.isDebuff) ExpireEffect(_active[i]);
            }
        }

        /// <summary>Server-only. Clears everything (GS-2.4 run-reset / section transition).</summary>
        public void ClearAll()
        {
            if (!IsServer) return;

            for (int i = _active.Count - 1; i >= 0; i--)
            {
                ExpireEffect(_active[i]);
            }
        }

        public bool HasEffect(EffectDataSO data) => FindActive(data) != null;

        /// <summary>
        /// Bahadır kit support (GS-9): find the active runtime instance of a bespoke status
        /// class (e.g. SpywareMarkStatus) regardless of which EffectDataSO asset carries it.
        /// Backs EnemyRegistry.GetAllWithEffect&lt;T&gt;() — lets code query "is anyone marked"
        /// without holding a reference to the specific data asset.
        /// </summary>
        public T GetActiveEffectOfType<T>() where T : class, IStatusEffect
        {
            for (int i = 0; i < _active.Count; i++)
            {
                if (_active[i].Runtime is T match) return match;
            }
            return null;
        }

        // ---- Server tick loop ----

        private void Update()
        {
            if (!IsServer) return;
            if (_stunSafetyEnabled) TickStunSafety();
            if (_active.Count == 0) return;

            float dt = Time.deltaTime;
            bool dirty = false;

            for (int i = _active.Count - 1; i >= 0; i--)
            {
                var effect = _active[i];

                if (effect.Data.tickInterval > 0f)
                {
                    effect.TickTimer -= dt;
                    while (effect.TickTimer <= 0f)
                    {
                        effect.Runtime.OnTick(effect.Context, effect.Data.tickInterval);
                        effect.TickTimer += effect.Data.tickInterval;
                    }
                }

                effect.Remaining -= dt;
                if (effect.Remaining <= 0f)
                {
                    ExpireEffect(effect, rebuild: false);
                    dirty = true;
                }
            }

            if (dirty) RebuildAggregatesAndSync();
        }

        // ---- Internals ----

        private ActiveEffect FindActive(EffectDataSO data)
        {
            for (int i = 0; i < _active.Count; i++)
            {
                if (_active[i].Data == data) return _active[i];
            }
            return null;
        }

        private void ExpireEffect(ActiveEffect effect, bool rebuild = true)
        {
            effect.Runtime.OnExpire(effect.Context);
            _active.Remove(effect);
            OnEffectExpired?.Invoke(effect.Data);
            if (rebuild) RebuildAggregatesAndSync();
        }

        private void RebuildAggregatesAndSync()
        {
            var flags = ControlFlags.None;
            float speed = 1f;
            _hasStun = false;

            foreach (var effect in _active)
            {
                _hasStun |= IsStun(effect.Data);
                flags |= effect.Data.controlFlags;
                speed *= effect.Data.moveSpeedMultiplier;
            }

            _moveSpeedMultiplier.Value = speed;
            _controlFlags.Value = flags;

            _syncedEffects.Clear();
            float now = NetworkManager != null ? (float)NetworkManager.ServerTime.Time : Time.time;
            foreach (var effect in _active)
            {
                _syncedEffects.Add(new ActiveEffectSync
                {
                    EffectHash = effect.Data.EffectHash,
                    ExpiryServerTime = now + effect.Remaining,
                    Stacks = effect.Stacks,
                });
            }
        }
    }
}
