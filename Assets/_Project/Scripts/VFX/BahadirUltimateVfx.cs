using System.Collections;
using System.Collections.Generic;
using CBuilding.Enemies.Spawning;
using CBuilding.Heroes.Bahadir;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Bahadır's Ultimate (Rootkit) visuals, for what the ability does today: a rooted channel
    /// that hacks the spawn nodes around him.
    ///   - R-01: cables burrow out from under his feet, then pulse while he channels;
    ///   - R-02: a hack link from him to every hackable spawn node in range;
    ///   - R-03: a progress ring over his head, frame picked by channel progress;
    ///   - R-05: when the channel is interrupted, the links snap and the ring shatters;
    ///   - R-06: a clean finish bursts over each hacked node;
    ///   - R-07: hacked nodes carry the infected-zone overlay while their hack lasts (read from the
    ///     replicated SpawnNode.IsHacked on every peer).
    /// R-04 (paused) and R-08..R-14 (boss hack, Root Access, Firewalls) have prefabs but no hook:
    /// those mechanics don't exist yet. A stun currently cancels the channel, so it plays R-05.
    /// </summary>
    public class BahadirUltimateVfx : NetworkBehaviour
    {
        [Header("R-01 roots")]
        [SerializeField] private PixelFxSprite rootInFx;
        [SerializeField] private PixelFxSprite rootedFx;

        [Header("R-02 link (tiled)")]
        [SerializeField] private PixelFxSprite linkFx;
        [Tooltip("Where the link starts on him, above his feet.")]
        [SerializeField] private float linkHeight = 0.45f;
        [Tooltip("Where it ends on a node, above the node's ground.")]
        [SerializeField] private float nodeHeight = 0.2f;

        [Header("R-03 progress ring")]
        [SerializeField] private Sprite[] ringFrames;
        [SerializeField] private float ringHeight = 1.7f;

        [Header("R-05 / R-06 / R-07")]
        [SerializeField] private PixelFxSprite cancelFx;
        [SerializeField] private PixelFxSprite zoneCompleteFx;
        [SerializeField] private PixelFxSprite zoneInfectedFx;

        [Tooltip("His feet are this far below his body sprite's centre.")]
        [SerializeField] private float feetBelowBody = 0.44f;
        [Tooltip("Ground effects are camera-facing quads: pull them this far towards the camera so the floor doesn't cut them.")]
        [SerializeField] private float liftTowardsCamera = 1.5f;

        private Coroutine _channel;
        private readonly List<GameObject> _live = new();
        private readonly List<Vector3> _targets = new();
        private readonly Dictionary<SpawnNode, GameObject> _zones = new();
        private float _zoneScan;

        public override void OnNetworkSpawn()
        {
            if (!IsServer) return;
            BahadirUltimateRuntime.OnRootkitStarted += HandleStarted;
            BahadirUltimateRuntime.OnRootkitEnded += HandleEnded;
        }

        public override void OnNetworkDespawn()
        {
            BahadirUltimateRuntime.OnRootkitStarted -= HandleStarted;
            BahadirUltimateRuntime.OnRootkitEnded -= HandleEnded;
            StopChannel();
            foreach (var z in _zones.Values) if (z != null) Destroy(z);
            _zones.Clear();
        }

        private void HandleStarted(GameObject caster, float seconds, List<Vector3> nodes)
        {
            if (caster == gameObject) StartRpc(seconds, nodes.ToArray());
        }

        private void HandleEnded(GameObject caster, bool completed)
        {
            if (caster == gameObject) EndRpc(completed);
        }

        // ---------------- the channel ----------------

        [Rpc(SendTo.Everyone)]
        private void StartRpc(float seconds, Vector3[] nodes)
        {
            StopChannel();
            _targets.Clear();
            _targets.AddRange(nodes);
            _channel = StartCoroutine(ChannelRoutine(seconds));
        }

        [Rpc(SendTo.Everyone)]
        private void EndRpc(bool completed)
        {
            Vector3 ring = Feet() + Vector3.up * ringHeight;
            StopChannel();
            if (completed)
            {
                foreach (var n in _targets) Ground(PixelFxSprite.Spawn(zoneCompleteFx, n, Vector3.zero));
            }
            else
            {
                // the cancel sprite has its ring 16 px (a quarter unit) right of its pivot
                var cam = Camera.main;
                Vector3 right = cam != null ? cam.transform.right : Vector3.right;
                PixelFxSprite.Spawn(cancelFx, ring - right * 0.25f, Vector3.zero);
                foreach (var n in _targets) PixelFxSprite.Spawn(cancelFx, Vector3.Lerp(LinkFrom(), n + Vector3.up * nodeHeight, 0.5f), Vector3.zero);
            }
            _targets.Clear();
        }

        private IEnumerator ChannelRoutine(float seconds)
        {
            var rootIn = Ground(PixelFxSprite.Spawn(rootInFx, Feet(), Vector3.zero));
            if (rootIn != null) _live.Add(rootIn.gameObject);

            var links = new List<PixelFxSprite>();
            foreach (var n in _targets)
            {
                var l = Instantiate(linkFx);
                links.Add(l);
                _live.Add(l.gameObject);
            }

            SpriteRenderer ring = null;
            if (ringFrames != null && ringFrames.Length > 0)
            {
                var go = new GameObject("RootkitRing");
                ring = go.AddComponent<SpriteRenderer>();
                if (linkFx != null && linkFx.TryGetComponent(out SpriteRenderer lr)) ring.sharedMaterial = lr.sharedMaterial;
                ring.sortingOrder = 100;
                _live.Add(go);
            }

            float start = Time.time;
            PixelFxSprite rooted = null;
            while (Time.time - start < seconds + 0.5f) // the server ends it; this is only a safety net
            {
                float t = Time.time - start;
                if (rooted == null && rootedFx != null && (rootIn == null || t >= 0.45f))
                {
                    if (rootIn != null) Destroy(rootIn.gameObject);
                    rooted = Ground(Instantiate(rootedFx));
                    _live.Add(rooted.gameObject);
                }
                Vector3 feet = Feet();
                if (rooted != null) rooted.transform.position = Lift(feet);

                var cam = Camera.main;
                Vector3 from = LinkFrom();
                for (int i = 0; i < links.Count; i++)
                {
                    Vector3 to = _targets[i] + Vector3.up * nodeHeight, d = to - from;
                    links[i].transform.position = from;
                    links[i].SetDirection(d);
                    if (cam != null && links[i].TryGetComponent(out SpriteRenderer r))
                    {
                        float sx = Vector3.Dot(d, cam.transform.right), sy = Vector3.Dot(d, cam.transform.up);
                        r.size = new Vector2(Mathf.Sqrt(sx * sx + sy * sy), r.size.y);
                    }
                }

                if (ring != null)
                {
                    int n = ringFrames.Length;
                    ring.sprite = ringFrames[Mathf.Clamp(Mathf.FloorToInt(t / Mathf.Max(0.01f, seconds) * (n - 1)), 0, n - 1)];
                    ring.transform.position = feet + Vector3.up * ringHeight;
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

        // ---------------- R-07 hacked zones, on every peer ----------------

        // One Bahadır per peer draws every hacked zone: the lowest network id.
        private bool IsZoneOwner()
        {
            foreach (var other in FindObjectsByType<BahadirUltimateVfx>(FindObjectsSortMode.None))
                if (other != this && other.IsSpawned && other.NetworkObjectId < NetworkObjectId) return false;
            return true;
        }

        private void Update()
        {
            if (!IsSpawned || zoneInfectedFx == null) return;
            _zoneScan -= Time.deltaTime;
            if (_zoneScan > 0f) return;
            _zoneScan = 0.25f;
            bool mine = IsZoneOwner();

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

        // ---------------- helpers ----------------

        private Vector3 Feet()
        {
            var t = transform.Find("Sprite");
            return t != null ? t.position - t.up * feetBelowBody : transform.position;
        }

        private Vector3 LinkFrom() => Feet() + Vector3.up * linkHeight;

        private Vector3 Lift(Vector3 p)
        {
            var cam = Camera.main;
            return cam != null ? p - cam.transform.forward * liftTowardsCamera : p;
        }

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
