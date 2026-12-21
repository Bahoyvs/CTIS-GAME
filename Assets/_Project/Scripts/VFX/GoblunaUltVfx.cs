using System.Collections.Generic;
using CBuilding.Heroes.Gobluna;
using CBuilding.StatusEffects;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Gobluna's Ultimate visuals, on Hero_Gobluna.
    ///   U-01 activation and U-08 end play when the ult-mode status appears / disappears in her replicated
    ///   status list (every peer sees it, no RPC needed); U-02 aura (back + front layers) loops while it lasts.
    ///   U-05 send, U-06 arrival on an ally and U-07 pass-through hits come from server events as RPCs.
    ///   The blast itself (U-03 orb + U-04 trail) lives on the projectile: GoblunaBlastVisual.
    /// </summary>
    public class GoblunaUltVfx : NetworkBehaviour
    {
        [SerializeField] private EffectDataSO ultModeEffect;
        [SerializeField] private PixelFxSprite activationFx;
        [SerializeField] private PixelFxSprite auraBackFx;
        [SerializeField] private PixelFxSprite auraFrontFx;
        [SerializeField] private PixelFxSprite endFx;
        [SerializeField] private PixelFxSprite sendFx;
        [SerializeField] private PixelFxSprite arrivalFx;
        [SerializeField] private PixelFxSprite passHitFx;
        [Tooltip("Sorting order of her own sprite: the back aura draws just below it, the front just above.")]
        [SerializeField] private int heroOrder = 0;
        [SerializeField] private float lift = 0.05f;

        private StatusEffectController _status;
        private bool _active;
        private PixelFxSprite _back, _front;
        private readonly List<(PixelFxSprite fx, Transform follow, bool centre)> _followers = new();

        private void Awake() => _status = GetComponent<StatusEffectController>();

        public override void OnNetworkSpawn()
        {
            if (IsServer)
            {
                GoblunaHeroController.OnUltBlastSent += HandleSent;
                AllyBounceProjectile.OnArrivedAtAlly += HandleArrived;
                AllyBounceProjectile.OnPassHit += HandlePassHit;
            }
        }

        public override void OnNetworkDespawn()
        {
            GoblunaHeroController.OnUltBlastSent -= HandleSent;
            AllyBounceProjectile.OnArrivedAtAlly -= HandleArrived;
            AllyBounceProjectile.OnPassHit -= HandlePassHit;
            StopAura();
        }

        // ---------------- server ----------------
        private void HandleSent(GameObject caster) { if (caster == gameObject) SendRpc(); }

        private void HandleArrived(GameObject caster, GameObject ally)
        {
            if (caster == gameObject && ally != null && ally.TryGetComponent<NetworkObject>(out var no)) ArriveRpc(no);
        }

        private void HandlePassHit(GameObject caster, Vector3 point)
        {
            if (caster == gameObject) PassRpc(point);
        }

        // ---------------- clients ----------------
        [Rpc(SendTo.Everyone, Delivery = RpcDelivery.Unreliable)]
        private void SendRpc() => Follow(Spawn(sendFx, Feet(transform), heroOrder + 2), transform, false);

        [Rpc(SendTo.Everyone, Delivery = RpcDelivery.Unreliable)]
        private void ArriveRpc(NetworkObjectReference ally)
        {
            if (!ally.TryGet(out var no)) return;
            Follow(Spawn(arrivalFx, Centre(no.transform), 103), no.transform, true);
        }

        [Rpc(SendTo.Everyone, Delivery = RpcDelivery.Unreliable)]
        private void PassRpc(Vector3 point) => Spawn(passHitFx, point, 103);

        private void LateUpdate()
        {
            if (!IsSpawned) return;
            bool active = IsUltActive();
            if (active && !_active)
            {
                Follow(Spawn(activationFx, Feet(transform), heroOrder + 2), transform, false);
                _back = Spawn(auraBackFx, Feet(transform), heroOrder - 1, true);
                _front = Spawn(auraFrontFx, Feet(transform), heroOrder + 1, true);
            }
            else if (!active && _active)
            {
                StopAura();
                Follow(Spawn(endFx, Feet(transform), heroOrder + 1), transform, false);
            }
            _active = active;

            if (_back != null) _back.transform.position = Feet(transform);
            if (_front != null) _front.transform.position = Feet(transform);
            for (int i = _followers.Count - 1; i >= 0; i--)
            {
                var f = _followers[i];
                if (f.fx == null || f.follow == null) { _followers.RemoveAt(i); continue; }
                f.fx.transform.position = f.centre ? Centre(f.follow) : Feet(f.follow);
            }
        }

        private bool IsUltActive()
        {
            if (_status == null || ultModeEffect == null) return false;
            int hash = ultModeEffect.EffectHash;
            foreach (var e in _status.SyncedEffects) if (e.EffectHash == hash) return true;
            return false;
        }

        private void StopAura()
        {
            if (_back != null) Destroy(_back.gameObject);
            if (_front != null) Destroy(_front.gameObject);
            _back = _front = null;
        }

        private PixelFxSprite Spawn(PixelFxSprite prefab, Vector3 pos, int order, bool persistent = false)
        {
            if (prefab == null) return null;
            var fx = persistent ? Instantiate(prefab, pos, Quaternion.identity) : PixelFxSprite.Spawn(prefab, pos, Vector3.zero);
            VfxBodies.SetOrder(fx, order);
            return fx;
        }

        private void Follow(PixelFxSprite fx, Transform t, bool centre)
        {
            if (fx != null && t != null) _followers.Add((fx, t, centre));
        }

        private Vector3 Feet(Transform t) => VfxBodies.Lift(VfxBodies.Feet(VfxBodies.BodyOf(t.gameObject), t), lift);
        private Vector3 Centre(Transform t) => VfxBodies.Lift(VfxBodies.Centre(VfxBodies.BodyOf(t.gameObject), t), lift);
    }
}
