using System;
using System.Collections.Generic;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// The four big effects of Kerem's Convergence that lie along his aim: the lane guide (K26), the pull (K27), the
    /// thread (K28) and the crystal wave of the push (K29). He can aim anywhere, so they are drawn into a texture at the
    /// real angle, line length and distance to the wall instead of being turned: pixels stay square and floor art stays
    /// flat on the floor. A port of Tools/KeremArt/fx/converge-*.js; change the drawing there first, then here.
    /// Also round Kerem himself, at the skills' real reach: Convergence's sweep of arcs and streams, and the ring that runs out
    /// to the edge of the ultimate's landing and explosion; and the ribbon of fire along his leap (K34), which follows him.
    /// Coordinates are pixels (64 = 1 unit): a = along the aim from the middle of the line, s = to its left, h = height.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class KeremGroundFx : MonoBehaviour
    {
        public enum Shape { Preview, Pull, Line, Push, Sweep, Shock, Streak }

        private const float PixelsPerUnit = 64f, Fps = 30f, Tau = Mathf.PI * 2f, Body = 48f;

        [SerializeField] private Shape shape;
        [SerializeField] private int sortingOrder = -1;
        [Range(0f, 1f)] [SerializeField] private float opacity = 1f;
        [Tooltip("The lane guide only: how fast it appears and goes.")]
        [SerializeField] private float fadeSeconds = 0.12f;
        [Tooltip("Kerem's ramp, dark to bright.")]
        [SerializeField] private Color32[] ramp =
        {
            new(0x07, 0x1B, 0x2E, 255), new(0x0B, 0x3F, 0x5C, 255), new(0x0E, 0x6E, 0x8C, 255), new(0x14, 0xA7, 0xB5, 255),
            new(0x36, 0xD8, 0xD0, 255), new(0x8F, 0xF5, 0xE6, 255), new(0xEF, 0xFF, 0xFC, 255),
        };

        private static readonly float[] Tall = { 34, 54, 66, 72, 72, 68, 60, 50, 39, 28, 18, 11, 6, 3 };

        private SpriteRenderer _renderer;
        private Texture2D _texture;
        private Color32[] _ink, _out;
        private readonly List<int> _touched = new(), _dirty = new();
        private readonly List<Vector3> _points = new();
        private int _w, _h, _cx, _cy, _frame = -1;
        private float _len, _travel = 56f, _stop = float.PositiveInfinity, _cos = 1f, _sin, _tiltFloor, _tiltHeight;
        private float _time, _speed = 1f, _alpha;
        private bool _shown;
        private float[] _passed; // the leap: the frame he passed each pixel of the way
        private int _head = -1;
        private float _hop, _headTime;

        private int Frames => shape switch { Shape.Preview => 24, Shape.Pull => 11, Shape.Line => 6, Shape.Sweep => 18, Shape.Shock => 13, Shape.Streak => int.MaxValue, _ => 14 };
        private bool AroundHim => shape is Shape.Sweep or Shape.Shock;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _renderer.sortingOrder = sortingOrder;
            _renderer.enabled = false;
        }

        private void OnDestroy()
        {
            if (_texture == null) return;
            Destroy(_renderer.sprite);
            Destroy(_texture);
        }

        /// <summary>Plays a one-shot over the line and destroys itself.</summary>
        /// <param name="middle">The middle of the line, on the floor.</param>
        /// <param name="length">The line's length in world units.</param>
        /// <param name="wall">World units from the middle to the first wall along the aim (infinity: none).</param>
        /// <param name="duration">Seconds for the whole effect; 0 = as drawn.</param>
        /// <param name="travel">The push only: world units the wave runs past the end of the line.</param>
        public static KeremGroundFx Play(KeremGroundFx prefab, Vector3 middle, Vector3 dir, float length, float wall, float duration = 0f, float travel = 0f)
        {
            if (prefab == null) return null;
            KeremGroundFx fx = Instantiate(prefab);
            if (duration > 0f) fx._speed = fx.Frames / Fps / duration;
            fx._alpha = 1f;
            fx._travel = travel * PixelsPerUnit;
            fx.Place(middle, dir, length, wall);
            fx.Redraw(0);
            return fx;
        }

        /// <summary>A one-shot round a point, as big as it really reaches.</summary>
        public static KeremGroundFx PlayRound(KeremGroundFx prefab, Vector3 centre, float radius, Vector3 dir = default)
            => radius <= 0f ? null : Play(prefab, centre, dir == default ? Vector3.right : dir, radius * 2f, float.PositiveInfinity);

        /// <summary>The ribbon of fire along a leap over the floor. It only burns as far as SetHead says he has come.</summary>
        public static KeremGroundFx PlayStreak(KeremGroundFx prefab, Vector3 from, Vector3 to, float hop)
        {
            if (prefab == null) return null;
            KeremGroundFx fx = Instantiate(prefab);
            fx._alpha = 1f;
            fx._hop = hop * PixelsPerUnit;
            fx.Place((from + to) * 0.5f, (to - from).normalized, (to - from).magnitude, float.PositiveInfinity);
            fx._passed = new float[Mathf.CeilToInt(fx._len) + 1];
            for (int i = 0; i < fx._passed.Length; i++) fx._passed[i] = float.PositiveInfinity;
            return fx;
        }

        /// <summary>The leap: how far he has come, 0..1 of the way.</summary>
        public void SetHead(float progress)
        {
            if (_passed == null) return;
            int to = Mathf.Min(_passed.Length - 1, Mathf.FloorToInt(progress * _len));
            if (to <= _head) return;
            float now = _time * Fps;
            for (int i = _head + 1; i <= to; i++) _passed[i] = Mathf.Lerp(_headTime, now, (i - _head) / (float)(to - _head));
            _head = to;
            _headTime = now;
        }

        /// <summary>The lane guide: call every frame.</summary>
        public void Show(bool show, Vector3 middle, Vector3 dir, float length, float wall)
        {
            _shown = show;
            if (show) Place(middle, dir, length, wall);
        }

        private void Place(Vector3 middle, Vector3 dir, float length, float wall)
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            Transform view = cam.transform;
            Vector3 right = Vector3.ProjectOnPlane(view.right, Vector3.up).normalized, away = Vector3.Cross(right, Vector3.up);
            float x = Vector3.Dot(dir, right), y = Vector3.Dot(dir, away), m = Mathf.Max(1e-4f, Mathf.Sqrt(x * x + y * y));
            float len = length * PixelsPerUnit, stop = wall * PixelsPerUnit;
            x /= m; y /= m;
            if (Mathf.Abs(x - _cos) + Mathf.Abs(y - _sin) > 0.002f || Mathf.Abs(stop - _stop) > 1f) _frame = -1; // aim moved: draw again
            _cos = x; _sin = y; _stop = stop;
            _tiltFloor = Mathf.Abs(Vector3.Dot(away, view.up));
            _tiltHeight = Mathf.Abs(view.up.y);
            if (_texture == null || !Mathf.Approximately(len, _len)) Resize(len);
            transform.SetPositionAndRotation(VfxBodies.Lift(middle, _h / PixelsPerUnit * 0.5f + 0.1f), view.rotation);
        }

        private void LateUpdate()
        {
            if (_texture == null) return;
            if (Camera.main != null) transform.rotation = Camera.main.transform.rotation;
            _time += Time.deltaTime * _speed;
            int frame = Mathf.FloorToInt(_time * Fps + 1e-4f);
            if (shape == Shape.Preview)
            {
                _alpha = Mathf.MoveTowards(_alpha, _shown ? 1f : 0f, Time.deltaTime / Mathf.Max(0.01f, fadeSeconds));
                _renderer.enabled = _alpha > 0f;
                if (!_renderer.enabled) return;
                frame %= Frames;
            }
            else if (frame >= Frames || (_passed != null && frame > _headTime + StreakLife + 2f))
            {
                Destroy(gameObject);
                return;
            }
            _renderer.color = new Color(1f, 1f, 1f, _alpha * opacity);
            if (frame != _frame) Redraw(frame);
        }

        private void Redraw(int frame)
        {
            if (_texture == null) return;
            _frame = frame;
            _renderer.enabled = true;
            foreach (int i in _dirty) _out[i] = default;
            _dirty.Clear();
            switch (shape)
            {
                case Shape.Preview: DrawPreview(frame); break;
                case Shape.Pull: DrawPull(frame); break;
                case Shape.Line: DrawLine(frame); break;
                case Shape.Sweep: DrawSweep(frame); break;
                case Shape.Shock: DrawShock(frame); break;
                case Shape.Streak: DrawStreak(frame); break;
                default: DrawPush(frame); break;
            }
            _texture.SetPixels32(_out);
            _texture.Apply(false);
        }

        private void Resize(float len)
        {
            if (_texture != null) { Destroy(_renderer.sprite); Destroy(_texture); }
            _len = len;
            // Room along the aim and to its sides. A one-shot never turns, so its canvas only covers its own direction.
            float along = len * 0.5f + shape switch { Shape.Preview => 24f, Shape.Pull => 60f, Shape.Line => 45f, _ => _travel + 90f };
            float side = shape switch { Shape.Preview => 40f, Shape.Pull => 190f, Shape.Line => 24f, _ => 130f };
            bool turns = shape == Shape.Preview;
            float c = turns ? 1f : Mathf.Abs(_cos), n = turns ? 1f : Mathf.Abs(_sin);
            _cx = Mathf.CeilToInt(along * c + side * n) + 4;
            _cy = Mathf.CeilToInt((along * n + side * c) * _tiltFloor) + (turns ? 4 : 64);
            if (AroundHim) { _cx = Mathf.CeilToInt(len * 0.5f) + 12; _cy = Mathf.CeilToInt(len * 0.5f * _tiltFloor) + 12; }
            else if (shape == Shape.Streak)
            {
                _cx = Mathf.CeilToInt(len * 0.5f * c) + 80;
                _cy = Mathf.CeilToInt(len * 0.5f * n * _tiltFloor + (40f + _hop) * _tiltHeight) + 80;
            }
            _w = _cx * 2 + 1;
            _h = _cy * 2 + 1;
            _ink = new Color32[_w * _h];
            _out = new Color32[_w * _h];
            _touched.Clear(); _dirty.Clear();
            _texture = new Texture2D(_w, _h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            _renderer.sprite = Sprite.Create(_texture, new Rect(0, 0, _w, _h), new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
            _frame = -1;
        }

        // ---- the drawings ----

        private void DrawPreview(int f)
        {
            const float half = 30f, step = 32f;
            float u = f / 24f, e = _len / 2f;
            foreach (int s in Sides)
            {
                Path(v => G(-e + v * _len, s * half), Mathf.CeilToInt(_len * 1.3f), v => v * _len % step < 22f ? 3 : -1, 0.42f);
                int n = Mathf.RoundToInt(_len / step);
                for (int i = 0; i < n; i++)
                {
                    float q = (u + i % 2 * 0.5f) % 1f, a = -e + (i + 0.5f) * step, at = s * (half - 5f - q * (half - 11f));
                    foreach (int w in Sides) Path(v => G(a + w * v * 6f, at + s * v * 6f), 10, _ => 4, Mathf.Sin(q * Mathf.PI) * 0.62f);
                }
            }
            Path(v => G(-e + v * _len, 0f), Mathf.CeilToInt(_len * 1.3f), v => (v * _len + 4f) % 16f < 5f ? 4 : -1, 0.5f);
            foreach (int end in Sides) foreach (int s in Sides) Path(v => G(end * (e + 6f - 6f * v), s * half * v), 30, _ => 3, 0.42f);
            Flush(0f);
        }

        private void DrawPull(int f)
        {
            const float shut = 7.5f;
            var r = new Rnd(5);
            float e = _len / 2f, q = Mathf.Clamp01((f + 1) / (shut + 1f)), fold = Mathf.Pow(q, 1.7f);
            int after = Mathf.Max(0, f - 7);
            float Pinch(float a) => 1f - 0.9f * fold * Smooth((e + 50f - Mathf.Abs(a)) / 110f);

            foreach (float s0 in GridLines) foreach (int s in Sides)
            {
                int col = f < 2 ? 2 : f < 5 ? 3 : s0 < 100f ? 4 : 3;
                float cut = r.Next(0f, 1f);
                Path(v => { float a = (v - 0.5f) * (_len + 110f); return G(a, s * s0 * Pinch(a)); }, 520,
                    v => Mathf.Abs(v - 0.5f) > 0.5f - 0.02f * (s0 / 40f) || (after > 0 && (v * 9f + cut) % 1f < after * 0.3f) ? -1 : col,
                    (f == 0 ? 0.35f : f == 1 ? 0.5f : 0.6f) * (1f - after * 0.2f));
            }
            for (int i = -3; i <= 3; i++)
            {
                float a = i * _len / 6f;
                Path(v => G(a, (v - 0.5f) * 320f * Pinch(a)), 330, _ => after > 1 ? -1 : f < 4 ? 2 : 3, 0.45f);
            }

            for (int i = 0; i < 24; i++)
            {
                int side = i % 2 == 1 ? 1 : -1;
                float a1 = -e + (i + 0.5f) / 24f * _len, a0 = a1 * 1.12f + r.Next(-10f, 10f), s0 = side * r.Next(105f, 180f), late = r.Next(0f, 0.2f), bow = a1 * 0.34f;
                float head = Mathf.Pow(Mathf.Clamp01((q - late) / (1f - late)), 1.5f), tail = 0.5f * (1f - 0.35f * head);
                if (after > 0 || head <= 0.02f) continue;
                Vector2 At(float v)
                {
                    float w = 1f - v, sin = Mathf.Sin(v * Mathf.PI);
                    return G(a0 * w + a1 * v + bow * sin, s0 * Mathf.Pow(w, 1.25f), 10f * sin);
                }
                Path(v => At(Mathf.Max(0f, head - v * tail * 0.62f)) + new Vector2(0f, 1f), 90, v => v < 0.5f ? 3 : 2, 0.7f);
                Path(v => At(Mathf.Max(0f, head - v * tail)), 90, v => v < 0.18f ? 6 : v < 0.4f ? 5 : v < 0.7f ? 4 : 3);
            }
            if (f > 4)
                Path(v => G(-e + v * _len, 0f), 420, v => Mathf.Abs(v - 0.5f) * 2f < (f - 4) * 0.34f && !(after > 1 && v * 14f % 1f < 0.5f) ? (after > 1 ? 3 : 5) : -1);
            Flush(PullGlow[f]);
        }

        private void DrawLine(int f)
        {
            float e = _len / 2f + 14f, reach = f > 0 ? 1f : 0.72f, amp = LineAmp[f];
            Vector2 At(float v)
            {
                Vector2 p = G(-e + v * 2f * e * reach, 0f, Body);
                p.y += amp * Mathf.Sin(v * Mathf.PI * 3f) * Mathf.Sqrt(Mathf.Max(0f, Mathf.Sin(v * Mathf.PI)));
                return p;
            }
            if (f < 2) Path(v => At(v) - new Vector2(0f, 1f), 560, _ => 5);
            if (f < 4) Path(v => At(v) + new Vector2(0f, 1f), 560, _ => f < 2 ? 5 : 3);
            Path(At, 560, v => (f == 4 && v * 11f % 1f < 0.22f) || (f == 5 && v * 11f % 1f < 0.62f) ? -1 : LineCol[f]);
            if (f < 3)
            {
                Vector2 p = At(f == 0 ? 0.98f : f == 1 ? 0.7f : 0.35f);
                for (int i = -4; i <= 4; i++) Px(p.x + i, p.y, 6);
            }
            for (int end = 0; end < 2; end++)
            {
                if (f == 0 && end == 1) continue;
                Vector2 p = G(-e + end * 2f * e, 0f, Body);
                if (float.IsNaN(p.x)) p = G(_stop, 0f, Body); // the wall cuts the thread: it is tied there
                int s = GlintSize[f], ray = GlintRay[f];
                for (int j = -s; j <= s; j++) for (int i = -s; i <= s; i++)
                {
                    int d = Mathf.Abs(i) + Mathf.Abs(j);
                    if (d <= s) Px(p.x + i, p.y + j, d > s - 1 ? (f < 4 ? 5 : 3) : d < s - 2 ? (f < 3 ? 6 : 4) : f < 4 ? 3 : 2);
                }
                for (int i = s + 1; i <= s + ray; i++)
                {
                    int c = i < s + ray / 2f ? 6 : 4;
                    Px(p.x + i, p.y, c); Px(p.x - i, p.y, c); Px(p.x, p.y + i * 0.8f, c); Px(p.x, p.y - i * 0.8f, c);
                }
            }
            Flush(LineGlow[f]);
        }

        private (float a, float half, float tall) Wave(int k)
        {
            float u = Mathf.Clamp01((k + 1) / 10f), a = -_len / 2f - 10f + (_len + _travel) * OutCubic(u);
            return (Mathf.Min(a, _stop - 10f), 30f + 56f * OutCubic(u * 1.2f), Tall[k]);
        }

        private void DrawPush(int f)
        {
            const int n = 14, crystals = 11;
            var r = new Rnd(8);
            float e = _len / 2f;
            float stretch = (_len + _travel) / (_len + 56f);
            var now = Wave(f);

            for (int i = 0; i < 11; i++) // scars
            {
                float s = (i - 5) * 13f + r.Next(-4f, 4f), a0 = -e + r.Next(0f, 90f), end = Mathf.Min(a0 + r.Next(120f, 230f) * stretch, now.a - 14f);
                float eaten = Mathf.Clamp01((f - 4 - r.Next(0f, 2f)) / 7f), from = a0 + (end - a0) * eaten;
                if (end > from + 4f)
                    Path(v => G(from + (end - from) * v, s * (0.5f + 0.5f * Mathf.Clamp01((f + 1) / 5f))), 260, v => v > 0.75f ? (f < 6 ? 4 : 3) : v > 0.3f ? 3 : 2, 0.75f);
            }

            if (f < 3) // the thread goes off
            {
                float w = f == 0 ? 13f : f == 1 ? 8f : 3f;
                for (int s = -14; s <= 14; s++)
                {
                    float d = Mathf.Abs(s) / w;
                    if (d > 1f) continue;
                    float reach = e * (1f - Mathf.Pow(d, 1.5f) * 0.55f);
                    Path(v => G(-reach + v * 2f * reach, 0f, Body) + new Vector2(0f, s * 0.8f), 420, _ => d < 0.35f ? 6 : d < 0.7f ? 5 : 4, d > 0.7f ? 0.8f : 1f);
                }
                float from = 4f + f * 10f, scale = f == 0 ? 0.8f : f == 1 ? 1f : 0.5f;
                for (int i = 0; i < 14; i++)
                {
                    float a = -e + (i + 0.5f) / 14f * _len, l = r.Next(14f, 34f) * scale, s = i % 2 == 1 ? 1f : -1f;
                    Path(v => G(a + (from + v * l) * 0.8f, s * (from + v * l), Body), 40, v => v < 0.4f ? (f < 2 ? 5 : 4) : f < 2 ? 4 : 3);
                }
            }

            var rough = new float[crystals];
            for (int i = 0; i < crystals; i++) rough[i] = (i % 2 == 1 ? 0.66f : 1f) * r.Next(0.88f, 1.14f);
            for (int lag = 2; lag >= 0; lag -= 2) // the echo first, so the leading front is on top
            {
                int k = f - lag;
                if (k < 0) continue;
                bool echo = lag > 0;
                var w = Wave(k);
                int late = k < 7 ? 0 : k < 10 ? 1 : 2;
                int edge = echo ? 3 : 6 - late, lit = echo ? 3 : 5 - late, body = echo ? 2 : 4 - late, dark = echo ? 1 : late < 2 ? 2 : 1;
                float see = echo ? 0.5f : late == 0 ? 0.72f : late == 1 ? 0.6f : 0.5f, torn = Mathf.Clamp01((k - 7) / 7f);
                Vector2 Foot(float x) => new(w.a - 40f * x * x, x * w.half);

                if (!echo) for (int i = 0; i < 4; i++) // the swell behind the crest
                {
                    float d = SwellBack[i];
                    int c = i == 0 ? lit : i == 3 ? dark : body;
                    Path(v => { Vector2 p = Foot((v * 2f - 1f) * (1f - d * 0.008f)); return G(p.x - d * (0.5f + 0.5f * Mathf.Clamp01(k / 4f)), p.y); }, 420,
                        v => (v * 9f + d) % 1f < torn ? -1 : c, SwellAlpha[i]);
                }

                var order = new int[crystals];
                var depth = new float[crystals];
                for (int i = 0; i < crystals; i++) { order[i] = i; Vector2 p = Foot((i + 0.5f) / crystals * 2f - 1f); depth[i] = G(p.x, p.y).y; }
                Array.Sort(depth, order); // far to near
                foreach (int i in order)
                {
                    float x = (i + 0.5f) / crystals * 2f - 1f, h = w.tall * rough[i] * (echo ? 0.8f : 1f) * (1f - 0.55f * x * x), wd = 1.25f / crystals * (1f - torn * 0.5f);
                    if (h < 4f) continue;
                    Vector2 p = Foot(x), pl = Foot(x - wd), pr = Foot(x + wd);
                    Vector2 l = G(pl.x, pl.y), q = G(pr.x, pr.y), front = G(p.x + 7f, p.y), tip = G(Mathf.Min(p.x + h * 0.62f, _stop), p.y * 1.04f, h);
                    if (l.x + l.y * 0.3f >= q.x + q.y * 0.3f) (l, q) = (q, l); // the light is top-left
                    Tri(l, front, tip, lit, see);
                    Tri(q, front, tip, dark, see);
                    Segment(front, tip, body);
                    Segment(q, tip, echo ? edge : lit);
                    Segment(l, tip, edge);
                }
                for (int d = 0; d < (echo || k >= 6 ? 1 : 3); d++)
                    Path(v => { Vector2 p = Foot((v * 2f - 1f) * 1.06f); return G(p.x + 8f - d, p.y); }, 460, v => (v * 8f + 0.4f) % 1f < torn * 1.05f ? -1 : d < 2 ? edge : lit);
            }

            Vector2 ahead = Direction();
            float aim = Mathf.Atan2(ahead.y, ahead.x);
            for (int i = 0; i < 18; i++) // shards torn off the crest
            {
                int born = Mathf.FloorToInt(r.Next(0f, 4f));
                float q = (f - born + 1) / (float)(n - born), far = r.Next(26f, 72f), x = r.Next(-0.8f, 0.8f), up = r.Next(20f, 52f), size = r.Next(3.4f, 6f), spin = r.Next(-2f, 2f);
                if (q <= 0f) continue;
                var w = Wave(born);
                float a = Mathf.Min(w.a - 30f * x * x + 14f + (now.a - w.a) + far * OutCubic(q), _stop), h = Mathf.Max(0f, up * (0.6f + 1.6f * q - 2.3f * q * q)), z = size * (1f - Mathf.Pow(q, 2.4f));
                if (z < 0.8f) continue;
                Vector2 p = G(a, x * w.half * (1f + q * 0.6f), h);
                if (q < 0.7f) Path(v => p - ahead * (v * 13f * (1f - q)), 14, v => v < 0.5f ? 4 : 3);
                Chip(p, aim + spin * q, z, q < 0.45f ? 6 : q < 0.75f ? 5 : 4, q < 0.45f ? 5 : q < 0.75f ? 4 : 3, q < 0.45f ? 3 : 2);
            }
            Flush(PushGlow[f]);
        }

        private void DrawSweep(int f)
        {
            const float open = 0.62f, turn = Mathf.PI - open;
            float reach = _len * 0.5f, fold = Mathf.Pow(Mathf.Clamp01((f + 1) / 8.5f), 1.6f), on = OutCubic((f + 1) / 6f), off = Smooth((f - 6) / 11f);
            int late = Mathf.Max(0, f - 7);
            foreach (int s in Sides)
            {
                Vector2 P(float r, float v) { float a = Mathf.PI - v * turn; return G(Mathf.Cos(a) * r, s * Mathf.Sin(a) * r); }
                for (int k = 0; k < 3; k++)
                {
                    float r = reach * Mathf.Lerp(SweepArcs[k].from, SweepArcs[k].to, fold);
                    int c = Mathf.Max(2, SweepArcs[k].color + (f > 1 && f < 8 ? 1 : 0) - (late > 6 ? 1 : 0)), wide = SweepArcs[k].wide;
                    for (int d = 0; d < wide; d++)
                        Path(v => P(r - d * 1.3f, v), Mathf.CeilToInt(r * 3.2f), v => v < off * 1.04f || v > on ? -1 : v > on - 0.05f && on < 1f ? 6 : d == wide - 1 ? c - 1 : c, SweepArcs[k].alpha);
                }
                for (int lane = 0; lane < 2; lane++)
                {
                    float r = reach * (lane == 0 ? Mathf.Lerp(0.82f, 0.71f, fold) : Mathf.Lerp(0.49f, 0.42f, fold)), at = r + 0.6f;
                    for (int i = 0; i < 4; i++)
                    {
                        float q = (f + 1.5f) / 15f * 1.25f - i * 0.27f + 0.36f - lane * 0.13f, head = 1.02f * Smooth(q), tail = Mathf.Max(0f, head - 0.2f - 0.06f * i);
                        if (q <= 0.02f || q >= 1.12f) continue;
                        float gone = Mathf.Clamp01((q - 0.94f) / 0.18f), from = tail + (head - tail) * gone;
                        for (int d = 0; d < 2; d++) Path(v => P(r + d * 1.3f, from + (head - from) * v), Mathf.CeilToInt(r), v => v > 0.86f ? 6 : v > 0.6f ? 5 : v > 0.3f ? 4 : 3, 0.9f);
                        if (gone >= 0.6f) continue;
                        float px = 1f / (at * turn);
                        Vector2 tip = P(at, head + 15f * px), back = P(at, head - 3f * px);
                        Tri(tip, back, P(at + 7f, head - 9f * px), 6, 1f);
                        Tri(tip, back, P(at - 7f, head - 9f * px), 4, 1f);
                    }
                }
            }
            Flush(SweepGlow[f]);
        }

        private void DrawShock(int f)
        {
            float full = _len * 0.5f, r = full * (0.25f + 0.75f * OutCubic((f + 1) / 8f)), torn = f < 6 ? 0f : (f - 5) / 8f;
            int col = f < 3 ? 6 : f < 6 ? 5 : f < 9 ? 4 : 3;
            Vector2 On(float d, float a) => G(Mathf.Cos(a) * d, Mathf.Sin(a) * d);
            for (int d = 0; d < (f < 4 ? 3 : f < 8 ? 2 : 1); d++)
                Path(v => On(r - d * 1.4f, v * Tau), Mathf.CeilToInt(r * 8f), v => v * 24f % 1f < torn ? -1 : Mathf.Max(1, col - d));
            for (int i = 0; i < 48 && f < 10; i++)
            {
                float a = (i + 0.5f) / 48f * Tau, l = (i % 2 == 1 ? 0.05f : 0.1f) * full * (1f - f / 13f);
                Path(v => On(r - 7f - l * v, a), Mathf.CeilToInt(l) + 2, v => Mathf.Max(1, col - (v < 0.4f ? 1 : 2)), 0.8f);
            }
            Flush(0.36f * (1f - f / 13f));
        }

        private const float StreakLife = 18f;

        private void DrawStreak(int f)
        {
            if (_head < 0) return;
            Vector2 At(float s) { float v = s / _len; return G(s - _len * 0.5f, 0f, 40f + _hop * 4f * v * (1f - v)); }
            float Age(float s) => f + 1 - _passed[Mathf.Clamp(Mathf.FloorToInt(s), 0, _passed.Length - 1)];
            Vector2 back = -Direction().normalized;
            int n = Mathf.FloorToInt(_len / 9f);
            for (int i = 0; i < n; i++)
            {
                var r = new Rnd((uint)(194 + i));
                float s = (i + 0.5f) * 9f, a = Age(s), big = i % 3 != 0 ? r.Next(0.45f, 0.8f) : r.Next(1f, 1.4f), ph = r.Next(0f, 1f), late = r.Next(0f, 4f), side = r.Next(-0.35f, 1f), curl = r.Next(-0.5f, 0.5f);
                if (s > _head || a < 1f || a > StreakLife) continue;
                float u = a / StreakLife, sweep = 1.15f * (1f - Mathf.Clamp01((a - 2f) / 9f)) + 0.12f;
                float l = (a < 4f ? 20f + 9f * a : 56f * Mathf.Pow(1f - Mathf.Clamp01((u - 0.2f) / 0.7f), 0.75f)) * big, w = (8.5f * Mathf.Pow(1f - u, 0.7f) + 0.6f) * (0.6f + 0.4f * big);
                if (l < 4f) continue;
                Vector2 root = At(s), d = (back * sweep - new Vector2(0f, a < 6f ? side * 0.62f : 0.62f + 0.3f * u)).normalized;
                float torn = Mathf.Clamp01((a - 5f - late) / 7f) * 0.6f, rise = a > 6f ? (a - 6f) * 1.1f : 0f;
                for (float t = torn * l; t <= l; t += 0.7f)
                {
                    float v = t / l, half = w * Mathf.Min(1f, (v - torn) * 6f + 0.35f) * Mathf.Pow(1f - v, 0.75f), off = (curl * v * v + Mathf.Sin((v * 0.9f - a * 0.12f + ph) * Tau) * 0.1f * v) * l * 0.5f;
                    float cx = root.x + d.x * t - d.y * off, cy = root.y + d.y * t + d.x * off - rise;
                    for (float q = -half; q <= half; q += 0.7f)
                    {
                        float e = Mathf.Abs(q) / Mathf.Max(1f, half);
                        int c = a < 4f ? (e < 0.6f && v < 0.55f ? 6 : e < 0.85f && v < 0.8f ? 5 : 4)
                            : a < 7f ? (e < 0.4f && v < 0.3f ? 6 : e < 0.65f && v < 0.6f ? 5 : e < 0.88f ? 4 : 3)
                            : a < 11f ? (e < 0.5f && v < 0.6f ? 4 : e < 0.85f ? 3 : 2) : e < 0.5f ? 3 : 2;
                        Px(cx - d.y * q, cy + d.x * q, c, a > 12f ? 0.85f : 1f);
                    }
                }
            }
            for (int d = -4; d <= 4; d++) // the white core, three frames, then a thin line for three more
            {
                int wide = Mathf.Abs(d);
                Path(v => At(v * _head) + new Vector2(0f, d), Mathf.CeilToInt(_len * 1.4f), v =>
                {
                    float a = Age(v * _head), w = Mathf.Min(4.5f, 1f + a * 1.5f);
                    return a < 4f ? (wide > w ? -1 : wide > w - 1.2f ? 5 : 6) : a < 7f && wide < (a < 5.5f ? 2 : 1) ? 5 : -1;
                });
            }
            for (int i = 0; i < _len / 9f; i++) // embers
            {
                var r = new Rnd((uint)(62 + i * 5));
                float s = r.Next(0f, _len), a = Age(s) - r.Next(3f, 8f), dx = r.Next(-9f, 9f), up = r.Next(14f, 38f), dy = r.Next(-8f, 8f), q = a / 9f;
                if (a < 0f || a > 9f || s > _head) continue;
                Vector2 p = At(s) + new Vector2(dx * q, dy - up * q);
                int c = q < 0.35f ? 5 : q < 0.65f ? 4 : 3;
                Px(p.x, p.y, c);
                if (q < 0.55f) { Px(p.x + 1f, p.y, c); Px(p.x, p.y + 1f, 3); }
            }
            Flush(0.4f * (1f - Mathf.Clamp01((f - _headTime) / StreakLife)));
        }

        private static readonly (float from, float to, int color, int wide, float alpha)[] SweepArcs = { (0.985f, 0.86f, 4, 3, 0.9f), (0.66f, 0.57f, 3, 2, 0.75f), (0.32f, 0.27f, 4, 2, 0.85f) };
        private static readonly float[] SweepGlow = { 0.16f, 0.24f, 0.3f, 0.32f, 0.32f, 0.32f, 0.3f, 0.28f, 0.25f, 0.22f, 0.19f, 0.16f, 0.13f, 0.1f, 0.08f, 0.06f, 0.04f, 0.02f };
        private static readonly int[] Sides = { -1, 1 };
        private static readonly float[] GridLines = { 34f, 74f, 118f, 160f };
        private static readonly float[] PullGlow = { 0.1f, 0.16f, 0.2f, 0.24f, 0.26f, 0.28f, 0.3f, 0.3f, 0.2f, 0.12f, 0.05f };
        private static readonly float[] LineAmp = { 0f, 6.5f, -4.5f, 2.6f, -1.2f, 0f }, LineGlow = { 0.5f, 0.55f, 0.42f, 0.3f, 0.18f, 0.08f };
        private static readonly int[] LineCol = { 6, 6, 6, 5, 4, 3 }, GlintSize = { 4, 6, 5, 4, 3, 1 }, GlintRay = { 5, 9, 6, 3, 0, 0 };
        private static readonly float[] SwellBack = { 7f, 15f, 25f, 38f }, SwellAlpha = { 0.9f, 0.8f, 0.6f, 0.6f };
        private static readonly float[] PushGlow = { 0.5f, 0.46f, 0.4f, 0.36f, 0.32f, 0.28f, 0.24f, 0.2f, 0.16f, 0.12f, 0.09f, 0.06f, 0.04f, 0.02f };

        // ---- the ink: a port of Tools/KeremArt/fx/_kit.js and _ground.js ----

        /// <summary>Floor to picture, in pixels with y down. Past the wall there is nothing (NaN).</summary>
        private Vector2 G(float a, float s, float h = 0f) => a > _stop + 0.5f
            ? new Vector2(float.NaN, float.NaN)
            : new Vector2(a * _cos - s * _sin, -(a * _sin + s * _cos) * _tiltFloor - h * _tiltHeight);

        private Vector2 Direction() => new(_cos, -_sin * _tiltFloor);

        private static float OutCubic(float u) { u = 1f - Mathf.Clamp01(u); return 1f - u * u * u; }
        private static float Smooth(float u) { u = Mathf.Clamp01(u); return u * u * (3f - 2f * u); }
        private static int Round(float v) => Mathf.FloorToInt(v + 0.5f);

        private void Px(float x, float y, int c, float alpha = 1f)
        {
            if (c < 0 || float.IsNaN(x)) return;
            int px = Round(x) + _cx, py = _cy - Round(y);
            if (px < 0 || py < 0 || px >= _w || py >= _h) return;
            int i = py * _w + px;
            if (_ink[i].a == 0) _touched.Add(i);
            Color32 col = ramp[c];
            col.a = (byte)Mathf.Clamp(Round(alpha * 255f), 1, 255);
            _ink[i] = col;
        }

        /// <summary>A 1 px line with no doubled corners. color may return -1 for a gap.</summary>
        private void Path(Func<float, Vector2> at, int steps, Func<float, int> color, float alpha = 1f)
        {
            _points.Clear();
            for (int i = 0; i <= steps; i++)
            {
                float u = i / (float)steps;
                Vector2 p = at(u);
                if (float.IsNaN(p.x)) continue;
                int x = Round(p.x), y = Round(p.y), n = _points.Count;
                if (n > 0 && (int)_points[n - 1].x == x && (int)_points[n - 1].y == y) continue;
                // the last point was the corner of an L: cut it
                if (n > 1 && Mathf.Abs(_points[n - 2].x - x) == 1f && Mathf.Abs(_points[n - 2].y - y) == 1f) _points.RemoveAt(n - 1);
                _points.Add(new Vector3(x, y, u));
            }
            foreach (Vector3 p in _points) Px(p.x, p.y, color(p.z), alpha);
        }

        private void Segment(Vector2 a, Vector2 b, int c) => Path(v => a + (b - a) * v, 70, _ => c);

        private static float Side(Vector2 p, Vector2 q, float x, float y) => (q.x - p.x) * (y - p.y) - (q.y - p.y) * (x - p.x);

        private void Tri(Vector2 a, Vector2 b, Vector2 c, int color, float alpha)
        {
            if (float.IsNaN(a.x + b.x + c.x)) return;
            float w = Side(a, b, c.x, c.y) < 0f ? -1f : 1f;
            int x0 = Mathf.FloorToInt(Mathf.Min(a.x, b.x, c.x)), x1 = Mathf.CeilToInt(Mathf.Max(a.x, b.x, c.x));
            int y0 = Mathf.FloorToInt(Mathf.Min(a.y, b.y, c.y)), y1 = Mathf.CeilToInt(Mathf.Max(a.y, b.y, c.y));
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
                if (Side(a, b, x, y) * w >= 0f && Side(b, c, x, y) * w >= 0f && Side(c, a, x, y) * w >= 0f) Px(x, y, color, alpha);
        }

        /// <summary>A small solid triangle pointing along the angle, lit from the top-left.</summary>
        private void Chip(Vector2 p, float angle, float size, int lit, int body, int shade)
        {
            if (float.IsNaN(p.x)) return;
            Vector2 V(float o, float k) => p + new Vector2(Mathf.Cos(angle + o), Mathf.Sin(angle + o)) * (size * k);
            Vector2 a = V(0f, 1.25f), b = V(2.35f, 0.85f), c = V(-2.35f, 0.85f);
            int r = Mathf.CeilToInt(size * 1.4f), px = Round(p.x), py = Round(p.y);
            float w = Mathf.Sign(Side(a, b, c.x, c.y)), min = -0.45f * size;
            for (int y = py - r; y <= py + r; y++) for (int x = px - r; x <= px + r; x++)
            {
                if (Side(a, b, x, y) * w < min || Side(b, c, x, y) * w < min || Side(c, a, x, y) * w < min) continue;
                float l = (p.x - x) * 0.5f + (p.y - y) * 0.85f;
                Px(x, y, l > size * 0.22f ? lit : l < -size * 0.3f ? shade : body);
            }
        }

        /// <summary>Puts the ink in the texture with a tight two-step glow just outside it.</summary>
        private void Flush(float glow)
        {
            Color32 halo = ramp[3];
            foreach (int i in _touched)
            {
                Color32 c = _ink[i];
                _out[i] = c;
                _dirty.Add(i);
                if (glow <= 0f) continue;
                int x = i % _w, y = i / _w;
                for (int dy = -2; dy <= 2; dy++) for (int dx = -2; dx <= 2; dx++)
                {
                    int d = Mathf.Abs(dx) + Mathf.Abs(dy), qx = x + dx, qy = y + dy;
                    if (d == 0 || d > 2 || qx < 0 || qy < 0 || qx >= _w || qy >= _h) continue;
                    int q = qy * _w + qx;
                    if (_ink[q].a > 0) continue;
                    byte a = (byte)((d == 1 ? glow : glow * 0.4f) * c.a);
                    if (a <= _out[q].a) continue;
                    if (_out[q].a == 0) _dirty.Add(q);
                    halo.a = a;
                    _out[q] = halo;
                }
            }
            foreach (int i in _touched) _ink[i] = default;
            _touched.Clear();
        }

        /// <summary>The same repeatable random stream as the drawings' rnd().</summary>
        private struct Rnd
        {
            private uint _a;
            public Rnd(uint seed) => _a = unchecked(seed * 2654435761u);

            public float Next(float lo, float hi)
            {
                unchecked
                {
                    _a += 0x6d2b79f5u;
                    uint t = (_a ^ (_a >> 15)) * (1u | _a);
                    t = (t + (t ^ (t >> 7)) * (61u | t)) ^ t;
                    return lo + (hi - lo) * (float)((t ^ (t >> 14)) / 4294967296.0);
                }
            }
        }
    }
}
