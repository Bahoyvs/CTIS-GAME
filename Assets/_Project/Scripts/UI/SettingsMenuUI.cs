using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using CBuilding.Audio;

namespace CBuilding.UI
{
    /// <summary>
    /// Settings menu for every scene: Esc toggles it (MainMenu also gets a corner button).
    /// Created once by code and kept across scenes (no scene edits, same code-built UI
    /// pattern as RunResultsUI); uses each scene's EventSystem. The game is networked,
    /// so opening it does NOT pause time — HeroController just ignores input while open.
    ///
    /// Only settings the project already has:
    ///   Audio   — Master / Music volume (GameAudioSettings → mixer exposed params)
    ///   Display — Fullscreen, Resolution (Unity persists these itself), VSync (PlayerPrefs)
    /// Everything is saved on change; PlayerPrefs.Save() runs when the menu closes.
    /// </summary>
    public class SettingsMenuUI : MonoBehaviour
    {
        private const string MainMenuSceneName = "MainMenu";
        private const string VSyncKey = "cb_vsync";

        /// <summary>True while the menu is visible (gameplay input should be ignored).</summary>
        public static bool IsOpen { get; private set; }

        private GameObject _panel;
        private GameObject _openButton;
        private TMP_Text _fullscreenValue, _resolutionValue, _vsyncValue;
        private readonly List<Resolution> _resolutions = new();
        private int _resolutionIndex;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Create()
        {
            if (PlayerPrefs.HasKey(VSyncKey)) QualitySettings.vSyncCount = PlayerPrefs.GetInt(VSyncKey);
            var go = new GameObject(nameof(SettingsMenuUI));
            DontDestroyOnLoad(go);
            go.AddComponent<SettingsMenuUI>();
        }

        private void Awake()
        {
            BuildUI();
            SetOpen(false);
            SceneManager.activeSceneChanged += HandleSceneChanged;
            HandleSceneChanged(default, SceneManager.GetActiveScene());
        }

        private void OnDestroy()
        {
            SceneManager.activeSceneChanged -= HandleSceneChanged;
            IsOpen = false;
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                SetOpen(!IsOpen);
        }

        private void HandleSceneChanged(Scene _, Scene next)
        {
            SetOpen(false);
            _openButton.SetActive(next.name == MainMenuSceneName);
        }

        private void SetOpen(bool open)
        {
            if (!open && IsOpen) PlayerPrefs.Save();
            IsOpen = open;
            _panel.SetActive(open);
            if (open) RefreshDisplayValues();
        }

        // ---------------------------------------------------------------- Display settings

        private void RefreshDisplayValues()
        {
            _resolutions.Clear();
            foreach (Resolution r in Screen.resolutions)
                if (!_resolutions.Exists(x => x.width == r.width && x.height == r.height))
                    _resolutions.Add(r);
            _resolutionIndex = Mathf.Max(0, _resolutions.FindIndex(
                r => r.width == Screen.width && r.height == Screen.height));

            _fullscreenValue.text = Screen.fullScreen ? "On" : "Off";
            _resolutionValue.text = _resolutions.Count > 0
                ? $"{_resolutions[_resolutionIndex].width} x {_resolutions[_resolutionIndex].height}"
                : $"{Screen.width} x {Screen.height}";
            _vsyncValue.text = QualitySettings.vSyncCount > 0 ? "On" : "Off";
        }

        private void ToggleFullscreen()
        {
            Screen.fullScreen = !Screen.fullScreen;
            _fullscreenValue.text = Screen.fullScreen ? "On" : "Off"; // applied next frame
        }

        private void StepResolution(int dir)
        {
            if (_resolutions.Count == 0) return;
            _resolutionIndex = (_resolutionIndex + dir + _resolutions.Count) % _resolutions.Count;
            Resolution r = _resolutions[_resolutionIndex];
            Screen.SetResolution(r.width, r.height, Screen.fullScreenMode);
            _resolutionValue.text = $"{r.width} x {r.height}";
        }

        private void ToggleVSync()
        {
            QualitySettings.vSyncCount = QualitySettings.vSyncCount > 0 ? 0 : 1;
            PlayerPrefs.SetInt(VSyncKey, QualitySettings.vSyncCount);
            _vsyncValue.text = QualitySettings.vSyncCount > 0 ? "On" : "Off";
        }

        // ---------------------------------------------------------------- UI build

        private void BuildUI()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1100; // above HUD and RunResultsUI (1000)
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            gameObject.AddComponent<GraphicRaycaster>();

            _openButton = MakeButton(transform, "Settings", new Vector2(-150, -60), new Vector2(240, 70), () => SetOpen(true));
            var ort = (RectTransform)_openButton.transform;
            ort.anchorMin = ort.anchorMax = Vector2.one; // top-right corner

