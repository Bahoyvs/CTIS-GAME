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
        [Tooltip("More than 1: the art is drawn in this many directions instead of being turned, so its pixels stay " +
                 "square. Frames hold every direction's animation one after another, clockwise from pointing right.")]
        [Min(1)] [SerializeField] private int angles = 1;

        private SpriteRenderer _renderer;
        private Transform _cam;
        private float _time;
        private float _screenAngle;
        private bool _done;
        private int _angle;       // which pre-drawn direction, when there are several
        private float _speed = 1f;
        private float _delay;
        private float _below = -1f;

        private int FramesPerAngle => frames.Length / Mathf.Max(1, angles);

        public bool IsDone => _done;

        /// <summary>How far the art reaches below its pivot, over all frames, unscaled.</summary>
        public float Below
        {
            get
            {
                if (_below < 0f)
                {
                    _below = 0f;
                    if (frames != null) foreach (Sprite s in frames) if (s != null) _below = Mathf.Max(_below, -s.bounds.min.y);
                }
                return _below;
            }
        }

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

        /// <summary>Play faster or slower so that one run through the frames takes this long.</summary>
        public void SetDuration(float seconds)
        {
            if (frames != null && frames.Length > 0 && seconds > 0f) _speed = FramesPerAngle / fps / seconds;
        }

        /// <summary>Stay invisible this long before the first frame.</summary>
        public void Delay(float seconds)
        {
            if (seconds <= 0f) return;
            _delay = seconds;
            _renderer.enabled = false;
        }

        /// <summary>Jump ahead in the animation, so several copies of a loop don't move in step.</summary>
        public void Skip(float seconds) => _time += seconds;

        /// <summary>Point the effect along a world direction (the XZ plane is enough).</summary>
        public void SetDirection(Vector3 worldDirection)
        {
            Transform cam = CameraTransform();
            if (cam == null || worldDirection.sqrMagnitude < 1e-6f) return;
            float x = Vector3.Dot(worldDirection, cam.right);
            float y = Vector3.Dot(worldDirection, cam.up);
            _screenAngle = Mathf.Atan2(y, x) * Mathf.Rad2Deg;
            if (angles > 1 && frames != null && frames.Length > 0)
            {
                int angle = (Mathf.RoundToInt(-_screenAngle * angles / 360f) % angles + angles) % angles;
                _screenAngle = 0f;
                if (angle == _angle) return;
                _angle = angle;
                if (!_done) _renderer.sprite = frames[_angle * FramesPerAngle + FrameIndex()];
                return;
            }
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
            fx.Orient(); // now, not in its first LateUpdate: spawned from another LateUpdate it would show one skewed frame
            return fx;
        }

        private int FrameIndex()
        {
            int index = Mathf.FloorToInt(_time * fps);
            return loop ? index % FramesPerAngle : Mathf.Min(index, FramesPerAngle - 1);
        }

        private void Update()
        {
            if (_done || frames == null || frames.Length == 0) return;

            if (_delay > 0f)
            {
                _delay -= Time.deltaTime;
                if (_delay > 1e-4f) return;
                _delay = 0f;
                _renderer.enabled = true;
                return;
            }

            _time += Time.deltaTime * _speed;
            if (!loop && Mathf.FloorToInt(_time * fps) >= FramesPerAngle)
            {
                _done = true;
                if (destroyOnEnd) Destroy(gameObject);
                else _renderer.sprite = null;
                return;
            }
            _renderer.sprite = frames[_angle * FramesPerAngle + FrameIndex()];
        }

        private void LateUpdate() => Orient();

        private void Orient()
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
