using CBuilding.Network;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CBuilding.UI.Results
{
    /// <summary>
    /// MVP sonuç ekranı: Demo Complete (boss yenildi) / Game Over (wipe). Saf sunum;
    /// otorite NetworkGameManager'da (State + RunVictory).
    /// Host "Return to Lobby" ile herkesi LobbyScene'e taşır; herkes "Main Menu" ile çıkabilir.
    /// Host koparsa istemciyi ana menüye döndürür.
    ///
    /// Sahneye yerleştirilmez: NetworkGameManager.OnNetworkSpawn her peer'da oluşturur
    /// ve UI'ını koddan kurar (GameScene'e dokunmadan). Sahnedeki EventSystem'i kullanır.
    /// </summary>
    public class RunResultsUI : MonoBehaviour
    {
        private const string LobbySceneName = "LobbyScene";
        private const string MainMenuSceneName = "MainMenu";

        private GameObject _panel;
        private TMP_Text _title;
        private TMP_Text _subtitle;
        private GameObject _lobbyButton;
        private bool _leaving;

        private void Start()
        {
            BuildUI();
            _panel.SetActive(false);

            var gm = NetworkGameManager.Instance;
            if (gm != null)
            {
                gm.OnSessionStateChanged += HandleStateChanged;
                if (gm.State == NetworkGameManager.SessionState.RunComplete) Show(gm.RunVictory);
            }

            if (NetworkManager.Singleton != null)
                NetworkManager.Singleton.OnClientStopped += HandleClientStopped;
        }

        private void OnDestroy()
        {
            if (NetworkGameManager.Instance != null)
                NetworkGameManager.Instance.OnSessionStateChanged -= HandleStateChanged;
            if (NetworkManager.Singleton != null)
                NetworkManager.Singleton.OnClientStopped -= HandleClientStopped;
        }

        private void HandleStateChanged(NetworkGameManager.SessionState _, NetworkGameManager.SessionState current)
        {
            if (current == NetworkGameManager.SessionState.RunComplete)
                Show(NetworkGameManager.Instance.RunVictory);
            else
                _panel.SetActive(false);
        }

        private void Show(bool victory)
        {
            _title.text = victory ? "DEMO COMPLETE" : "GAME OVER";
            _title.color = victory ? UIPalette.LedReady : UIPalette.Health;
            bool isHost = NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer;
            _subtitle.text = victory ? "Wall Weaver defeated." : "The whole team fell.";
            if (!isHost) _subtitle.text += "\nWaiting for host to return to lobby...";
            _lobbyButton.SetActive(isHost);
            _panel.SetActive(true);
        }

        // ---------------------------------------------------------------- Buttons

        /// <summary>HOST: session'ı Lobby'ye çevirir, LobbyScene'i herkes için network-load eder.</summary>
        private void ReturnToLobby()
        {
            var nm = NetworkManager.Singleton;
            if (nm == null || !nm.IsServer) return;
            NetworkGameManager.Instance?.ResetToLobby();
            nm.SceneManager.LoadScene(LobbySceneName, LoadSceneMode.Single);
        }

        private void LeaveToMainMenu()
        {
            _leaving = true;
            NetworkManager.Singleton?.Shutdown();
            SceneManager.LoadScene(MainMenuSceneName);
        }

        /// <summary>Host kapandı / bağlantı koptu: run sırasında istemciyi ana menüye döndür.</summary>
        private void HandleClientStopped(bool wasHost)
        {
            if (_leaving) return;
            _leaving = true;
            SceneManager.LoadScene(MainMenuSceneName);
        }

        // ---------------------------------------------------------------- UI build

        private void BuildUI()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000; // HUD'un üstünde
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            gameObject.AddComponent<GraphicRaycaster>();

            _panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            _panel.transform.SetParent(transform, false);
            Stretch(_panel.GetComponent<RectTransform>());
            _panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.85f);

            _title = MakeText("Title", 96, new Vector2(0, 160));
            _subtitle = MakeText("Subtitle", 36, new Vector2(0, 40));
            _lobbyButton = MakeButton("Return to Lobby", new Vector2(0, -100), ReturnToLobby);
            MakeButton("Main Menu", new Vector2(0, -200), LeaveToMainMenu);
        }

        private TMP_Text MakeText(string name, float size, Vector2 pos)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(_panel.transform, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(1400, size * 2.5f);
            rt.anchoredPosition = pos;
            var t = go.AddComponent<TextMeshProUGUI>();
            t.fontSize = size;
            t.alignment = TextAlignmentOptions.Center;
            return t;
        }

        private GameObject MakeButton(string label, Vector2 pos, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(_panel.transform, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(420, 80);
            rt.anchoredPosition = pos;
            go.GetComponent<Image>().color = new Color(0.15f, 0.15f, 0.2f, 1f);
            go.GetComponent<Button>().onClick.AddListener(onClick);

            var text = new GameObject("Label", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            text.transform.SetParent(go.transform, false);
            Stretch(text.rectTransform);
            text.text = label;
            text.fontSize = 32;
            text.alignment = TextAlignmentOptions.Center;
            return go;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }
}
