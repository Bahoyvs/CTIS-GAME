using System;
using System.Collections;
using CBuilding.Abilities;
using CBuilding.Abilities.Delivery;
using CBuilding.Core;
using CBuilding.StatusEffects;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.Heroes
{
    /// <summary>
    /// Kerem Ultimate — Singularity state (sibling of HeroController/AbilityController).
    /// SERVER: leap, Ultimate Mode timer, Singularity bar, burning traces, explosion.
    /// OWNER: the leap motion (movement is owner-authoritative, same as Gobluna's leap).
    /// The on-screen bar is part of KeremHud.
    /// Bar fills from damage Kerem deals, skill uses and distance moved.
    /// </summary>
    [RequireComponent(typeof(AbilityController))]
    public class KeremUltimateController : NetworkBehaviour
    {
        private readonly NetworkVariable<bool> _netInMode = new(
            false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        private readonly NetworkVariable<float> _netBar = new(
            0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        /// <summary>Any peer: Ultimate Mode active (VFX hooks).</summary>
        public NetworkVariable<bool> NetInMode => _netInMode;
        /// <summary>Any peer: Singularity bar 0..1.</summary>
        public NetworkVariable<float> NetBar => _netBar;

        /// <summary>Any peer, for the VFX: he leaps (from, to, seconds); the explosion is coming (seconds); it went off (where).</summary>
        public event Action<Vector3, Vector3, float> OnLeap;
        public event Action<float> OnGather;
        public event Action<Vector3> OnExploded;

        private const float TraceLineSpacing = 2f; // a trace is 1.2 m in radius, so the line has no gaps

        private AbilityController _abilities;
        private HeroController _hero;
        private KeremUltimateDataSO _data;
        private bool _leaping;
        private float _nextTraceTime;
        private Vector3 _lastPos;

        private void Awake()
        {
            _abilities = GetComponent<AbilityController>();
            _hero = GetComponent<HeroController>();
        }

        public override void OnNetworkSpawn()
        {
            if (IsServer)
            {
                TeamEventBus.OnAllyDealtDamage += HandleDealtDamage;
                _abilities.OnAbilityActivated += HandleAbilityActivated;
            }
        }

        public override void OnNetworkDespawn()
        {
            if (IsServer)
            {
                TeamEventBus.OnAllyDealtDamage -= HandleDealtDamage;
                _abilities.OnAbilityActivated -= HandleAbilityActivated;
            }
            EndFlight();
        }

        // ---------------------------------------------------------------- SERVER

        public bool ServerCanActivate() => !_leaping && (!_netInMode.Value || _netBar.Value >= 1f);

        public void ServerActivate(KeremUltimateDataSO data, Vector3 aimPoint)
        {
            if (!IsServer || data == null) return;
            _data = data;

            if (_netInMode.Value)
            {
                StartCoroutine(ExplodeRoutine());
                return;
            }
            StartCoroutine(LeapRoutine(aimPoint));
        }

        private IEnumerator LeapRoutine(Vector3 aimPoint)
        {
            _leaping = true;
            Vector3 origin = transform.position;
            Vector3 toAim = aimPoint - origin;
            toAim.y = 0f;
            Vector3 destination = origin + Vector3.ClampMagnitude(toAim, _data.leapRange);

            if (_data.originBurnAbility != null) _data.originBurnAbility.ExecuteDelivery(_abilities, origin);
            if (_data.leapRootEffect != null && TryGetComponent<StatusEffectController>(out var status))
                status.ApplyEffect(_data.leapRootEffect, gameObject);
            LeapRpc(origin, destination, _data.leapDuration);

            // Trail follows the replicated position (owner moves, server observes).
            // Ends on the clock: waits are rounded up to whole frames, and summing them made the landing late.
            float nextDrop = Time.time;
            for (float end = Time.time + _data.leapDuration; Time.time < end;)
            {
                if (Time.time >= nextDrop)
                {
                    nextDrop += _data.trailDropInterval;
                    if (_data.trailBurnAbility != null) _data.trailBurnAbility.ExecuteDelivery(_abilities, transform.position);
                }
                yield return null;
            }

            if (_data.landingPushAbility != null) _data.landingPushAbility.ExecuteDelivery(_abilities, transform.position);
            _leaping = false;

            _netBar.Value = 0f;
            _netInMode.Value = true;
            _lastPos = transform.position;

            yield return new WaitForSeconds(_data.modeDuration);
            EndMode();
        }

        private void EndMode()
        {
            _netInMode.Value = false;
            _netBar.Value = 0f;
            _abilities.Cooldowns.Commit(AbilitySlot.Ultimate, _data.ultimateCooldown);
        }

        /// <summary>The press spends the bar at once; the blast follows after a short breath, wherever he is by then.</summary>
        private IEnumerator ExplodeRoutine()
        {
            _netBar.Value = 0f;
            if (_data.explosionWindup > 0f)
            {
                GatherRpc(_data.explosionWindup);
                yield return new WaitForSeconds(_data.explosionWindup);
            }
            ExplodedRpc(transform.position);
            if (_data.explosionAbility != null) _data.explosionAbility.ExecuteDelivery(_abilities, transform.position);
            _netBar.Value = 0f; // the explosion's own damage doesn't fill the next one
            CombatLogManager.LogAction(_hero != null ? _hero.DisplayName : name, "used", "Singularity_Explosion", transform.position);
        }

        private void AddBar(float amount)
        {
            if (!_netInMode.Value || amount <= 0f) return;
            _netBar.Value = Mathf.Min(1f, _netBar.Value + amount);
        }

        private void Update()
        {
            if (!IsServer || !_netInMode.Value || _data == null) return;

            Vector3 pos = transform.position;
            AddBar(Vector3.Distance(pos, _lastPos) * _data.fillPerMeter);
            _lastPos = pos;
        }

        private void HandleDealtDamage(GameObject ally, GameObject victim, float amount, DamageFlags flags)
        {
            if (ally != gameObject || !_netInMode.Value) return;
            AddBar(amount * _data.fillPerDamage);

            // Every hit (Primary, skills, passive) leaves a burning trace, rate-limited. Burn ticks and the fire on the
            // ground are not hits: they would light the next trace themselves, and the fire would never go out.
            if ((flags & DamageFlags.DoT) != 0 || AbilityZone.IsPulsing) return;
            if (_data.burningTraceAbility != null && Time.time >= _nextTraceTime && victim != null)
            {
                _nextTraceTime = Time.time + _data.traceInterval;
                _data.burningTraceAbility.ExecuteDelivery(_abilities, victim.transform.position);
            }
        }

        /// <summary>
        /// Server: a skill that may deal no damage (Convergence) leaves its burning trace along a line.
        /// No-op outside Ultimate Mode.
        /// </summary>
        public void ServerLeaveTraceLine(Vector3 from, Vector3 to)
        {
            if (!IsServer || !_netInMode.Value || _data == null || _data.burningTraceAbility == null) return;

            _nextTraceTime = Time.time + _data.traceInterval; // the skill's own hits don't stack a second trace on top
            int steps = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(from, to) / TraceLineSpacing));
            for (int i = 0; i <= steps; i++)
                _data.burningTraceAbility.ExecuteDelivery(_abilities, Vector3.Lerp(from, to, i / (float)steps));
        }

        private void HandleAbilityActivated(AbilitySlot slot)
        {
            if (slot == AbilitySlot.Skill1 || slot == AbilitySlot.Skill2) AddBar(_data != null ? _data.fillPerSkillUse : 0f);
        }

        [Rpc(SendTo.Everyone)]
        private void GatherRpc(float seconds) => OnGather?.Invoke(seconds);

        [Rpc(SendTo.Everyone)]
        private void ExplodedRpc(Vector3 position) => OnExploded?.Invoke(position);

        // ---------------------------------------------------------------- OWNER: leap motion

        [Rpc(SendTo.Everyone)]
        private void LeapRpc(Vector3 origin, Vector3 destination, float duration)
        {
            OnLeap?.Invoke(origin, destination, duration);
            if (IsOwner) StartCoroutine(OwnerLeap(destination, duration));
        }

        private IEnumerator OwnerLeap(Vector3 destination, float duration)
        {
            var cc = GetComponent<CharacterController>();
            if (cc == null) yield break;

            Vector3 start = transform.position;
            destination.y = start.y;
            BeginFlight(cc);
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                cc.Move(Vector3.Lerp(start, destination, t / duration) - transform.position);
                yield return null;
            }
            cc.Move(destination - transform.position);
            EndFlight();
        }

        // In the air he passes over enemies and teammates; only the level stops him.
        private CharacterController _flying;
        private LayerMask _groundedExcludes;

        private void BeginFlight(CharacterController cc)
        {
            EndFlight();
            _flying = cc;
            _groundedExcludes = cc.excludeLayers;
            cc.excludeLayers = _groundedExcludes | LayerMask.GetMask("Enemy", "Player");
        }

        private void EndFlight()
        {
            if (_flying != null) _flying.excludeLayers = _groundedExcludes;
            _flying = null;
        }

        private void OnDisable() => EndFlight();
    }
}
