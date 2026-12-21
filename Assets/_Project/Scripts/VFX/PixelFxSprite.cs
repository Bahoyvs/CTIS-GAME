using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Plays a pixel art effect exported from pixelfx (a sprite sheet sliced into frames) on a
    /// SpriteRenderer, billboarded to the isometric camera. Sprites are authored pointing +X
    /// (east), like WeaponVisualController's; SetDirection turns a world-space direction into
    /// the matching on-screen angle, so a bolt flying north-east is drawn pointing north-east
    /// on screen. Client-side visual only: never touches gameplay or the network.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class PixelFxSprite : MonoBehaviour
    {
        [Tooltip("The frames, in order. One-shots end on their last drawn frame.")]
        [SerializeField] private Sprite[] frames;
        [SerializeField] private float fps = 24f;
        [SerializeField] private bool loop;
        [Tooltip("One-shots only: destroy the GameObject when the last frame has played.")]
        [SerializeField] private bool destroyOnEnd = true;
        [Tooltip("Face the camera fully (tilt included), so the pixel grid stays square on screen.")]
        [SerializeField] private bool faceCamera = true;
        [Tooltip("For art with a face or an up side (a skull): instead of turning upside down when it flies left, " +
                 "mirror the sprite and only tilt it, up to Max Tilt degrees.")]
        [SerializeField] private bool keepUpright;
        [Range(0f, 90f)] [SerializeField] private float maxTilt = 35f;

        private SpriteRenderer _renderer;
        private Transform _cam;
        private float _time;
        private float _screenAngle;
        private bool _done;

        public bool IsDone => _done;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
        }

        private void OnEnable()
        {
            _time = 0f;
            _done = false;
            if (frames != null && frames.Length > 0) _renderer.sprite = frames[0];
        }

        /// <summary>Point the effect along a world direction (the XZ plane is enough).</summary>
        public void SetDirection(Vector3 worldDirection)
        {
            Transform cam = CameraTransform();
            if (cam == null || worldDirection.sqrMagnitude < 1e-6f) return;
            float x = Vector3.Dot(worldDirection, cam.right);
            float y = Vector3.Dot(worldDirection, cam.up);
            _screenAngle = Mathf.Atan2(y, x) * Mathf.Rad2Deg;
            if (keepUpright)
            {
                bool left = x < 0f;
                _renderer.flipX = left;
                float a = left ? Mathf.DeltaAngle(180f, _screenAngle) : _screenAngle;
                a = Mathf.Clamp(a, -maxTilt, maxTilt);
                _screenAngle = a; // a mirrored sprite already points left; tilt it the same way
            }
        }

        /// <summary>Spawn an effect prefab at a point, pointing along a world direction.</summary>
        public static PixelFxSprite Spawn(PixelFxSprite prefab, Vector3 position, Vector3 worldDirection)
        {
            if (prefab == null) return null;
            PixelFxSprite fx = Instantiate(prefab, position, Quaternion.identity);
            fx.SetDirection(worldDirection);
            return fx;
        }

        private void Update()
        {
            if (_done || frames == null || frames.Length == 0) return;

            _time += Time.deltaTime;
            int index = Mathf.FloorToInt(_time * fps);
            if (loop)
            {
                index %= frames.Length;
            }
            else if (index >= frames.Length)
            {
                _done = true;
                if (destroyOnEnd) Destroy(gameObject);
                else _renderer.sprite = null;
                return;
            }
            _renderer.sprite = frames[index];
        }

        private void LateUpdate()
        {
            Transform cam = CameraTransform();
            if (cam == null) return;
            Quaternion facing = faceCamera ? cam.rotation : Quaternion.Euler(0f, cam.eulerAngles.y, 0f);
            transform.rotation = facing * Quaternion.Euler(0f, 0f, _screenAngle);
        }

        private Transform CameraTransform()
        {
            if (_cam == null && Camera.main != null) _cam = Camera.main.transform;
            return _cam;
        }
    }
}
