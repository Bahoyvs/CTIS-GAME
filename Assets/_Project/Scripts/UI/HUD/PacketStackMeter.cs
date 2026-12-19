using System.Collections;
using CBuilding.Heroes;
using CBuilding.Heroes.Bahadir;
using UnityEngine;
using UnityEngine.UI;

namespace CBuilding.UI
{
    /// <summary>
    /// H-01: Bahadır's Packet Stack meter, top centre of the HUD, drawn like a helmet visor:
    /// 10 data cubes on a curved rail. Empty sockets are dim, filled cubes cyan; gaining flashes a
    /// cube in, spending pops it into pixels. At 5+ stacks (Ping ready) or in a Ping session the
    /// visor and the cubes turn green and pulse, and the meter trembles.
    /// Binds itself to the local player's hero; hidden for every other hero.
    /// Builds its own children at runtime, so the scene only needs this component under the canvas.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class PacketStackMeter : MonoBehaviour
    {
        [Header("Art (pixel sizes; drawn at `scale`)")]
        [SerializeField] private Sprite[] visorFrames;
        [SerializeField] private float visorFps = 8f;
        [SerializeField] private Sprite[] visorHotFrames;
        [SerializeField] private float visorHotFps = 12f;
        [SerializeField] private Sprite cubeEmpty;
        [SerializeField] private Sprite cubeFilled;
        [SerializeField] private Sprite[] cubeGainFrames;
        [SerializeField] private Sprite[] cubeHotFrames;
        [SerializeField] private float cubeHotFps = 10f;
        [SerializeField] private Sprite[] cubePopFrames;
        [SerializeField] private float cubeFxFps = 24f;

        [Header("Layout")]
        [Min(1)] [SerializeField] private int scale = 3;
        [Tooltip("Stacks at which Ping is ready and the meter turns hot.")]
        [SerializeField] private int hotAt = 5;
        [Tooltip("Tremble amplitude while hot, in art pixels.")]
        [SerializeField] private float trembleArtPixels = 0.6f;

        private const int VisorW = 128, VisorH = 28, Cube = 8, Pop = 16;

        private RectTransform _root;
        private Image _visor;
        private readonly Image[] _cubes = new Image[BahadirPacketStacks.Max];
        private readonly Coroutine[] _cubeFx = new Coroutine[BahadirPacketStacks.Max];
        private BahadirPacketStacks _bound;
        private int _shown;
        private bool _hot;
        private float _time;
        private Vector2 _home;

        private void Awake()
        {
            Build();
            _root.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            BaseHero.OnHeroSpawned += TryBind;
            BaseHero.OnHeroDespawned += HandleDespawned;
            foreach (var hero in BaseHero.ActiveHeroes) TryBind(hero);
        }

        private void OnDisable()
        {
            BaseHero.OnHeroSpawned -= TryBind;
            BaseHero.OnHeroDespawned -= HandleDespawned;
            Unbind();
        }

        private void TryBind(BaseHero hero)
        {
            if (_bound != null || hero == null || !hero.IsOwner) return;
            if (!hero.TryGetComponent(out BahadirPacketStacks stacks)) return;
            _bound = stacks;
            _bound.OnStacksChanged += HandleStacks;
            _bound.OnSessionChanged += HandleSession;
            _root.gameObject.SetActive(true);
            _shown = 0;
            Show(_bound.Stacks, animate: false);
        }

        private void HandleDespawned(BaseHero hero)
        {
            if (_bound != null && hero != null && hero.gameObject == _bound.gameObject) Unbind();
        }

        private void Unbind()
        {
            if (_bound == null) return;
            _bound.OnStacksChanged -= HandleStacks;
            _bound.OnSessionChanged -= HandleSession;
            _bound = null;
            if (_root != null) _root.gameObject.SetActive(false);
        }

        private void HandleStacks(int previous, int current) => Show(current, animate: true);
        private void HandleSession(bool on) => Show(_bound != null ? _bound.Stacks : _shown, animate: false);

        // ---------------- building ----------------

        private void Build()
        {
            var go = new GameObject("PacketVisor", typeof(RectTransform));
            _root = (RectTransform)go.transform;
            _root.SetParent(transform, false);
            _root.sizeDelta = new Vector2(VisorW, VisorH) * scale;
            _home = Vector2.zero;

            _visor = NewImage("Visor", _root, new Vector2(VisorW, VisorH) * scale, Vector2.zero);
            for (int i = 0; i < _cubes.Length; i++)
                _cubes[i] = NewImage("Cube" + i, _root, new Vector2(Cube, Cube) * scale, SlotPosition(i));
        }

        private Image NewImage(string name, RectTransform parent, Vector2 size, Vector2 pos)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            var img = go.GetComponent<Image>();
            img.raycastTarget = false;
            img.preserveAspect = true;
            return img;
        }

