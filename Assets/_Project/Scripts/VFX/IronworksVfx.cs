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
    ///     In Stage 2 / Stage 3 the splash is the stun (A3) / crush + slow (A4) variant.
    ///   - Passive, beam mode (a deployment is active): looping gauntlet aura (B1), muzzle (B2), tiled
    ///     beam body (B3) and push-wave impact (B4) for every beam shot.
    ///   - Feature, Aegis Feedback: parry flash in front of him (C1) and the shield-gain pulse (C2)
    ///     after a successful Block.
    ///   - Passive, Adaptive Shield Systems: the hex dome while he has a Shield (form D1, idle loop D2,
    ///     break D3 when a hit empties it), the energy wave heal on the floor (D4), the heal tick on each
    ///     ally it healed (D5) and the deployment pickup / cooldown refund (D6).
    /// Effects are authored facing east; <see cref="PixelFxSprite.SetDirection"/> aims or mirrors them.
    /// </summary>
    [RequireComponent(typeof(IronworksKit))]
    public class IronworksVfx : NetworkBehaviour
    {
        [Header("Primary - Impact Slam")]
        [SerializeField] private PixelFxSprite slamImpactFx;
        [SerializeField] private PixelFxSprite slamHitSparkFx;
        [Tooltip("Stage 2 (stun) variant of the splash.")]
        [SerializeField] private PixelFxSprite slamStage2Fx;
        [Tooltip("Stage 3 (crush + slow) variant of the splash.")]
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

        [Header("Passive - Adaptive Shield Systems")]
        [SerializeField] private PixelFxSprite shieldFormFx;
        [Tooltip("Looping; lives while the Shield does.")]
        [SerializeField] private PixelFxSprite shieldIdleFx;
        [SerializeField] private PixelFxSprite shieldBreakFx;
        [SerializeField] private PixelFxSprite healWaveFx;
        [SerializeField] private PixelFxSprite healReceivedFx;
        [SerializeField] private PixelFxSprite pickupFx;
        [Tooltip("Seconds the form animation takes (frames / fps) before the idle loop takes over.")]
        [Min(0.05f)] [SerializeField] private float shieldFormDuration = 0.67f;
        [Min(0f)] [SerializeField] private float waveMinGap = 0.6f;
        [Min(0f)] [SerializeField] private float healMinGap = 0.5f;

        [Header("Placement")]
        [Tooltip("Pulled this far towards the camera (invisible on screen: orthographic) so the floor doesn't cut the lower half of the art.")]
        [SerializeField] private float lift = 0.6f;
        [Tooltip("How far below the sprite's centre the gauntlets are.")]
        [SerializeField] private float handsBelowCentre = 0.1f;
        [Tooltip("How far in front of him the muzzle sits.")]
        [SerializeField] private float muzzleForward = 0.45f;

        private IronworksKit _kit;
        private BaseHero _hero;
        private readonly NetworkVariable<bool> _beamMode = new(false);
        private PixelFxSprite _aura;
        private PixelFxSprite _dome;
        private Coroutine _formRoutine;
        private float _lastWave;
        private readonly System.Collections.Generic.Dictionary<ulong, float> _lastHeal = new();

        private void Awake()
        {
            _kit = GetComponent<IronworksKit>();
            _hero = GetComponent<BaseHero>();
        }

        public override void OnNetworkSpawn()
        {
            _beamMode.OnValueChanged += OnBeamModeChanged;
            if (_beamMode.Value) SetAura(true);
            _hero.OnShieldChanged += OnShieldChanged;
            if (_hero.CurrentShield > 0f) ShowIdleDome();

            if (!IsServer) return;
            _hero.OnShieldAbsorbed += HandleShieldAbsorbed;
            IronworksKit.OnHealWave += HandleHealWave;
            IronworksKit.OnAllyHealed += HandleAllyHealed;
            IronworksDeployment.DeploymentPickedUp += HandlePickedUp;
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
            _hero.OnShieldChanged -= OnShieldChanged;
            _hero.OnShieldAbsorbed -= HandleShieldAbsorbed;
            IronworksKit.OnHealWave -= HandleHealWave;
            IronworksKit.OnAllyHealed -= HandleAllyHealed;
            IronworksDeployment.DeploymentPickedUp -= HandlePickedUp;
            SetAura(false);
            ClearDome();
        }

        // ---------------- server ----------------

        private void Update()
        {
            if (!IsServer || !IsSpawned) return;
            _beamMode.Value = _kit.HasActiveDeployment && !_kit.InOverdrive;
        }

        private void HandleSlam(GameObject caster, Vector3 spot, Vector3 dir, GameObject primary, int stage)
        {
            if (caster != gameObject) return;
            NetworkObjectReference target = default;
            if (primary != null && primary.TryGetComponent(out NetworkObject no)) target = no;
            SlamRpc(spot, dir, target, (byte)stage);
        }

        private void HandleBeam(GameObject caster, Vector3 dir, float length, float[] hits)
        {
            if (caster == gameObject) BeamRpc(dir, length, hits);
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

        // A hit that eats the last of the Shield breaks the dome (an expiring Shield just fades it).
        private void HandleShieldAbsorbed(float absorbed)
        {
            if (_hero.CurrentShield <= 0.01f) ShieldBreakRpc();
        }

        private void HandleHealWave(GameObject caster, float amount)
        {
            if (caster != gameObject || Time.time - _lastWave < waveMinGap) return;
            _lastWave = Time.time;
            HealWaveRpc();
        }

        private void HandleAllyHealed(GameObject caster, BaseHero ally)
        {
            if (caster != gameObject || ally == null || !ally.TryGetComponent(out NetworkObject no)) return;
            if (_lastHeal.TryGetValue(no.NetworkObjectId, out float last) && Time.time - last < healMinGap) return;
            _lastHeal[no.NetworkObjectId] = Time.time;
            AllyHealRpc(no);
        }

        private void HandlePickedUp(IronworksKit kit, Vector3 position)
        {
            if (kit == _kit) PickupRpc();
        }

        // ---------------- clients ----------------

        [Rpc(SendTo.Everyone)]
        private void ShieldBreakRpc()
        {
            if (_dome == null && _formRoutine == null) return;
            ClearDome();
            PixelFxSprite fx = PixelFxSprite.Spawn(shieldBreakFx, VfxBodies.Lift(Feet(), lift), Vector3.zero);
            VfxBodies.SetOrder(fx, 103);
        }

        [Rpc(SendTo.Everyone, Delivery = RpcDelivery.Unreliable)]
        private void HealWaveRpc()
        {
            PixelFxSprite wave = PixelFxSprite.Spawn(healWaveFx, VfxBodies.Lift(Feet(), lift), Vector3.zero);
            VfxBodies.LiftClear(wave);
            VfxBodies.SetOrder(wave, 55);
        }

        [Rpc(SendTo.Everyone, Delivery = RpcDelivery.Unreliable)]
        private void AllyHealRpc(NetworkObjectReference ally)
        {
            if (healReceivedFx == null || !ally.TryGet(out NetworkObject no)) return;
            Vector3 feet = VfxBodies.Feet(VfxBodies.BodyOf(no.gameObject), no.transform);
            PixelFxSprite fx = PixelFxSprite.Spawn(healReceivedFx, VfxBodies.Lift(feet, lift), Vector3.zero);
            if (fx == null) return;
            VfxBodies.SetOrder(fx, 103);
            fx.transform.SetParent(no.transform, true);
        }

        [Rpc(SendTo.Everyone)]
        private void PickupRpc()
        {
            PixelFxSprite fx = PixelFxSprite.Spawn(pickupFx, HandsPoint(), Vector3.zero);
            if (fx == null) return;
            VfxBodies.SetOrder(fx, 105);
            fx.transform.SetParent(transform, true);
        }

        // ---------------- shield dome ----------------

        private void OnShieldChanged(float current)
        {
            bool has = current > 0.01f;
            if (has && _dome == null && _formRoutine == null) _formRoutine = StartCoroutine(FormThenIdle());
            else if (!has) ClearDome();
        }

        private IEnumerator FormThenIdle()
        {
            _dome = PixelFxSprite.Spawn(shieldFormFx, VfxBodies.Lift(Feet(), lift), Vector3.zero);
            VfxBodies.SetOrder(_dome, 103);
            yield return new WaitForSeconds(shieldFormDuration);
            _formRoutine = null;
            if (_hero.CurrentShield > 0.01f) ShowIdleDome();
        }

        private void ShowIdleDome()
        {
            if (_dome != null) Destroy(_dome.gameObject);
            _dome = Instantiate(shieldIdleFx, VfxBodies.Lift(Feet(), lift), Quaternion.identity);
            VfxBodies.SetOrder(_dome, 103);
        }

        private void ClearDome()
        {
            if (_formRoutine != null) { StopCoroutine(_formRoutine); _formRoutine = null; }
            if (_dome != null) { Destroy(_dome.gameObject); _dome = null; }
        }

        [Rpc(SendTo.Everyone)]
        private void SlamRpc(Vector3 spot, Vector3 dir, NetworkObjectReference primary, byte stage)
        {
            PixelFxSprite splash = stage >= 3 && slamStage3Fx != null ? slamStage3Fx
                : stage == 2 && slamStage2Fx != null ? slamStage2Fx : slamImpactFx;
            Vector3 ground = new Vector3(spot.x, Feet().y, spot.z);
            PixelFxSprite crack = PixelFxSprite.Spawn(splash, VfxBodies.Lift(ground, lift), Vector3.zero);
            VfxBodies.LiftClear(crack);
            VfxBodies.SetOrder(crack, 60);

            if (slamHitSparkFx != null && primary.TryGet(out NetworkObject no))
            {
                var body = VfxBodies.BodyOf(no.gameObject);
                VfxBodies.SetOrder(PixelFxSprite.Spawn(slamHitSparkFx, VfxBodies.Lift(VfxBodies.Centre(body, no.transform), lift), dir), 103);
            }
        }

        [Rpc(SendTo.Everyone, Delivery = RpcDelivery.Unreliable)]
        private void BeamRpc(Vector3 dir, float length, float[] hits)
        {
            Vector3 hand = HandsPoint() + dir * muzzleForward;
            Vector3 end = hand + dir * Mathf.Max(0f, length - muzzleForward);

            VfxBodies.SetOrder(PixelFxSprite.Spawn(beamMuzzleFx, hand, dir), 104);

            if (beamBodyFx != null)
            {
                PixelFxSprite body = Instantiate(beamBodyFx, hand, Quaternion.identity);
                VfxBodies.StretchTiled(body, end - hand);
                VfxBodies.SetOrder(body, 101);
                Destroy(body.gameObject, beamLifetime);
            }

            // The beam passes through the whole line: one push-wave on every enemy it hit.
            if (hits == null) return;
            foreach (float at in hits)
                VfxBodies.SetOrder(PixelFxSprite.Spawn(beamImpactFx, hand + dir * Mathf.Max(0f, at - muzzleForward), dir), 104);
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
            if (_dome != null) _dome.transform.position = VfxBodies.Lift(Feet(), lift);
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
