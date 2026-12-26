using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// K07: the area around the cursor that Kerem's Seize grabs. A thin, faint double ring on the floor with 4 turning
    /// diamond notches and ticks pulsing inward. Drawn into a texture at the real radius, so it can change (upgrades) and
    /// the lines still stay one pixel wide. Same drawing as Tools/KeremArt/fx/seize-area.js.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class KeremSeizeArea : MonoBehaviour
    {
        private const float PixelsPerUnit = 64f;
        private const int Frames = 36;
        private const float Fps = 30f;

        [SerializeField] private Color32 ring = new(0x36, 0xD8, 0xD0, 0xFF);
        [SerializeField] private Color32 inner = new(0x14, 0xA7, 0xB5, 0xFF);
        [SerializeField] private Color32 notch = new(0x8F, 0xF5, 0xE6, 0xFF);
        [Range(0f, 1f)] [SerializeField] private float opacity = 1f;
        [SerializeField] private float fadeSeconds = 0.1f;
        [SerializeField] private int sortingOrder = -1;

        private SpriteRenderer _renderer;
        private Texture2D _texture;
        private Color32[] _pixels;
        private int _r, _w, _h, _frame = -1;
        private float _alpha, _time;
        private bool _shown;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _renderer.sortingOrder = sortingOrder;
            _renderer.enabled = false;
        }

        private void OnDestroy() => Release();

        /// <summary>Call every frame: centre on the floor and radius in world units.</summary>
        public void Show(bool show, Vector3 centre, float radius)
        {
            _shown = show;
            if (!show) return;
            int r = Mathf.Max(24, Mathf.RoundToInt(radius * PixelsPerUnit));
            if (r != _r) Resize(r);
            // Towards the camera, so its lower half isn't under the floor.
            transform.position = VfxBodies.Lift(centre, _h / PixelsPerUnit * 0.5f + 0.1f);
            if (Camera.main != null) transform.rotation = Camera.main.transform.rotation;
        }

        private void LateUpdate()
        {
            _alpha = Mathf.MoveTowards(_alpha, _shown ? 1f : 0f, Time.deltaTime / Mathf.Max(0.01f, fadeSeconds));
            _renderer.enabled = _alpha > 0f && _texture != null;
            if (!_renderer.enabled) return;
            _renderer.color = new Color(1f, 1f, 1f, _alpha * opacity);
            _time += Time.deltaTime;
            int frame = Mathf.FloorToInt(_time * Fps) % Frames;
            if (frame != _frame) Draw(_frame = frame);
        }

        private void Resize(int r)
        {
            Release();
            _r = r;
            _w = r * 2 + 17;
            _h = r / 2 * 2 + 13;
            _pixels = new Color32[_w * _h];
            _texture = new Texture2D(_w, _h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            _renderer.sprite = Sprite.Create(_texture, new Rect(0, 0, _w, _h), new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
            _frame = -1;
        }

        private void Release()
        {
            if (_texture == null) return;
            Destroy(_renderer.sprite);
            Destroy(_texture);
            _texture = null;
        }

        private void Draw(int frame)
        {
            System.Array.Clear(_pixels, 0, _pixels.Length);
            const float tau = Mathf.PI * 2f;
            float u = frame / (float)Frames, turn = u * tau / 4f;

            int steps = _r * 8;
            for (int i = 0; i < steps; i++)
            {
                float v = i / (float)steps, x = Mathf.Cos(v * tau), y = Mathf.Sin(v * tau);
                Put(x * _r, y * _r / 2f, ring, 0.5f);
                float gap = Mathf.Repeat(v * 4f - turn / tau * 4f, 1f);
                if (gap >= 0.1f && gap <= 0.9f) Put(x * (_r - 6), y * (_r - 6) / 2f, inner, 0.38f);
            }

            int ticks = Mathf.Max(8, Mathf.RoundToInt(_r / 8f));
            for (int i = 0; i < ticks; i++)
            {
                float a = (i + 0.5f) / ticks * tau, q = Mathf.Repeat(u * 2f + i % 2 * 0.5f, 1f), r = _r - 10 - q * 9f;
                for (int k = 0; k <= 12; k++)
                {
                    float at = r - k / 12f * 5f * (1f - q * 0.6f);
                    Put(Mathf.Cos(a) * at, Mathf.Sin(a) * at / 2f, inner, 0.4f * Mathf.Sin(q * Mathf.PI));
                }
            }

            for (int k = 0; k < 4; k++)
            {
                float a = turn + k * tau / 4f;
                int cx = Mathf.RoundToInt(Mathf.Cos(a) * (_r - 3)), cy = Mathf.RoundToInt(Mathf.Sin(a) * (_r - 3) / 2f);
                for (int j = -3; j <= 3; j++)
                    for (int i = -6; i <= 6; i++)
                    {
                        float d = Mathf.Abs(i) / 2f + Mathf.Abs(j);
                        if (d <= 3f) Put(cx + i, cy + j, d > 2f ? notch : inner, d > 2f ? 0.75f : 0.45f);
                    }
            }

            _texture.SetPixels32(_pixels);
            _texture.Apply(false);
        }

        private void Put(float x, float y, Color32 c, float alpha)
        {
            int px = Mathf.RoundToInt(x) + _w / 2, py = _h / 2 - Mathf.RoundToInt(y);
            if (px < 0 || py < 0 || px >= _w || py >= _h) return;
            c.a = (byte)(alpha * 255f);
            _pixels[py * _w + px] = c;
        }
    }
}
