using System.Collections;
using CBuilding.Abilities;
using CBuilding.Abilities.Delivery;
using CBuilding.Core;
using CBuilding.Heroes;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Kerem's ultimate, Singularity, on every client (art in Art/Sprites/VFX/Kerem/Singularity). Follows
    /// KeremUltimateController's events and its replicated mode and bar:
    ///   - the leap: take-off (K32), a target where he lands (K31), the ribbon of fire behind him (K34), a hop of his sprite;
    ///   - Ultimate Mode: the landing (K36), the change (K37), his aura (K38), its end (K44);
    ///   - the bar: for the player himself, a heartbeat when it is full (K41); the breath before the explosion (K42) and the nova (K43).
    /// The burning ground is <see cref="KeremBurnZone"/>, burning enemies are <see cref="KeremIgniteVfx"/>. Cosmetic only.
    /// </summary>
    [DefaultExecutionOrder(5)]
    [RequireComponent(typeof(KeremUltimateController), typeof(KeremVfx), typeof(KeremStamps))]
    public class KeremUltimateVfx : MonoBehaviour
    {
        [Header("Leap")]
        [SerializeField] private PixelFxSprite targetFx;
        [SerializeField] private PixelFxSprite takeoffFx;
        [SerializeField] private KeremGroundFx streakFx;
        [Tooltip("How high his sprite goes, in world units.")]
        [SerializeField] private float hopHeight = 1.1f;

        [Header("Landing and Ultimate Mode")]
        [SerializeField] private PixelFxSprite impactGroundFx;
        [SerializeField] private PixelFxSprite impactFrontFx;
        [SerializeField] private KeremGroundFx shockFx;
        [SerializeField] private PixelFxSprite ascendFx;
        [Tooltip("The change starts this long after he lands, when the flash is gone.")]
        [SerializeField] private float ascendDelay = 0.2f;
        [SerializeField] private PixelFxSprite auraBackFx;
        [SerializeField] private PixelFxSprite auraFrontFx;
        [SerializeField] private PixelFxSprite endFx;

        [Header("The bar")]
        [SerializeField] private PixelFxSprite readyFx;
        [SerializeField] private PixelFxSprite readyGlintFx;
        [SerializeField] private PixelFxSprite gatherGroundFx;
        [SerializeField] private PixelFxSprite gatherFrontFx;
        [SerializeField] private PixelFxSprite novaGroundFx;
        [SerializeField] private PixelFxSprite novaFrontFx;

        [Header("Screen shake")]
        [SerializeField] private float landShake = 0.5f;
        [SerializeField] private float novaShake = 1f;
        [Tooltip("Only cameras within this distance shake.")]
        [SerializeField] private float shakeDistance = 18f;

        private const float AscendSeconds = 24f / 30f;

        private KeremUltimateController _ult;
        private HeroController _hero;
        private AbilityController _abilities;
        private KeremVfx _kerem;
        private SpriteRenderer _body;
        private PixelFxSprite _target, _back, _front, _ready, _glint;
        private KeremGroundFx _streak;
        private Vector3 _from, _to, _bodyRest;
        private Vector3? _trace;
        private float _leapStart, _leapSeconds, _auraAt, _quietUntil;
        private bool _flying, _inMode;

        private void Awake()
        {
            _ult = GetComponent<KeremUltimateController>();
            _hero = GetComponent<HeroController>();
            _abilities = GetComponent<AbilityController>();
            _kerem = GetComponent<KeremVfx>();
            _body = VfxBodies.BodyOf(gameObject);
            if (_body != null) _bodyRest = _body.transform.localPosition;
        }

        private void OnEnable()
        {
            _ult.OnLeap += Leap;
            _ult.OnGather += Gather;
            _ult.OnExploded += Nova;
        }

        private void OnDisable()
        {
            _ult.OnLeap -= Leap;
            _ult.OnGather -= Gather;
            _ult.OnExploded -= Nova;
            EndLeap();
            Remove(ref _back); Remove(ref _front); Remove(ref _ready); Remove(ref _glint);
            _inMode = false;
        }

        // ---- the leap ----

        private void Leap(Vector3 from, Vector3 to, float seconds)
        {
            Vector3 feet = _kerem.OnFloor(from);
            EndLeap();
            _from = from; _to = to; _leapStart = Time.time; _leapSeconds = Mathf.Max(0.05f, seconds);
            _flying = true;
            _trace = null;

            PixelFxSprite go = PixelFxSprite.Spawn(takeoffFx, feet, Vector3.zero);
            VfxBodies.SetOrder(go, 103);
            VfxBodies.LiftClear(go);
            _target = PixelFxSprite.Spawn(targetFx, _kerem.OnFloor(to), Vector3.zero);
            VfxBodies.SetOrder(_target, -1);
            VfxBodies.LiftClear(_target);
            Vector3 way = to - from;
            way.y = 0f;
            if (way.magnitude > 0.5f) _streak = KeremGroundFx.PlayStreak(streakFx, feet, feet + way, hopHeight);
        }

        private void Fly()
        {
            float u = Mathf.Clamp01((Time.time - _leapStart) / _leapSeconds);
            if (_body != null) _body.transform.position = transform.TransformPoint(_bodyRest) + Vector3.up * (4f * hopHeight * u * (1f - u));
            // the ribbon and the fire on the floor follow where he really is: a wall may stop him early
            Vector3 way = _to - _from;
            way.y = 0f;
            if (way.sqrMagnitude > 0.01f && _streak != null) _streak.SetHead(Vector3.Dot(transform.position - _from, way) / way.sqrMagnitude);
            _kerem.Stamps.Along(KeremStamps.Kind.Medium, ref _trace, _kerem.OnFloor(transform.position), 1f);
            if (Time.time - _leapStart > _leapSeconds + 1f) EndLeap(); // the mode never came: he died in the air
        }

        private void EndLeap()
        {
            if (_flying && _body != null) _body.transform.localPosition = _bodyRest;
            _flying = false;
            _streak = null; // it burns out by itself
            Remove(ref _target);
        }

        private void Land()
        {
            EndLeap();
            Vector3 feet = _kerem.OnFloor(transform.position);
            OnGround(impactGroundFx, feet);
            InFront(impactFrontFx, feet, 104);
            var data = _abilities.GetAssignedData(AbilitySlot.Ultimate) as KeremUltimateDataSO;
            KeremGroundFx.PlayRound(shockFx, feet, Radius(data != null ? data.landingPushAbility : null));
            Shake(landShake);
            StartCoroutine(Ascend());
        }

        private IEnumerator Ascend()
        {
            _auraAt = Time.time + ascendDelay + AscendSeconds;
            yield return new WaitForSeconds(ascendDelay);
            if (_inMode && _hero.IsAlive) OnBody(ascendFx, 104);
        }

        // ---- the mode and the bar ----

        private void LateUpdate()
        {
            if (!_ult.IsSpawned) return;
            bool mode = _ult.NetInMode.Value;
            if (mode != _inMode)
            {
                _inMode = mode;
                if (mode)
                {
                    if (_flying) Land(); // otherwise we joined while it was already running
                }
                else if (_hero.IsAlive) OnBody(endFx, 104);
            }
            if (_flying) Fly();

            bool alive = _hero.IsAlive;
            bool aura = mode && alive && Time.time >= _auraAt;
            if (aura && _back == null)
            {
                _back = OnBody(auraBackFx, (_body != null ? _body.sortingOrder : 0) - 1);
                _front = OnBody(auraFrontFx, (_body != null ? _body.sortingOrder : 0) + 1);
            }
            else if (!aura) { Remove(ref _back); Remove(ref _front); }

            bool ready = aura && _ult.IsOwner && _ult.NetBar.Value >= 1f && Time.time >= _quietUntil;
            if (ready && _ready == null)
            {
                _ready = OnGround(readyFx, _kerem.OnFloor(transform.position));
                _glint = InFront(readyGlintFx, _kerem.OnFloor(transform.position), 105);
            }
            else if (!ready) { Remove(ref _ready); Remove(ref _glint); }
            if (_ready != null)
            {
                _ready.transform.position = _kerem.OnFloor(transform.position);
                VfxBodies.LiftClear(_ready);
            }
            if (_glint != null && _body != null)
            {
                VfxBodies.DrawnExtent(_body, out _, out float top);
                _glint.transform.position = VfxBodies.Lift(_body.transform.position + _body.transform.up * (top + 0.42f), 0.9f);
            }
        }

        private void Gather(float seconds)
        {
            _quietUntil = Time.time + seconds + 0.3f;
            foreach (PixelFxSprite fx in new[] { OnBody(gatherGroundFx, -1), OnBody(gatherFrontFx, 105) })
                if (fx != null) fx.SetDuration(seconds);
        }

        private void Nova(Vector3 at)
        {
            Vector3 feet = _kerem.OnFloor(at);
            OnGround(novaGroundFx, feet);
            InFront(novaFrontFx, feet, 106);
            var data = _abilities.GetAssignedData(AbilitySlot.Ultimate) as KeremUltimateDataSO;
            KeremGroundFx.PlayRound(shockFx, feet, Radius(data != null ? data.explosionAbility : null));
            Shake(novaShake);
        }

        // ---- helpers ----

        private static float Radius(ComposedAbilitySO ability) => ability != null && ability.delivery is AreaDeliverySO area ? area.radius : 0f;

        private void Shake(float intensity)
        {
            if (GameFeelManager.Instance == null || Camera.main == null || intensity <= 0f) return;
            Vector3 d = Camera.main.transform.position - transform.position;
            d.y = 0f;
            if (d.magnitude <= shakeDistance) GameFeelManager.Instance.RequestScreenShake(intensity);
        }

        /// <summary>Drawn round the middle of his body, and moving with it.</summary>
        private PixelFxSprite OnBody(PixelFxSprite prefab, int order)
        {
            if (_body == null) return null;
            VfxBodies.DrawnExtent(_body, out float bottom, out float top);
            PixelFxSprite fx = PixelFxSprite.Spawn(prefab, _body.transform.position + _body.transform.up * ((bottom + top) * 0.5f), Vector3.zero);
            if (fx == null) return null;
            VfxBodies.SetOrder(fx, order);
            VfxBodies.LiftClear(fx);
            fx.transform.SetParent(transform, true);
            return fx;
        }

        private static PixelFxSprite OnGround(PixelFxSprite prefab, Vector3 feet) => InFront(prefab, feet, -1);

        private static PixelFxSprite InFront(PixelFxSprite prefab, Vector3 feet, int order)
        {
            PixelFxSprite fx = PixelFxSprite.Spawn(prefab, feet, Vector3.zero);
            VfxBodies.SetOrder(fx, order);
            VfxBodies.LiftClear(fx);
            return fx;
        }

        private static void Remove(ref PixelFxSprite fx)
        {
            if (fx != null) Destroy(fx.gameObject);
            fx = null;
        }
    }
}