        // Matches the art (_hud.js slot()): 9 px apart, a 1 px gap in the middle, the row curving
        // down at the ends like the rim. Art y grows down; centre of the 128 x 28 visor is (0, 0).
        private Vector2 SlotPosition(int i)
        {
            int x = -41 + i * 9 + (i >= 5 ? 1 : 0);
            int y = 2 + Mathf.RoundToInt(Mathf.Pow(x / 62f, 2f) * 5f);
            return new Vector2(x, -y) * scale;
        }

        // ---------------- state ----------------

        private bool Hot(int stacks) => (_bound != null && _bound.InSession) || stacks >= hotAt;

        private void Show(int stacks, bool animate)
        {
            stacks = Mathf.Clamp(stacks, 0, _cubes.Length);
            _hot = Hot(stacks);
            for (int i = 0; i < _cubes.Length; i++)
            {
                bool filled = i < stacks, was = i < _shown;
                if (animate && filled && !was) PlayCube(i, cubeGainFrames);
                else if (animate && !filled && was) { PlayPop(i); SetCube(i, false); }
                else if (_cubeFx[i] == null) SetCube(i, filled);
            }
            _shown = stacks;
        }

        private void SetCube(int i, bool filled)
        {
            if (_cubeFx[i] != null) { StopCoroutine(_cubeFx[i]); _cubeFx[i] = null; }
            _cubes[i].sprite = !filled ? cubeEmpty : _hot ? Frame(cubeHotFrames, cubeHotFps, i * 0.05f) : cubeFilled;
            _cubes[i].enabled = _cubes[i].sprite != null;
        }

        private void PlayCube(int i, Sprite[] frames)
        {
            if (_cubeFx[i] != null) StopCoroutine(_cubeFx[i]);
            _cubeFx[i] = StartCoroutine(CubeRoutine(i, frames));
        }

        private IEnumerator CubeRoutine(int i, Sprite[] frames)
        {
            if (frames != null)
                foreach (var f in frames)
                {
                    _cubes[i].sprite = f;
                    _cubes[i].enabled = f != null;
                    yield return new WaitForSecondsRealtime(1f / cubeFxFps);
                }
            _cubeFx[i] = null;
            SetCube(i, i < _shown);
        }

        private void PlayPop(int i)
        {
            if (cubePopFrames == null || cubePopFrames.Length == 0) return;
            var img = NewImage("Pop", _root, new Vector2(Pop, Pop) * scale, SlotPosition(i));
            StartCoroutine(PopRoutine(img));
        }

        private IEnumerator PopRoutine(Image img)
        {
            foreach (var f in cubePopFrames)
            {
                img.sprite = f;
                yield return new WaitForSecondsRealtime(1f / cubeFxFps);
            }
            Destroy(img.gameObject);
        }

        private Sprite Frame(Sprite[] frames, float fps, float offset)
        {
            if (frames == null || frames.Length == 0) return null;
            return frames[Mathf.FloorToInt((_time + offset) * fps) % frames.Length];
        }

        private void Update()
        {
            if (_bound == null) return;
            _time += Time.unscaledDeltaTime;

            _visor.sprite = _hot ? Frame(visorHotFrames, visorHotFps, 0f) : Frame(visorFrames, visorFps, 0f);
            _visor.enabled = _visor.sprite != null;

            if (_hot)
                for (int i = 0; i < _shown; i++)
                    if (_cubeFx[i] == null) _cubes[i].sprite = Frame(cubeHotFrames, cubeHotFps, i * 0.05f);

            // the tremble: a whole-pixel jitter a dozen times a second
            if (_hot && trembleArtPixels > 0f)
            {
                int step = Mathf.FloorToInt(_time * 12f);
                float a = trembleArtPixels * scale;
                float jx = Mathf.Round((Hash(step) - 0.5f) * 2f * a), jy = Mathf.Round((Hash(step + 97) - 0.5f) * 2f * a);
                _root.anchoredPosition = _home + new Vector2(jx, jy);
            }
            else _root.anchoredPosition = _home;
        }

        private static float Hash(int n)
        {
            n = (n << 13) ^ n;
            return ((n * (n * n * 15731 + 789221) + 1376312589) & 0x7fffffff) / 2147483647f;
        }
    }
}
