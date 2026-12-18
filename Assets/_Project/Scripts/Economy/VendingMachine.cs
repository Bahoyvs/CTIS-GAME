using System;
using System.Collections;
using CBuilding.Bosses;
using CBuilding.Core;
using CBuilding.Data;
using CBuilding.Enemies;
using CBuilding.Enemies.Spawning;
using CBuilding.Heroes;
using CBuilding.UI;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.Economy
{
    /// <summary>
    /// GS-2 shared economy + MVP boss summon (08-mvp-scope.md "Boss summon").
    ///
    /// FLOW: a hero at the machine holds Interact → their wallet is deposited into the
    /// team pool (only what the pool still needs). Pool full → Ready (no auto-summon, so
    /// the team can revive first). Holding Interact while Ready → server validates →
    /// RunFlowEvents.BossSummonStarted + countdown on every screen → fade → horde despawns
    /// and stops → whole team (Glitched included) teleports to the Roof arena → boss spawns
    /// at BossSpawnPoint (BossBase raises BossFightStarted) → fade in.
    ///
    /// AUTHORITY: pool, Ready and countdown are server-write NetworkVariables. Clients only
    /// send requests; the server re-validates (alive, in range, Ready).
    ///
    /// TRUST NOTE: wallets are owner-authoritative (PlayerEconomy), so the deposit amount is
    /// a client claim — the server can only clamp it. Overflow past the cost is refunded.
    ///
    /// SETUP: scene object with NetworkObject + trigger Collider (interaction range).
    /// The countdown/prompt UI builds itself (VendingSummonUI); no HUD wiring needed.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    public class VendingMachine : NetworkBehaviour
    {
        [Header("Economy")]
        [Tooltip("Pool total that triggers the section boss.")]
        [SerializeField, Min(1)] private int requiredPointsForBoss = 100;

        [Tooltip("Sanity cap per deposit RPC — wallets are client-side today (see trust note).")]
        [SerializeField, Min(1)] private int maxDepositPerCall = 500;

        [Tooltip("Reset pool + threshold automatically when the section changes " +
                 "(each section earns its own boss).")]
        [SerializeField] private bool resetOnSectionChange = true;

        [Header("Boss summon")]
        [Tooltip("Stage Boss prefab (must be in the NetworkPrefabs list).")]
        [SerializeField] private BossBase bossPrefab;

        [Tooltip("Where the boss spawns. Empty = the scene object named BossSpawnPoint.")]
        [SerializeField] private Transform bossSpawnPoint;

        [Tooltip("Roof arrival points, round-robin. Empty = a ring around the boss spawn point.")]
        [SerializeField] private Transform[] roofArrivalPoints = Array.Empty<Transform>();

        [Tooltip("Ring radius (m) around the boss spawn when no arrival points are set.")]
        [SerializeField, Min(1f)] private float arrivalRingRadius = 7f;

        [Tooltip("FloorSpawnNodeTag index of the Roof (0 Bodrum, 1 Zemin, 2 Kat 1, 3 Kat 2, 4 Çatı).")]
        [SerializeField] private int roofFloorIndex = 4;

        [Tooltip("Server range check (m) for deposit/summon requests; the trigger drives the prompt.")]
        [SerializeField, Min(0.5f)] private float interactRange = 3f;

        [SerializeField, Min(0f)] private float fadeOutDuration = 0.6f;
        [SerializeField, Min(0f)] private float blackHoldDuration = 0.5f;
        [SerializeField, Min(0f)] private float fadeInDuration = 0.6f;

        private readonly NetworkVariable<int> _netSharedPoints = new(
            0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        private readonly NetworkVariable<bool> _netThresholdReached = new(
            false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        // Server time (s) the countdown ends; 0 = not summoned. Stays set after the summon (machine spent).
        private readonly NetworkVariable<double> _netCountdownEnd = new(
            0d, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        /// <summary>Every peer: pool changed — (current, required). Drives the fill bar UI.</summary>
        public event Action<int, int> OnPointsChanged;

        /// <summary>Every peer: threshold state changed (true = Ready). UI/audio sting hook.</summary>
        public event Action<bool> OnThresholdStateChanged;

        /// <summary>
        /// SERVER-ONLY, once per section: pool is full → machine is Ready (summon still needs a hold).
        /// </summary>
        public event Action OnBossThresholdReached;

        public int SharedPixelPoints => _netSharedPoints.Value;
        public int RequiredPointsForBoss => requiredPointsForBoss;
        public bool ThresholdReached => _netThresholdReached.Value;

        /// <summary>Ready = pool full and not yet summoned (GDD "Ready" state).</summary>
        public bool IsReady => _netThresholdReached.Value && _netCountdownEnd.Value <= 0d;
        public bool IsSummoned => _netCountdownEnd.Value > 0d;

        /// <summary>Any peer: seconds left on the summon countdown, 0 when none is running.</summary>
        public float CountdownRemaining => IsSummoned && NetworkManager != null
            ? Mathf.Max(0f, (float)(_netCountdownEnd.Value - NetworkManager.ServerTime.Time))
            : 0f;

        /// <summary>Local peer: the local hero stands at the machine (prompt shown).</summary>
        public bool LocalHeroInRange { get; private set; }

        private InputSystem_Actions _input; // client-only
        private bool _summonRunning;        // server re-entrancy guard

        // ---------------------------------------------------------------- Lifecycle

        public override void OnNetworkSpawn()
        {
            _netSharedPoints.OnValueChanged += HandlePointsChanged;
            _netThresholdReached.OnValueChanged += HandleThresholdChanged;

            if (IsServer && resetOnSectionChange)
                SectionManager.OnSectionChanged += ServerHandleSectionChanged;

            if (IsClient)
            {
                _input = new InputSystem_Actions();
                _input.Player.Interact.performed += OnInteractPerformed; // "Hold" interaction
                _input.Player.Interact.Enable();
                new GameObject("VendingSummonUI").AddComponent<VendingSummonUI>().Bind(this);
            }

            // Initial paint for late joiners.
            OnPointsChanged?.Invoke(_netSharedPoints.Value, requiredPointsForBoss);
        }

        public override void OnNetworkDespawn()
        {
            _netSharedPoints.OnValueChanged -= HandlePointsChanged;
            _netThresholdReached.OnValueChanged -= HandleThresholdChanged;

            if (IsServer && resetOnSectionChange)
                SectionManager.OnSectionChanged -= ServerHandleSectionChanged;

            if (_input != null)
            {
                _input.Player.Interact.performed -= OnInteractPerformed;
                _input.Dispose();
                _input = null;
            }
        }

        private void HandlePointsChanged(int previous, int current) =>
            OnPointsChanged?.Invoke(current, requiredPointsForBoss);

        private void HandleThresholdChanged(bool previous, bool current) =>
            OnThresholdStateChanged?.Invoke(current);

        // ---------------------------------------------------------------- Client: prompt + requests

        private void OnTriggerEnter(Collider other)
        {
            BaseHero hero = other.GetComponentInParent<BaseHero>();
            if (hero != null && hero.IsOwner) LocalHeroInRange = true;
        }

        private void OnTriggerExit(Collider other)
        {
            BaseHero hero = other.GetComponentInParent<BaseHero>();
            if (hero != null && hero.IsOwner) LocalHeroInRange = false;
        }

        private void OnInteractPerformed(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
        {
            if (!LocalHeroInRange || IsSummoned) return;
            NetworkObject player = NetworkManager.LocalClient?.PlayerObject;
            if (player == null || !player.TryGetComponent(out BaseHero hero) || !hero.IsAlive) return;

            if (IsReady) { SummonRpc(); return; }

            // Deposit only what the pool still needs; PP stays useful for revives.
            if (!player.TryGetComponent(out PlayerEconomy economy)) return;
            int amount = Mathf.Min(economy.PixelPoints, requiredPointsForBoss - _netSharedPoints.Value);
            if (amount > 0 && economy.TrySpend(amount)) DepositRpc(amount);
        }

        /// <summary>Player interaction code (owner-side) calls this. Validation is server-side.</summary>
        public void DepositLocal(int amount) => DepositRpc(amount);

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        private void DepositRpc(int amount, RpcParams rpcParams = default)
        {
            if (amount <= 0) return;                             // never trust client ints
            amount = Mathf.Min(amount, maxDepositPerCall);       // sanity cap (see trust note)

            // Pool already full (race with a teammate): give back what didn't fit.
            int accepted = Mathf.Min(amount, requiredPointsForBoss - _netSharedPoints.Value);
            if (accepted < amount) RefundSender(rpcParams.Receive.SenderClientId, amount - Mathf.Max(0, accepted));
            if (accepted <= 0) return;

            _netSharedPoints.Value += accepted;

            if (_netSharedPoints.Value >= requiredPointsForBoss && !_netThresholdReached.Value)
            {
                _netThresholdReached.Value = true;
                OnBossThresholdReached?.Invoke();
            }
        }

        private void RefundSender(ulong clientId, int amount)
        {
            if (NetworkManager.ConnectedClients.TryGetValue(clientId, out NetworkClient c) &&
                c.PlayerObject != null && c.PlayerObject.TryGetComponent(out PlayerEconomy economy))
                economy.GrantPointsRpc(amount);
        }

        // ---------------------------------------------------------------- Server: summon

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        private void SummonRpc(RpcParams rpcParams = default)
        {
            if (_summonRunning || !IsReady) return;

            ulong senderId = rpcParams.Receive.SenderClientId;
            if (!NetworkManager.ConnectedClients.TryGetValue(senderId, out NetworkClient sender) ||
                sender.PlayerObject == null ||
                !sender.PlayerObject.TryGetComponent(out BaseHero hero) || !hero.IsAlive ||
                Vector3.Distance(hero.transform.position, transform.position) > interactRange)
            {
                Debug.LogWarning($"[VendingMachine] Rejected summon from client {senderId}.", this);
                return;
            }
            if (bossPrefab == null)
            {
                Debug.LogError("[VendingMachine] No boss prefab assigned.", this);
                return;
            }

            StartCoroutine(ServerRunSummon());
        }

        private IEnumerator ServerRunSummon()
        {
            _summonRunning = true;
            float countdown = MvpTuningSO.Current.BossSummonCountdown;
            _netCountdownEnd.Value = NetworkManager.ServerTime.Time + countdown;
            RunFlowEvents.RaiseBossSummonStarted();

            yield return new WaitForSeconds(countdown);

            FadeOutRpc(fadeOutDuration);
            yield return new WaitForSeconds(fadeOutDuration);

            ServerStopHorde();

            // shortcut: finds the arena by name so GameScene needs no edit; assign bossSpawnPoint once the scene is next touched.
            Transform spawn = bossSpawnPoint != null ? bossSpawnPoint : GameObject.Find("BossSpawnPoint")?.transform;
            Vector3 center = spawn != null ? spawn.position : transform.position;
            if (spawn == null) Debug.LogError("[VendingMachine] BossSpawnPoint not found; using the machine position.", this);

            // Teleport EVERY player, Glitched included (GDD).
            var clients = NetworkManager.ConnectedClientsList;
            for (int i = 0; i < clients.Count; i++)
            {
                if (clients[i].PlayerObject == null) continue;
                Vector3 pos = roofArrivalPoints.Length > 0 && roofArrivalPoints[i % roofArrivalPoints.Length] != null
                    ? roofArrivalPoints[i % roofArrivalPoints.Length].position
                    : center + Quaternion.Euler(0f, 360f * i / clients.Count, 0f) * Vector3.back * arrivalRingRadius;
                TeleportLocalHeroRpc(pos, RpcTarget.Single(clients[i].ClientId, RpcTargetUse.Temp));
            }

            yield return new WaitForSeconds(blackHoldDuration);

            // BossBase.OnNetworkSpawn raises RunFlowEvents.BossFightStarted.
            BossBase boss = Instantiate(bossPrefab, center, spawn != null ? spawn.rotation : Quaternion.identity);
            boss.NetworkObject.Spawn(true);

            FadeInRpc(fadeInDuration);
            _summonRunning = false;
        }

        /// <summary>Server: horde stops spawning and every non-boss enemy despawns.</summary>
        private void ServerStopHorde()
        {
            SpawnDirector director = SpawnDirector.Instance;
            if (director != null)
            {
                director.SetActiveFloor(roofFloorIndex);        // despawns the director's registered enemies
                director.ServerSetEncounterOverride(null);      // null encounter = no spawns
            }

            // Leftovers the director doesn't track (e.g. Fission splits).
            foreach (BaseEnemy enemy in FindObjectsByType<BaseEnemy>())
                if (enemy is not BossBase && enemy.NetworkObject != null && enemy.NetworkObject.IsSpawned)
                    enemy.NetworkObject.Despawn(true);
        }

        [Rpc(SendTo.Everyone)]
        private void FadeOutRpc(float duration) => ScreenFadeController.RequestFadeOut(duration);

        [Rpc(SendTo.Everyone)]
        private void FadeInRpc(float duration) => ScreenFadeController.RequestFadeIn(duration);

        /// <summary>Owning client warps its own hero (ClientNetworkTransform), as in FloorTransitionZone.</summary>
        [Rpc(SendTo.SpecifiedInParams)]
        private void TeleportLocalHeroRpc(Vector3 position, RpcParams rpcParams = default)
        {
            NetworkObject player = NetworkManager.LocalClient?.PlayerObject;
            if (player == null) return;

            CharacterController cc = player.GetComponent<CharacterController>();
            bool wasEnabled = cc != null && cc.enabled;
            if (wasEnabled) cc.enabled = false;
            player.transform.position = position;
            Physics.SyncTransforms();
            if (wasEnabled) cc.enabled = true;
            LocalHeroInRange = false; // warped colliders don't reliably fire OnTriggerExit
        }

        // ---------------------------------------------------------------- Section reset (SERVER)

        private void ServerHandleSectionChanged(int section) => ServerReset();

        /// <summary>Server-only. Fresh pool for a fresh section (or manual/debug reset).</summary>
        public void ServerReset()
        {
            if (!IsServer) return;
            _netSharedPoints.Value = 0;
            _netThresholdReached.Value = false;
            _netCountdownEnd.Value = 0d;
        }
    }
}
