using System.Collections;
using System.Collections.Generic;
using CBuilding.Bosses;
using CBuilding.Enemies.Spawning;
using CBuilding.Heroes.Bahadir;
using CBuilding.StatusEffects;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Bahadır's Ultimate (Rootkit → Root Access) visuals.
    /// The hack (a rooted channel on the spawn zone or Stage Boss under the cursor):
    ///   - R-01: cables burrow out from under his feet, then pulse while he channels;
    ///   - R-02: the hack link from him to the target; R-03: the progress ring over his head;
    ///   - R-04: while he is Stunned the hack pauses: the link and the ring turn red and the ring
    ///     stops filling (read from his replicated Stun flag, so every peer sees it);
    ///   - R-05: his death cancels it: the link snaps and the ring shatters;
    ///   - R-06 / R-07: a hacked spawn zone bursts, then carries the infected overlay while it lasts.
    /// A hacked Stage Boss (from its replicated cancels-left count):
    ///   - R-08: the lattice over it and the broken padlock with pips for the cancels left;
    ///   - R-09: each cancelled cast is deleted with a glitch shatter and a damage burst.
    /// Root Access (BahadirRootAccess.IsActive):
    ///   - R-10 entering, R-11 the aura on him, R-12 the two orbiting Firewalls, R-13 a Firewall
    ///     blocking a projectile, R-14 the end; F-06..F-08 the teleport Roll (depart, line, arrive).
    /// Ally speed during Root Access (amber streaks) is on BahadirNetworkSyncVfx.
    /// </summary>
    public class BahadirUltimateVfx : NetworkBehaviour
    {
        [Header("R-01 roots")]
        [SerializeField] private PixelFxSprite rootInFx;
        [SerializeField] private PixelFxSprite rootedFx;

        [Header("R-02 / R-04 link (tiled)")]
        [SerializeField] private PixelFxSprite linkFx;
        [SerializeField] private PixelFxSprite linkPausedFx;
        [Tooltip("Where the link starts on him, above his feet.")]
        [SerializeField] private float linkHeight = 0.45f;
        [Tooltip("Where it ends on a spawn node, above the node's ground.")]
        [SerializeField] private float nodeHeight = 0.2f;

        [Header("R-03 / R-04 progress ring")]
        [SerializeField] private Sprite[] ringFrames;
        [SerializeField] private Sprite[] ringPausedFrames;
        [SerializeField] private float ringHeight = 1.7f;

        [Header("R-05 / R-06 / R-07")]
        [SerializeField] private PixelFxSprite cancelFx;
        [SerializeField] private PixelFxSprite zoneCompleteFx;
        [SerializeField] private PixelFxSprite zoneInfectedFx;

        [Header("R-08 / R-09 hacked boss")]
        [SerializeField] private PixelFxSprite bossLatticeFx;
        [Tooltip("boss-padlock: frame 0 = two pips, 1 = one, 2 = none.")]
        [SerializeField] private Sprite[] padlockFrames;
        [SerializeField] private PixelFxSprite bossCastCancelFx;
        [Tooltip("The lattice art covers a body this tall (world units) at scale 1.")]
        [SerializeField] private float latticeBodyHeight = 1.75f;
        [SerializeField] private float padlockAboveHead = 0.35f;
        [SerializeField] private float padlockScale = 2f;

        [Header("R-10..R-14 Root Access")]
        [SerializeField] private PixelFxSprite rootAccessEnterFx;
        [SerializeField] private PixelFxSprite rootAccessAuraFx;
        [SerializeField] private PixelFxSprite rootAccessEndFx;
        [SerializeField] private PixelFxSprite firewallFx;
        [SerializeField] private PixelFxSprite firewallBlockFx;
        [SerializeField] private float firewallHeight = 0.5f;
        [SerializeField] private float firewallScale = 2f;

        [Header("F-06..F-08 teleport Roll")]
        [SerializeField] private PixelFxSprite teleportDepartFx;
        [SerializeField] private PixelFxSprite teleportArriveFx;
        [Tooltip("Tiled, one-shot.")]
        [SerializeField] private PixelFxSprite teleportPathFx;

        [Tooltip("His feet are this far below his body sprite's centre.")]
        [SerializeField] private float feetBelowBody = 0.44f;
        [Tooltip("Ground effects are camera-facing quads: pull them this far towards the camera so the floor doesn't cut them.")]
        [SerializeField] private float liftTowardsCamera = 1.5f;

        private StatusEffectController _status;
        private BahadirRootAccess _rootAccess;

        // the hack
        private Coroutine _channel;
        private readonly List<GameObject> _live = new();
        private Vector3 _target;
        private BossBase _targetBoss;

        // hacked zones and boss (drawn by one Bahadır per peer)
        private readonly Dictionary<SpawnNode, GameObject> _zones = new();
        private float _zoneScan;
        private PixelFxSprite _lattice;
        private SpriteRenderer _padlock;
        private BossBase _latticeBoss;

        // Root Access
        private bool _rootAccessOn;
        private PixelFxSprite _aura;
        private readonly List<PixelFxSprite> _firewalls = new();

        private void Awake()
        {
            _status = GetComponent<StatusEffectController>();
            _rootAccess = GetComponent<BahadirRootAccess>();
        }

        public override void OnNetworkSpawn()
        {
            _rootAccessOn = _rootAccess != null && _rootAccess.IsActive;
            if (_rootAccessOn) StartRootAccessVisuals(false);
            if (!IsServer) return;
            BahadirUltimateRuntime.OnRootkitStarted += HandleStarted;
            BahadirUltimateRuntime.OnRootkitEnded += HandleEnded;
            BossBase.OnHackedCastCancelled += HandleCastCancelled;
            BahadirRootAccess.OnFirewallBlocked += HandleBlocked;
            BahadirRootAccess.OnTeleported += HandleTeleported;
        }

        public override void OnNetworkDespawn()
        {
            BahadirUltimateRuntime.OnRootkitStarted -= HandleStarted;
            BahadirUltimateRuntime.OnRootkitEnded -= HandleEnded;
            BossBase.OnHackedCastCancelled -= HandleCastCancelled;
            BahadirRootAccess.OnFirewallBlocked -= HandleBlocked;
            BahadirRootAccess.OnTeleported -= HandleTeleported;
            StopChannel();
            StopRootAccessVisuals();
            foreach (var z in _zones.Values) if (z != null) Destroy(z);
            _zones.Clear();
            ClearBoss();
        }

        // ---------------- server → everyone ----------------

        private void HandleStarted(GameObject caster, float seconds, List<Vector3> targets)
        {
            if (caster == gameObject && targets.Count > 0) StartRpc(seconds, targets[0]);
        }

        private void HandleEnded(GameObject caster, bool completed)
        {
            if (caster == gameObject) EndRpc(completed);
        }

        private void HandleBlocked(GameObject caster, Vector3 at)
        {
            if (caster == gameObject) PlayRpc(0, at, Vector3.zero);
        }

        private void HandleTeleported(GameObject caster, Vector3 from, Vector3 to)
        {
            if (caster == gameObject) PlayRpc(1, from, to);
        }

        // A boss's cancelled cast doesn't say who hacked it: the lowest-id Bahadır tells everyone.
        private void HandleCastCancelled(BossBase boss, int left)
        {
            if (boss != null && IsDrawer()) CastCancelledRpc(new NetworkObjectReference(boss.NetworkObject));
        }

        [Rpc(SendTo.Everyone)]
        private void PlayRpc(byte what, Vector3 a, Vector3 b)
        {
            if (what == 0) { PixelFxSprite.Spawn(firewallBlockFx, a, Vector3.zero); return; }

            // teleport: positions are his transform's; his feet sit the same offset below
            Vector3 offset = Feet() - transform.position;
            Vector3 from = a + offset, to = b + offset;
            if (teleportPathFx != null)
            {
                var path = Ground(Instantiate(teleportPathFx, from, Quaternion.identity));
                path.transform.position = VfxBodies.Lift(from, liftTowardsCamera);
                VfxBodies.StretchTiled(path, to - from);
            }
            PixelFxSprite.Spawn(teleportDepartFx, from, Vector3.zero);
            PixelFxSprite.Spawn(teleportArriveFx, to, Vector3.zero);
        }

        [Rpc(SendTo.Everyone)]
        private void CastCancelledRpc(NetworkObjectReference bossRef)
        {
            if (!bossRef.TryGet(out NetworkObject no) || bossCastCancelFx == null) return;
            var body = VfxBodies.BodyOf(no.gameObject);
            var fx = PixelFxSprite.Spawn(bossCastCancelFx, VfxBodies.Centre(body, no.transform), Vector3.zero);
            if (fx != null) fx.transform.localScale = Vector3.one * Mathf.Clamp(Mathf.Round(VfxBodies.Height(body) / 1.5f), 1f, 3f);
        }

        // ---------------- the hack ----------------

        [Rpc(SendTo.Everyone)]
        private void StartRpc(float seconds, Vector3 target)
        {
            StopChannel();
            _target = target;
            var boss = BossBase.Active;
            Vector3 d = boss != null ? boss.transform.position - target : Vector3.one;
            d.y = 0f;
            _targetBoss = boss != null && d.sqrMagnitude < 0.25f ? boss : null;
            _channel = StartCoroutine(ChannelRoutine(seconds));
        }

        [Rpc(SendTo.Everyone)]
        private void EndRpc(bool completed)
        {
            Vector3 ring = Feet() + Vector3.up * ringHeight;
            Vector3 linkEnd = LinkTo();
            StopChannel();
            if (completed)
            {
                if (_targetBoss == null) Ground(PixelFxSprite.Spawn(zoneCompleteFx, _target, Vector3.zero));
                // a hacked boss shows its lattice from the replicated cancels-left count
            }
            else
            {
                // the cancel sprite has its ring 16 px (a quarter unit) right of its pivot
                var cam = Camera.main;
                Vector3 right = cam != null ? cam.transform.right : Vector3.right;
                PixelFxSprite.Spawn(cancelFx, ring - right * 0.25f, Vector3.zero);
                PixelFxSprite.Spawn(cancelFx, Vector3.Lerp(LinkFrom(), linkEnd, 0.5f), Vector3.zero);
            }
            _targetBoss = null;
        }

        private IEnumerator ChannelRoutine(float seconds)
        {
            var rootIn = Ground(PixelFxSprite.Spawn(rootInFx, Feet(), Vector3.zero));
            if (rootIn != null) _live.Add(rootIn.gameObject);

            PixelFxSprite link = linkFx != null ? Instantiate(linkFx) : null;
            PixelFxSprite linkPaused = linkPausedFx != null ? Instantiate(linkPausedFx) : null;
            if (link != null) _live.Add(link.gameObject);
            if (linkPaused != null) { _live.Add(linkPaused.gameObject); linkPaused.gameObject.SetActive(false); }

            SpriteRenderer ring = null;
            if (ringFrames != null && ringFrames.Length > 0)
            {
                var go = new GameObject("RootkitRing");
                ring = go.AddComponent<SpriteRenderer>();
                if (linkFx != null && linkFx.TryGetComponent(out SpriteRenderer lr)) ring.sharedMaterial = lr.sharedMaterial;
                ring.sortingOrder = 100;
                _live.Add(go);
            }

            float progress = 0f, start = Time.time;
            PixelFxSprite rooted = null;
            // the server ends it; the time cap is only a safety net (a Stun can stretch it)
            while (Time.time - start < seconds + 30f)
            {
                bool paused = _status != null && _status.IsStunned;
                if (!paused) progress += Time.deltaTime;
                float t = Time.time - start;

                if (rooted == null && rootedFx != null && (rootIn == null || t >= 0.45f))
                {
                    if (rootIn != null) Destroy(rootIn.gameObject);
                    rooted = Ground(Instantiate(rootedFx));
                    _live.Add(rooted.gameObject);
                }
                Vector3 feet = Feet();
                if (rooted != null) rooted.transform.position = Lift(feet);

                Vector3 from = LinkFrom(), d = LinkTo() - from;
                var shown = paused && linkPaused != null ? linkPaused : link;
                var hidden = shown == link ? linkPaused : link;
                if (hidden != null && hidden.gameObject.activeSelf) hidden.gameObject.SetActive(false);
                if (shown != null)
                {
                    if (!shown.gameObject.activeSelf) shown.gameObject.SetActive(true);
                    shown.transform.position = from;
                    VfxBodies.StretchTiled(shown, d);
                }

                if (ring != null)
                {
                    var frames = paused && ringPausedFrames != null && ringPausedFrames.Length > 0 ? ringPausedFrames : ringFrames;
                    int n = frames.Length;
                    ring.sprite = frames[Mathf.Clamp(Mathf.FloorToInt(progress / Mathf.Max(0.01f, seconds) * (n - 1)), 0, n - 1)];
                    ring.transform.position = feet + Vector3.up * ringHeight;
                    var cam = Camera.main;
                    if (cam != null) ring.transform.rotation = cam.transform.rotation;
                }
                yield return null;
            }
            StopChannel();
        }

        private void StopChannel()
        {
            if (_channel != null) { StopCoroutine(_channel); _channel = null; }
            foreach (var g in _live) if (g != null) Destroy(g);
            _live.Clear();
        }

        private Vector3 LinkTo()
        {
            if (_targetBoss != null)
            {
                var body = VfxBodies.BodyOf(_targetBoss.gameObject);
                return VfxBodies.Centre(body, _targetBoss.transform);
            }
            return _target + Vector3.up * nodeHeight;
        }

        // ---------------- Root Access ----------------

        private void StartRootAccessVisuals(bool withEntrance)
        {
            if (withEntrance) PixelFxSprite.Spawn(rootAccessEnterFx, Feet(), Vector3.zero);
            if (rootAccessAuraFx != null && _aura == null) _aura = Instantiate(rootAccessAuraFx, Feet(), Quaternion.identity);
            if (firewallFx != null && _rootAccess != null)
                for (int i = _firewalls.Count; i < _rootAccess.FirewallCount; i++)
                {
                    var fw = Instantiate(firewallFx);
                    fw.transform.localScale = Vector3.one * firewallScale;
                    _firewalls.Add(fw);
                }
        }

        private void StopRootAccessVisuals()
        {
            if (_aura != null) { Destroy(_aura.gameObject); _aura = null; }
            foreach (var fw in _firewalls) if (fw != null) Destroy(fw.gameObject);
            _firewalls.Clear();
        }

        private void UpdateRootAccess()
        {
            bool on = _rootAccess != null && _rootAccess.IsActive;
            if (on != _rootAccessOn)
            {
                _rootAccessOn = on;
                if (on) StartRootAccessVisuals(true);
                else
                {
                    StopRootAccessVisuals();
                    PixelFxSprite.Spawn(rootAccessEndFx, Feet(), Vector3.zero);
                }
            }
            if (!on) return;

            Vector3 feet = Feet();
            if (_aura != null) _aura.transform.position = feet;

            var cam = Camera.main;
            for (int i = 0; i < _firewalls.Count; i++)
            {
                if (_firewalls[i] == null) continue;
                Vector3 p = _rootAccess.FirewallPosition(i);
                p.y = feet.y + firewallHeight;
                _firewalls[i].transform.position = p;
                // behind him on the far half of the orbit
                if (cam != null) VfxBodies.SetOrder(_firewalls[i], Vector3.Dot(p - feet, cam.transform.forward) > 0f ? -1 : 100);
            }
        }

        // ---------------- hacked zones and boss, on every peer ----------------

        // One Bahadır per peer draws every hacked zone and boss: the lowest network id.
        private bool IsDrawer()
        {
            foreach (var other in FindObjectsByType<BahadirUltimateVfx>(FindObjectsSortMode.None))
                if (other != this && other.IsSpawned && other.NetworkObjectId < NetworkObjectId) return false;
            return true;
        }

        private void Update()
        {
            if (!IsSpawned) return;
            UpdateRootAccess();

            _zoneScan -= Time.deltaTime;
            if (_zoneScan <= 0f)
            {
                _zoneScan = 0.25f;
                bool mine = IsDrawer();
                ScanZones(mine);
                if (!mine) ClearBoss();
            }
            UpdateBoss();
        }

        private void ScanZones(bool mine)
        {
            if (zoneInfectedFx == null) return;
            foreach (var node in FindObjectsByType<SpawnNode>(FindObjectsSortMode.None))
            {
                bool want = mine && node.IsSpawned && node.IsHacked;
                _zones.TryGetValue(node, out var have);
                if (want && have == null)
                    _zones[node] = Ground(PixelFxSprite.Spawn(zoneInfectedFx, node.transform.position, Vector3.zero)).gameObject;
                else if (!want && have != null) { Destroy(have); _zones.Remove(node); }
            }
            var gone = new List<SpawnNode>();
            foreach (var kv in _zones) if (kv.Key == null) { if (kv.Value != null) Destroy(kv.Value); gone.Add(kv.Key); }
            foreach (var k in gone) _zones.Remove(k);
        }

        private void UpdateBoss()
        {
            if (!IsDrawer()) return;
            var boss = BossBase.Active;
            int left = boss != null && boss.IsSpawned ? boss.HackedCancelsLeft : 0;
            if (left <= 0 || boss != _latticeBoss)
            {
                if (_latticeBoss != null) EndBoss();
                if (left <= 0) return;
            }

            var body = VfxBodies.BodyOf(boss.gameObject);
            if (_lattice == null && bossLatticeFx != null)
            {
                _lattice = Instantiate(bossLatticeFx);
                _lattice.transform.localScale = Vector3.one * Mathf.Max(1f, Mathf.Round(VfxBodies.Height(body) / latticeBodyHeight * 2f) / 2f);
            }
            if (_padlock == null && padlockFrames != null && padlockFrames.Length > 0)
            {
                var go = new GameObject("HackedPadlock");
                _padlock = go.AddComponent<SpriteRenderer>();
                if (bossLatticeFx != null && bossLatticeFx.TryGetComponent(out SpriteRenderer lr)) _padlock.sharedMaterial = lr.sharedMaterial;
                _padlock.sortingOrder = 101;
                go.transform.localScale = Vector3.one * padlockScale;
            }
            _latticeBoss = boss;

            Vector3 feet = VfxBodies.Feet(body, boss.transform);
            if (_lattice != null) _lattice.transform.position = feet;
            if (_padlock != null)
            {
                _padlock.sprite = padlockFrames[Mathf.Clamp(2 - left, 0, padlockFrames.Length - 1)];
                _padlock.transform.position = VfxBodies.Top(body, boss.transform) + Vector3.up * padlockAboveHead;
                var cam = Camera.main;
                if (cam != null) _padlock.transform.rotation = cam.transform.rotation;
            }
        }

        // the hack ran out: the padlock shows no pips for a moment, then goes
        private void EndBoss()
        {
            if (_lattice != null) Destroy(_lattice.gameObject);
            _lattice = null;
            if (_padlock != null)
            {
                if (padlockFrames != null && padlockFrames.Length > 2) _padlock.sprite = padlockFrames[2];
                Destroy(_padlock.gameObject, 0.4f);
            }
            _padlock = null;
            _latticeBoss = null;
        }

        private void ClearBoss()
        {
            if (_lattice != null) Destroy(_lattice.gameObject);
            if (_padlock != null) Destroy(_padlock.gameObject);
            _lattice = null;
            _padlock = null;
            _latticeBoss = null;
        }

        // ---------------- helpers ----------------

        private Vector3 Feet()
        {
            var t = transform.Find("Sprite");
            return t != null ? t.position - t.up * feetBelowBody : transform.position;
        }

        private Vector3 LinkFrom() => Feet() + Vector3.up * linkHeight;

        private Vector3 Lift(Vector3 p) => VfxBodies.Lift(p, liftTowardsCamera);

        /// <summary>Ground effects draw under bodies and are lifted off the floor.</summary>
        private PixelFxSprite Ground(PixelFxSprite fx)
        {
            if (fx == null) return null;
            if (fx.TryGetComponent(out SpriteRenderer r)) r.sortingOrder = -1;
            fx.transform.position = Lift(fx.transform.position);
            return fx;
        }
    }
}