            // Full-screen dimmer (also eats clicks so nothing behind the menu is pressed).
            _panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            _panel.transform.SetParent(transform, false);
            var prt = (RectTransform)_panel.transform;
            prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one;
            prt.offsetMin = prt.offsetMax = Vector2.zero;
            _panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);

            var box = new GameObject("Box", typeof(RectTransform), typeof(Image));
            box.transform.SetParent(_panel.transform, false);
            ((RectTransform)box.transform).sizeDelta = new Vector2(960, 760);
            box.GetComponent<Image>().color = new Color(0.07f, 0.07f, 0.1f, 1f);
            Transform b = box.transform;

            MakeText(b, "SETTINGS", 64, new Vector2(0, 310), new Vector2(900, 90), TextAlignmentOptions.Center);

            MakeText(b, "AUDIO", 34, new Vector2(0, 210), new Vector2(840, 50), TextAlignmentOptions.Left).color = UIPalette.Shield;
            MakeSliderRow(b, "Master Volume", 140, GameAudioSettings.Master, v => GameAudioSettings.Master = v);
            MakeSliderRow(b, "Music Volume", 70, GameAudioSettings.Music, v => GameAudioSettings.Music = v);

            MakeText(b, "DISPLAY", 34, new Vector2(0, -10), new Vector2(840, 50), TextAlignmentOptions.Left).color = UIPalette.Shield;
            _fullscreenValue = MakeStepperRow(b, "Fullscreen", -80, _ => ToggleFullscreen());
            _resolutionValue = MakeStepperRow(b, "Resolution", -150, StepResolution);
            _vsyncValue = MakeStepperRow(b, "VSync", -220, _ => ToggleVSync());

            MakeButton(b, "Close  (Esc)", new Vector2(0, -320), new Vector2(360, 70), () => SetOpen(false));
        }

        private void MakeSliderRow(Transform parent, string label, float y, float value, UnityEngine.Events.UnityAction<float> onChange)
        {
            MakeText(parent, label, 30, new Vector2(-220, y), new Vector2(400, 50), TextAlignmentOptions.Left);
            TMP_Text pct = MakeText(parent, "", 30, new Vector2(400, y), new Vector2(110, 50), TextAlignmentOptions.Right);

            var go = new GameObject(label + " Slider", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(380, 24);
            rt.anchoredPosition = new Vector2(150, y);

            MakeRect(go.transform, "Background", new Color(0.2f, 0.2f, 0.25f));
            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            Fill((RectTransform)fillArea.transform);
            Image fill = MakeRect(fillArea.transform, "Fill", UIPalette.Shield);
            var handleArea = new GameObject("Handle Area", typeof(RectTransform));
            handleArea.transform.SetParent(go.transform, false);
            Fill((RectTransform)handleArea.transform);
            Image handle = MakeRect(handleArea.transform, "Handle", Color.white);
            handle.rectTransform.sizeDelta = new Vector2(24, 16); // 16 = extra height over the 24 px track

            var slider = go.AddComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.value = value;
            pct.text = Mathf.RoundToInt(value * 100f) + "%";
            slider.onValueChanged.AddListener(v => { onChange(v); pct.text = Mathf.RoundToInt(v * 100f) + "%"; });
        }

        /// <summary>Label + "&lt; value &gt;" row; arrows call onStep(-1/+1). Returns the value text.</summary>
        private TMP_Text MakeStepperRow(Transform parent, string label, float y, System.Action<int> onStep)
        {
            MakeText(parent, label, 30, new Vector2(-220, y), new Vector2(400, 50), TextAlignmentOptions.Left);
            MakeButton(parent, "<", new Vector2(10, y), new Vector2(60, 50), () => onStep(-1));
            TMP_Text value = MakeText(parent, "", 30, new Vector2(200, y), new Vector2(300, 50), TextAlignmentOptions.Center);
            MakeButton(parent, ">", new Vector2(390, y), new Vector2(60, 50), () => onStep(1));
            return value;
        }

        private static TMP_Text MakeText(Transform parent, string text, float size, Vector2 pos, Vector2 box, TextAlignmentOptions align)
        {
            var go = new GameObject(text, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = box;
            rt.anchoredPosition = pos;
            var t = go.AddComponent<TextMeshProUGUI>();
            t.text = text;
            t.fontSize = size;
            t.alignment = align;
            return t;
        }

        private static GameObject MakeButton(Transform parent, string label, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            go.GetComponent<Image>().color = new Color(0.15f, 0.15f, 0.2f, 1f);
            go.GetComponent<Button>().onClick.AddListener(onClick);

            TMP_Text t = MakeText(go.transform, label, 30, Vector2.zero, Vector2.zero, TextAlignmentOptions.Center);
            Fill(t.rectTransform);
            return go;
        }

        private static Image MakeRect(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Fill((RectTransform)go.transform);
            var img = go.GetComponent<Image>();
            img.color = color;
            return img;
        }

        private static void Fill(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }
}
