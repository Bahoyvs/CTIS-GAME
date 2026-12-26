using System.Collections.Generic;
using CBuilding.Core;
using CBuilding.Heroes.Gobluna;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Gobluna's heal visuals (GOB-PS-01, GOB-HEAL-S/M/L). Both are cosmetic and fire very often
    /// (the Siphoner passive triggers on almost every shot), so they go out as unreliable RPCs and
    /// are throttled on the server:
    ///   - PS-01: a thin ground ring where her damage landed (GoblunaHeroController.OnSiphonPulse);
    ///   - HEAL-S/M/L: the received-heal overlay on the ally, by source size
    ///     (TeamEventBus.OnHealVfx: S passive + darts, M Feature circle, L Ultimate blast).
    /// </summary>
    public class GoblunaHealVfx : NetworkBehaviour
    {
        [Header("GOB-PS-01 (floor ring, drawn at the damaged unit's feet)")]
        [SerializeField] private PixelFxSprite siphonPulseFx;
        [Tooltip("Minimum seconds between pulses (keeps the screen calm under heavy fire).")]
        [Min(0f)] [SerializeField] private float pulseMinGap = 0.05f;

        [Header("GOB-HEAL (overlay at the ally's feet, follows them)")]
        [SerializeField] private PixelFxSprite healSmallFx;
        [SerializeField] private PixelFxSprite healMediumFx;
        [SerializeField] private PixelFxSprite healLargeFx;
        [Tooltip("Minimum seconds between two overlays of the same size on the same ally.")]
        [Min(0f)] [SerializeField] private float healMinGap = 0.4f;
        [SerializeField] private float lift = 0.06f;

        [Header("GOB-S1-02 (Skill 1 throw puff, pivot at the hand)")]
        [SerializeField] private PixelFxSprite throwFx;

        private float _lastPulse;
        private readonly Dictionary<(ulong, byte), float> _lastHeal = new();

        // client-side followers (the overlay stays on the ally while it plays)
        private class Follow { public Transform Fx, Target; public Vector3 Offset; }
        private readonly List<Follow> _follow = new();

        public override void OnNetworkSpawn()
        {
            if (!IsServer) return;
            GoblunaHeroController.OnSiphonPulse += HandlePulse;
            GoblunaDartVisual.OnVolleyStarted += HandleVolley;
            TeamEventBus.OnHealVfx += HandleHeal;
        }

        public override void OnNetworkDespawn()
        {
            GoblunaHeroController.OnSiphonPulse -= HandlePulse;
            GoblunaDartVisual.OnVolleyStarted -= HandleVolley;
            TeamEventBus.OnHealVfx -= HandleHeal;
            _follow.Clear();
        }

        // ---------------- server ----------------

        private void HandlePulse(GameObject caster, GameObject victim)
        {
            if (caster != gameObject || victim == null) return;
            if (Time.time - _lastPulse < pulseMinGap) return;
            _lastPulse = Time.time;
            PulseRpc(VfxBodies.Feet(VfxBodies.BodyOf(victim), victim.transform));
        }

        private void HandleVolley(GameObject caster, Vector3 position, Vector3 direction)
        {
            if (caster == gameObject) ThrowRpc(position, direction);
        }

        private void HandleHeal(GameObject caster, GameObject target, HealVfxSize size)
        {
            if (caster != gameObject || target == null) return;
            if (!target.TryGetComponent(out NetworkObject no)) return;

            var key = (no.NetworkObjectId, (byte)size);
            if (_lastHeal.TryGetValue(key, out float last) && Time.time - last < healMinGap) return;
            _lastHeal[key] = Time.time;
            HealRpc(no, (byte)size);
        }

        // ---------------- clients ----------------

        [Rpc(SendTo.Everyone, Delivery = RpcDelivery.Unreliable)]
        private void PulseRpc(Vector3 feet)
        {
            PixelFxSprite.Spawn(siphonPulseFx, VfxBodies.Lift(feet, lift), Vector3.zero);
        }

        [Rpc(SendTo.Everyone, Delivery = RpcDelivery.Unreliable)]
        private void ThrowRpc(Vector3 position, Vector3 direction)
        {
            PixelFxSprite.Spawn(throwFx, position, direction);
        }

        [Rpc(SendTo.Everyone, Delivery = RpcDelivery.Unreliable)]
        private void HealRpc(NetworkObjectReference target, byte size)
        {
            if (!target.TryGet(out NetworkObject no)) return;
            PixelFxSprite prefab = size == (byte)HealVfxSize.Large ? healLargeFx
                                 : size == (byte)HealVfxSize.Medium ? healMediumFx : healSmallFx;
            if (prefab == null) return;

            Vector3 feet = VfxBodies.Feet(VfxBodies.BodyOf(no.gameObject), no.transform);
            PixelFxSprite fx = PixelFxSprite.Spawn(prefab, VfxBodies.Lift(feet, lift), Vector3.zero);
            if (fx != null)
                _follow.Add(new Follow { Fx = fx.transform, Target = no.transform, Offset = fx.transform.position - no.transform.position });
        }

        private void LateUpdate()
        {
            for (int i = _follow.Count - 1; i >= 0; i--)
            {
                Follow f = _follow[i];
                if (f.Fx == null || f.Target == null) { _follow.RemoveAt(i); continue; }
                f.Fx.position = f.Target.position + f.Offset;
            }
        }
    }
}
