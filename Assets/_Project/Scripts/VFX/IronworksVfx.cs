using System.Collections;
using CBuilding.Core;
using CBuilding.Heroes;
using CBuilding.Heroes.Ironworks;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Ironworks' visuals (art in Art/Sprites/VFX/Ironworks). All cosmetic: the server only reports
    /// what happened (it already ran the gameplay), clients draw it.
    ///   - Primary, Impact Slam: ground splash at the slam spot (A1) + hit spark on the main target (A2).
    ///     Stage 2 / Stage 3 variants (A3/A4) are slotted but unused until Primary Attack stages exist.
    ///   - Passive, beam mode (a deployment is active): looping gauntlet aura (B1), muzzle (B2), tiled
    ///     beam body (B3) and push-wave impact (B4) for every beam shot.
    ///   - Feature, Aegis Feedback: parry flash in front of him (C1) and the shield-gain pulse (C2)
    ///     after a successful Block.
    /// Effects are authored facing east; <see cref="PixelFxSprite.SetDirection"/> aims or mirrors them.
    /// </summary>
    [RequireComponent(typeof(IronworksKit))]
    public class IronworksVfx : NetworkBehaviour
    {
        [Header("Primary - Impact Slam")]
        [SerializeField] private PixelFxSprite slamImpactFx;
        [SerializeField] private PixelFxSprite slamHitSparkFx;
        [Tooltip("Not used yet: Stage 2 (stun) variant of the splash.")]
        [SerializeField] private PixelFxSprite slamStage2Fx;
        [Tooltip("Not used yet: Stage 3 (crush + slow) variant of the splash.")]
        [SerializeField] private PixelFxSprite slamStage3Fx;

        [Header("Passive - beam mode")]
        [SerializeField] private PixelFxSprite beamAuraFx;
        [SerializeField] private PixelFxSprite beamMuzzleFx;
        [Tooltip("A tiled (Draw Mode: Tiled) looping segment; stretched from the gauntlet to the beam's end.")]
        [SerializeField] private PixelFxSprite beamBodyFx;
        [SerializeField] private PixelFxSprite beamImpactFx;
        [Tooltip("How long one beam shot stays on screen.")]
        [Min(0.05f)] [SerializeField] private float beamLifetime = 0.3f;

        [Header("Feature - Aegis Feedback")]
        [SerializeField] private PixelFxSprite parryFx;
        [SerializeField] private PixelFxSprite shieldGainFx;
        [Tooltip("How far in front of him the parry shield appears.")]
        [Min(0f)] [SerializeField] private float parryDistance = 0.9f;
        [Tooltip("Delay between the parry flash and the shield-gain pulse.")]
        [Min(0f)] [SerializeField] private float shieldGainDelay = 0.2f;

        [Header("Placement")]
        [SerializeField] private float lift = 0.06f;
        [Tooltip("How far below the sprite's centre the gauntlets are.")]
        [SerializeField] private float handsBelowCentre = 0.1f;
        [Tooltip("How far in front of him the muzzle sits.")]
        [SerializeField] private float muzzleForward = 0.45f;

        private IronworksKit _kit;
        private BaseHero _hero;
        private readonly NetworkVariable<bool> _beamMode = new(false);
        private PixelFxSprite _aura;

        private void Awake()
        {
            _kit = GetComponent<IronworksKit>();
            _hero = GetComponent<BaseHero>();
        }

        public override void OnNetworkSpawn()
        {
            _beamMode.OnValueChanged += OnBeamModeChanged;
            if (_beamMode.Value) SetAura(true);

            if (!IsServer) return;
            IronworksBasicAttack.OnSlam += HandleSlam;
            IronworksBasicAttack.OnBeamFired += HandleBeam;
            BarrierBlockDataSO.OnBlocked += HandleBlocked;
        }

        public override void OnNetworkDespawn()
        {
            _beamMode.OnValueChanged -= OnBeamModeChanged;
            IronworksBasicAttack.OnSlam -= HandleSlam;
            IronworksBasicAttack.OnBeamFired -= HandleBeam;
            BarrierBlockDataSO.OnBlocked -= HandleBlocked;
            SetAura(false);
        }

        // ---------------- server ----------------

        private void Update()
        {
            if (!IsServer || !IsSpawned) return;
            _beamMode.Value = _kit.HasActiveDeployment && !_kit.InOverdrive;
        }

        private void HandleSlam(GameObject caster, Vector3 spot, Vector3 dir, GameObject primary)
        {
            if (caster != gameObject) return;
            NetworkObjectReference target = default;
            if (primary != null && primary.TryGetComponent(out NetworkObject no)) target = no;
            SlamRpc(spot, dir, target);
        }

        private void HandleBeam(GameObject caster, Vector3 origin, Vector3 dir, float distance, bool hit)
        {
            if (caster == gameObject) BeamRpc(dir, distance, hit);
        }

        private void HandleBlocked(BaseHero blocker, DamageInfo info, float amount)
        {
            if (blocker != _hero) return;
            Vector3 dir = Vector3.zero;
            if (info.Instigator != null) dir = info.Instigator.transform.position - transform.position;
            else if (info.KnockbackDirection.sqrMagnitude > 0.001f) dir = -info.KnockbackDirection;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = transform.forward;
            ParryRpc(dir.normalized);
        }

        // ---------------- clients ----------------

        [Rpc(SendTo.Everyone)]
        private void SlamRpc(Vector3 spot, Vector3 dir, NetworkObjectReference primary)
        {
            Vector3 ground = new Vector3(spot.x, Feet().y, spot.z);
            VfxBodies.SetOrder(PixelFxSprite.Spawn(slamImpactFx, VfxBodies.Lift(ground, lift), Vector3.zero), 60);

            if (slamHitSparkFx != null && primary.TryGet(out NetworkObject no))
            {
                var body = VfxBodies.BodyOf(no.gameObject);
                VfxBodies.SetOrder(PixelFxSprite.Spawn(slamHitSparkFx, VfxBodies.Lift(VfxBodies.Centre(body, no.transform), lift), dir), 103);
            }
        }

        [Rpc(SendTo.Everyone, Delivery = RpcDelivery.Unreliable)]
        private void BeamRpc(Vector3 dir, float distance, bool hit)
        {
            Vector3 hand = HandsPoint() + dir * muzzleForward;
            Vector3 end = hand + dir * Mathf.Max(0f, distance - muzzleForward);

            VfxBodies.SetOrder(PixelFxSprite.Spawn(beamMuzzleFx, hand, dir), 104);

            if (beamBodyFx != null)
            {
                PixelFxSprite body = Instantiate(beamBodyFx, hand, Quaternion.identity);
                VfxBodies.StretchTiled(body, end - hand);
                VfxBodies.SetOrder(body, 101);
                Destroy(body.gameObject, beamLifetime);
            }

            if (hit) VfxBodies.SetOrder(PixelFxSprite.Spawn(beamImpactFx, end, dir), 104);
        }

        [Rpc(SendTo.Everyone)]
        private void ParryRpc(Vector3 dir)
        {
            Vector3 at = Chest() + dir * parryDistance;
            VfxBodies.SetOrder(PixelFxSprite.Spawn(parryFx, at, dir), 104);
            if (shieldGainFx != null) StartCoroutine(ShieldGain(dir));
        }

        private IEnumerator ShieldGain(Vector3 dir)
        {
            yield return new WaitForSeconds(shieldGainDelay);
            PixelFxSprite fx = PixelFxSprite.Spawn(shieldGainFx, Chest(), dir);
            if (fx == null) yield break;
            VfxBodies.SetOrder(fx, 105);
            fx.transform.SetParent(transform, true);   // the pulse stays on him if he moves
        }

        // ---------------- beam-mode aura ----------------

        private void OnBeamModeChanged(bool _, bool on) => SetAura(on);

        private void SetAura(bool on)
        {
            if (on && _aura == null && beamAuraFx != null)
            {
                _aura = Instantiate(beamAuraFx, HandsPoint(), Quaternion.identity);
                VfxBodies.SetOrder(_aura, 102);
            }
            else if (!on && _aura != null)
            {
                Destroy(_aura.gameObject);
                _aura = null;
            }
        }

        private void LateUpdate()
        {
            if (_aura != null) _aura.transform.position = HandsPoint();
        }

        // ---------------- placement ----------------

        private Vector3 Feet() => VfxBodies.Feet(VfxBodies.BodyOf(gameObject), transform);

        private Vector3 Chest() => VfxBodies.Centre(VfxBodies.BodyOf(gameObject), transform);

        private Vector3 HandsPoint()
        {
            Vector3 c = Chest();
            var cam = Camera.main;
            return cam != null ? c - cam.transform.up * handsBelowCentre - cam.transform.forward * lift : c;
        }
    }
}
