using CBuilding.Heroes;
using CBuilding.Utilities;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Kerem's visuals (art in Art/Sprites/VFX/Kerem, drawn by Tools/KeremArt). All cosmetic, on every client.
    ///   - Primary, Show Your Weakness: a snap of light at his casting hand for each volley (K01).
    /// Effects are authored facing east; <see cref="PixelFxSprite.SetDirection"/> aims them.
    /// </summary>
    [RequireComponent(typeof(HeroController))]
    public class KeremVfx : MonoBehaviour
    {
        [Header("Primary - Show Your Weakness")]
        [SerializeField] private PixelFxSprite castFlickFx;

        [Header("Casting hand, in sprite pixels from the sprite's centre")]
        [SerializeField] private Vector2 handSouth = new(-14f, -16f);
        [Tooltip("Facing right; mirrored when he faces left.")]
        [SerializeField] private Vector2 handSide = new(8f, -17f);
        [SerializeField] private Vector2 handNorth = new(17f, -16f);

        [Header("Placement")]
        [Tooltip("Pulled this far towards the camera (invisible on screen: orthographic) so the floor doesn't cut the art.")]
        [SerializeField] private float lift = 0.6f;

        private HeroController _hero;
        private IsometricSprite8Dir _facing;
        private SpriteRenderer _body;

        private void Awake()
        {
            _hero = GetComponent<HeroController>();
            _facing = GetComponentInChildren<IsometricSprite8Dir>();
            _body = VfxBodies.BodyOf(gameObject);
        }

        private void OnEnable() => _hero.OnAttackSwing += PlayCastFlick;
        private void OnDisable() => _hero.OnAttackSwing -= PlayCastFlick;

        private void PlayCastFlick(Vector3 direction)
        {
            PixelFxSprite fx = PixelFxSprite.Spawn(castFlickFx, VfxBodies.Lift(HandPoint(), lift), direction);
            if (fx == null) return;
            // Casting away from the camera, his hand is on the far side of his body.
            bool behind = _facing != null && _facing.CurrentDirection == FacingDirection8.N && _body != null;
            VfxBodies.SetOrder(fx, behind ? _body.sortingOrder - 1 : 104);
            fx.transform.SetParent(transform, true); // stays on the hand if he is running
        }

        /// <summary>Where his casting hand is drawn on the current facing.</summary>
        private Vector3 HandPoint()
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
