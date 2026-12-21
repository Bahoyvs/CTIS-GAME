using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Keeps a pixel effect on a moving unit's feet and points it along the unit's movement, hiding it
    /// while the unit stands still (a speed trail). Cosmetic; put it on the effect, set <see cref="target"/>.
    /// </summary>
    [RequireComponent(typeof(PixelFxSprite))]
    public class PixelFxFollowFeet : MonoBehaviour
    {
        public Transform target;
        public float lift = 0.03f;
        [Tooltip("Below this speed (units/s) the effect is hidden.")]
        public float minSpeed = 0.4f;

        private PixelFxSprite _fx;
        private SpriteRenderer _renderer;
        private SpriteRenderer _body;
        private Vector3 _last;

        private void Awake()
        {
            _fx = GetComponent<PixelFxSprite>();
            _renderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            if (target == null) return;
            _body = VfxBodies.BodyOf(target.gameObject);
            _last = target.position;
        }

        private void LateUpdate()
        {
            if (target == null) { Destroy(gameObject); return; }
            Vector3 v = target.position - _last;
            v.y = 0f;
            float speed = Time.deltaTime > 0f ? v.magnitude / Time.deltaTime : 0f;
            _last = target.position;
            transform.position = VfxBodies.Lift(VfxBodies.Feet(_body, target), lift);
            bool moving = speed >= minSpeed;
            _renderer.enabled = moving;
            if (moving) _fx.SetDirection(v);
        }
    }
}
