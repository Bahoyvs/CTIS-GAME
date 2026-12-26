using CBuilding.Heroes;
using CBuilding.Utilities;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Kerem's own visuals, at his casting hand (art in Art/Sprites/VFX/Kerem, drawn by Tools/KeremArt). All cosmetic, on
    /// every client. The primary, Show Your Weakness:
    ///   - a snap of light for each volley (K01);
    ///   - power gathering while a press turns into a hold (K06);
    ///   - for the player himself, the area around the cursor that Seize grabs (K07).
    /// Skill 1, Arcane: the orb swelling at his hands and the recoil when it goes (K22).
    /// The seal under marked enemies is <see cref="KeremSigilVfx"/>, seized enemies are <see cref="KeremSeizeVfx"/> and the
    /// bolts are on their own prefab (PF_Kerem_Shard).
    /// </summary>
    [RequireComponent(typeof(HeroController), typeof(KeremBasicAttackController))]
    public class KeremVfx : MonoBehaviour
    {
        [Header("Primary - Show Your Weakness")]
        [SerializeField] private PixelFxSprite castFlickFx;
        [SerializeField] private PixelFxSprite seizeChargeFx;
        [SerializeField] private KeremSeizeArea seizeAreaFx;

        [Header("Skill 1 - Arcane")]
        [SerializeField] private PixelFxSprite arcaneCastFx;

        [Header("Casting hand, in sprite pixels from the sprite's centre")]
        [SerializeField] private Vector2 handSouth = new(-14f, -16f);
        [Tooltip("Facing right; mirrored when he faces left.")]
        [SerializeField] private Vector2 handSide = new(8f, -17f);
        [SerializeField] private Vector2 handNorth = new(17f, -16f);

        [Header("Placement")]
        [Tooltip("Pulled this far towards the camera (invisible on screen: orthographic) so the floor doesn't cut the art.")]
        [SerializeField] private float lift = 0.6f;

        private HeroController _hero;
        private KeremBasicAttackController _attack;
        private IsometricSprite8Dir _facing;
        private SpriteRenderer _body;
        private PixelFxSprite _charge;
        private KeremSeizeArea _area;
        private KeremUltimateController _ultimate;
        private Vector3 _toFeet;
        private bool _measured;

        /// <summary>His trails: smoke and burning floor.</summary>
        public KeremStamps Stamps { get; private set; }

        /// <summary>Ultimate Mode: his bolts, orb, thread and explosions burn (K39, K40).</summary>
        public bool InUltimateMode => _ultimate != null && _ultimate.IsSpawned && _ultimate.NetInMode.Value;

        /// <summary>The floor, as drawn, under a point at his height (his position is in the middle of his body).</summary>
        public Vector3 OnFloor(Vector3 point) => new Vector3(point.x, transform.position.y, point.z) + _toFeet;

        private void Awake()
        {
            _hero = GetComponent<HeroController>();
            _attack = GetComponent<KeremBasicAttackController>();
            _facing = GetComponentInChildren<IsometricSprite8Dir>();
            _body = VfxBodies.BodyOf(gameObject);
            _ultimate = GetComponent<KeremUltimateController>();
            Stamps = GetComponent<KeremStamps>();
        }

        private void OnEnable()
        {
            _hero.OnAttackSwing += PlayCastFlick;
            _attack.OnChargeBegan += PlayCharge;
        }

        private void OnDisable()
        {
            _hero.OnAttackSwing -= PlayCastFlick;
            _attack.OnChargeBegan -= PlayCharge;
            if (_area != null) Destroy(_area.gameObject);
        }

        private void PlayCastFlick(Vector3 direction) => SpawnAtHand(castFlickFx, direction);

        /// <summary>His orb spawned (called by the orb, on every client).</summary>
        public void PlayArcaneCast(Vector3 direction) => SpawnAtHand(arcaneCastFx, direction);

        private void PlayCharge(float seconds)
        {
            if (_charge != null) Destroy(_charge.gameObject);
            _charge = SpawnAtHand(seizeChargeFx, Vector3.zero);
            if (_charge != null) _charge.SetDuration(seconds);
        }

        private void LateUpdate()
        {
            if (!_measured) // once, standing: the sprite hops during his ultimate
            {
                _toFeet = VfxBodies.ToDrawnFeet(_body, transform);
                _measured = _toFeet != Vector3.zero;
            }
            if (!_attack.IsSpawned || !_attack.IsOwner) return;

            // Let go before the hold began: it was a tap after all.
            float held = _attack.LocalHoldTime;
            if (_charge != null && !_attack.IsCharging && held < 0f) Destroy(_charge.gameObject);

            // Once the hold begins the grabbed set is locked, so with nothing seized the ring has nothing left to say.
            bool show = _hero.IsAlive && (_attack.IsCharging || (held >= 0f && (held < 0.25f || _attack.GrabbedIds.Count > 0)));
            if (show && _area == null && seizeAreaFx != null) _area = Instantiate(seizeAreaFx);
            if (_area != null) _area.Show(show, _hero.AimPoint, _attack.GrabRadius);
        }

        private PixelFxSprite SpawnAtHand(PixelFxSprite prefab, Vector3 direction)
        {
            PixelFxSprite fx = PixelFxSprite.Spawn(prefab, VfxBodies.Lift(HandPoint(), lift), direction);
            if (fx == null) return null;
            VfxBodies.SetOrder(fx, HandIsBehind && _body != null ? _body.sortingOrder - 1 : 104);
            fx.transform.SetParent(transform, true); // stays on the hand if he is running
            return fx;
        }

        /// <summary>Casting away from the camera, his hand is on the far side of his body.</summary>
        public bool HandIsBehind => _facing != null && _facing.CurrentDirection == FacingDirection8.N;

        /// <summary>Where his casting hand is drawn on the current facing.</summary>
        public Vector3 HandPoint()
        {
            if (_body == null || _body.sprite == null) return transform.position;

            Vector2 px = handSide;
            switch (_facing != null ? _facing.CurrentDirection : FacingDirection8.S)
            {
                case FacingDirection8.N: px = handNorth; break;
                case FacingDirection8.S: px = handSouth; break;
                case FacingDirection8.SW:
                case FacingDirection8.W:
                case FacingDirection8.NW: px.x = -px.x; break;
            }

            Vector2 local = px / _body.sprite.pixelsPerUnit;
            return _body.transform.TransformPoint(local.x, local.y, 0f);
        }
    }
}
