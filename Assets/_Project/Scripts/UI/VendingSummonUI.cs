using CBuilding.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CBuilding.UI
{
    /// <summary>
    /// Vending Machine prompt (local hero at the machine) + boss summon countdown (every screen).
    /// Not placed in a scene: VendingMachine.OnNetworkSpawn creates one per client and builds the
    /// UI from code (same as RunResultsUI), so GameScene needs no edit.
    /// </summary>
    public class VendingSummonUI : MonoBehaviour
    {
        private VendingMachine _machine;
        private TMP_Text _prompt;
        private TMP_Text _countdown;
        private string _key = "F";

        public void Bind(VendingMachine machine) => _machine = machine;

        private void Start()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 900; // over the HUD, under RunResultsUI
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            _prompt = MakeText("Prompt", 30, new Vector2(0, -300));
            _countdown = MakeText("Countdown", 72, new Vector2(0, 250));

            var input = new InputSystem_Actions(); // only to read the binding label
            string label = input.Player.Interact.GetBindingDisplayString(
                InputBinding.MaskByGroup("Keyboard&Mouse"));
            input.Dispose();
            if (!string.IsNullOrWhiteSpace(label)) _key = label.ToUpperInvariant();
        }

        private void Update()
        {
            if (_machine == null) { Destroy(gameObject); return; } // machine despawned

            float left = _machine.CountdownRemaining;
            _countdown.text = left > 0f ? $"WALL WEAVER IN {Mathf.CeilToInt(left)}" : "";

            if (!_machine.LocalHeroInRange || _machine.IsSummoned) { _prompt.text = ""; return; }
            _prompt.text = _machine.IsReady
                ? $"<color=#{ColorUtility.ToHtmlStringRGB(UIPalette.LedReady)}>READY</color>\nHOLD [{_key}] TO SUMMON THE BOSS"
                : $"{_machine.SharedPixelPoints} / {_machine.RequiredPointsForBoss} PP\nHOLD [{_key}] TO DEPOSIT";
        }

        private TMP_Text MakeText(string name, float size, Vector2 pos)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(transform, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(1400, size * 3f);
            rt.anchoredPosition = pos;
            var t = go.AddComponent<TextMeshProUGUI>();
            t.fontSize = size;
            t.alignment = TextAlignmentOptions.Center;
            t.raycastTarget = false;
            return t;
        }
    }
}
