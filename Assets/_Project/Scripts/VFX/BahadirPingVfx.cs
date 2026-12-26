using System.Collections;
using System.Collections.Generic;
using CBuilding.Enemies;
using CBuilding.Heroes;
using CBuilding.Heroes.Bahadir;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Bahadır's Packet Stacks, Ping and Packet Drop visuals (Network Sync passive):
    ///   - N-03: cubes zip into him when a skill or a Roll gives stacks (server event → RPC);
    ///   - N-04: the mode-switch flash when a Ping session starts (the replicated session flag);
    ///   - N-05: the Ping cursor circle at the mouse, owner only; it turns green when an enemy is
    ///     inside the circle a Ping would pick from;
    ///   - N-06: the radar blip on each Pinged enemy;
    ///   - N-07: the counter ring and digit over every enemy with Pings waiting (the replicated Marks);
    ///   - N-08: a stack flying back to him from a Pinged enemy that died before its Drop;
    ///   - N-09..N-11: each Drop's ground warning, the falling packet and the impact.
    /// Sits on the Bahadır hero prefab next to BahadirPing.
    /// </summary>
    public class BahadirPingVfx : NetworkBehaviour
    {
        [Header("N-03 / N-04 / N-08 on him")]
        [SerializeField] private PixelFxSprite gain1Fx;
        [SerializeField] private PixelFxSprite gain2Fx;
        [SerializeField] private PixelFxSprite sessionStartFx;
        [SerializeField] private PixelFxSprite refundFx;
        [SerializeField] private float refundSpeed = 8f;

        [Header("N-05 cursor (owner)")]
        [SerializeField] private PixelFxSprite cursorIdleFx;
        [SerializeField] private PixelFxSprite cursorTargetFx;
        [Tooltip("The cursor sprite's ring is drawn about this wide in world units at scale 1.")]
        [SerializeField] private float cursorRingWidth = 0.66f;
        [Tooltip("Cap on the cursor's scale so its pixels stay readable.")]
        [SerializeField] private float cursorMaxScale = 3f;

        [Header("N-06 / N-07 on enemies")]
        [SerializeField] private PixelFxSprite pingHitFx;
        [SerializeField] private PixelFxSprite counterRingFx;
        [Tooltip("ping-counter-digits: 1..10, one sprite each.")]
        [SerializeField] private Sprite[] counterDigits;
        [Tooltip("Above the enemy's feet (its head and HP bar are under this).")]
        [SerializeField] private float counterHeight = 1.35f;

        [Header("N-09..N-11 Packet Drop")]
        [SerializeField] private PixelFxSprite telegraphFx;
        [SerializeField] private PixelFxSprite fallingFx;
        [SerializeField] private PixelFxSprite impactFx;
        [Tooltip("The telegraph's ring is drawn about this wide in world units at scale 1.")]
        [SerializeField] private float telegraphRingWidth = 0.69f;
        [SerializeField] private float impactRingWidth = 0.9f;
        [SerializeField] private float dropMaxScale = 3f;
        [Tooltip("How high above the ground the packet starts falling.")]
        [SerializeField] private float fallHeight = 4f;

        [Header("Bodies")]
        [SerializeField] private float heroFeetBelowBody = 0.44f;
        [Tooltip("Enemy sprites have a centre pivot; their feet are this far below the centre (the Grunt).")]
        [SerializeField] private float enemyFeetBelowCentre = 0.28f;
        [SerializeField] private float liftTowardsCamera = 1.5f;

        private BahadirPing _ping;
        private BahadirPacketStacks _stacks;
        private HeroController _hero;
        private PixelFxSprite _cursor;
        private bool _cursorOnTarget;
        private float _cursorScan;
        private readonly Dictionary<ulong, Counter> _counters = new();
        private readonly List<ulong> _gone = new();

        private class Counter
        {
            public PixelFxSprite Ring;
            public SpriteRenderer Digit;
            public SpriteRenderer Body;
            public Transform Enemy;
        }

        private void Awake()
        {
            _ping = GetComponent<BahadirPing>();
            _stacks = GetComponent<BahadirPacketStacks>();
            _hero = GetComponent<HeroController>();
        }

        public override void OnNetworkSpawn()
        {
            if (_stacks != null) _stacks.OnSessionChanged += HandleSession;
            if (!IsServer) return;
            BahadirPacketStacks.OnGained += HandleGained;
            BahadirPing.OnPinged += HandlePinged;
            BahadirPing.OnStackReturned += HandleReturned;
            BahadirPing.OnDropStarted += HandleDropStarted;
            BahadirPing.OnDropLanded += HandleDropLanded;
        }

        public override void OnNetworkDespawn()
        {
            if (_stacks != null) _stacks.OnSessionChanged -= HandleSession;
            BahadirPacketStacks.OnGained -= HandleGained;
            BahadirPing.OnPinged -= HandlePinged;
            BahadirPing.OnStackReturned -= HandleReturned;
            BahadirPing.OnDropStarted -= HandleDropStarted;
            BahadirPing.OnDropLanded -= HandleDropLanded;
            if (_cursor != null) Destroy(_cursor.gameObject);
            foreach (var c in _counters.Values) DestroyCounter(c);
            _counters.Clear();
        }

        // ---------------- server → everyone ----------------

        private void HandleGained(GameObject who, int amount) { if (who == gameObject) GainRpc(amount); }
        private void HandleReturned(GameObject who, Vector3 from) { if (who == gameObject) ReturnRpc(from + Vector3.up * 0.5f); }
        private void HandleDropStarted(GameObject who, Vector3 at, float fall, float radius) { if (who == gameObject) DropRpc(at, fall, radius); }
        private void HandleDropLanded(GameObject who, Vector3 at, float radius) { if (who == gameObject) LandRpc(at, radius); }

        private void HandlePinged(GameObject who, BaseEnemy enemy, int count)
        {
            if (who != gameObject || enemy == null) return;
            PingHitRpc(new NetworkObjectReference(enemy.NetworkObject));
        }

        [Rpc(SendTo.Everyone)]
        private void GainRpc(int amount)
        {
            var fx = amount >= 2 && gain2Fx != null ? gain2Fx : gain1Fx;
            PixelFxSprite.Spawn(fx, MyBody(), Vector3.zero);
        }

        private void HandleSession(bool on)
        {
            if (on) PixelFxSprite.Spawn(sessionStartFx, MyBody(), Vector3.zero);
        }

        [Rpc(SendTo.Everyone)]
        private void PingHitRpc(NetworkObjectReference enemyRef)
        {
            if (!enemyRef.TryGet(out NetworkObject enemy)) return;
            var body = enemy.GetComponentInChildren<SpriteRenderer>();
            PixelFxSprite.Spawn(pingHitFx, body != null ? body.transform.position : enemy.transform.position + Vector3.up * 0.4f, Vector3.zero);
        }

        [Rpc(SendTo.Everyone)]
        private void ReturnRpc(Vector3 from)
        {
            if (refundFx != null) StartCoroutine(FlyHome(from));
        }

        private IEnumerator FlyHome(Vector3 from)
        {
            var fx = Instantiate(refundFx, from, Quaternion.identity);
            float start = Time.time;
            Vector3 p = from;
            while (fx != null && Time.time - start < 2f)
            {
                Vector3 d = MyBody() - p;
                float step = refundSpeed * Time.deltaTime;
                if (d.magnitude <= step) break;
                p += d.normalized * step;
                fx.transform.position = p;
                fx.SetDirection(d);
                yield return null;
            }
            if (fx != null) Destroy(fx.gameObject);
        }

        [Rpc(SendTo.Everyone)]
        private void DropRpc(Vector3 at, float fall, float radius) => StartCoroutine(DropRoutine(at, fall, radius));

        private IEnumerator DropRoutine(Vector3 at, float fall, float radius)
        {
            float scale = Mathf.Clamp(radius * 2f / Mathf.Max(0.01f, telegraphRingWidth), 1f, dropMaxScale);
            PixelFxSprite warn = null, packet = null;
            if (telegraphFx != null)
            {
                warn = Instantiate(telegraphFx, VfxBodies.Lift(at, liftTowardsCamera), Quaternion.identity);
                warn.transform.localScale = Vector3.one * Mathf.Round(scale);
                VfxBodies.SetOrder(warn, -1);
            }
            if (fallingFx != null) packet = Instantiate(fallingFx, at + Vector3.up * fallHeight, Quaternion.identity);

            float start = Time.time;
            while (Time.time - start < fall)
            {
                float k = (Time.time - start) / Mathf.Max(0.01f, fall);
                if (packet != null) packet.transform.position = at + Vector3.up * (fallHeight * (1f - k * k));
                yield return null;
            }
            if (warn != null) Destroy(warn.gameObject);
            if (packet != null) Destroy(packet.gameObject);
        }

        [Rpc(SendTo.Everyone)]
        private void LandRpc(Vector3 at, float radius)
        {
            var fx = PixelFxSprite.Spawn(impactFx, VfxBodies.Lift(at, liftTowardsCamera), Vector3.zero);
            if (fx == null) return;
            fx.transform.localScale = Vector3.one * Mathf.Round(Mathf.Clamp(radius * 2f / Mathf.Max(0.01f, impactRingWidth), 1f, dropMaxScale));
            VfxBodies.SetOrder(fx, -1);
        }

        // ---------------- every frame ----------------

        private void LateUpdate()
        {
            if (!IsSpawned) return;
            UpdateCursor();
            UpdateCounters();
        }

        // N-05: only the player playing this Bahadır sees his cursor.
        private void UpdateCursor()
        {
            bool want = IsOwner && _ping != null && _hero != null && _hero.IsAlive && _ping.PingMode;
            if (!want)
            {
                if (_cursor != null) { Destroy(_cursor.gameObject); _cursor = null; }
                return;
            }

            Vector3 aim = _hero.AimPoint;
            _cursorScan -= Time.deltaTime;
            if (_cursorScan <= 0f)
            {
                _cursorScan = 0.08f;
                bool onTarget = EnemyNear(aim, _ping.CursorRadius);
                if (_cursor == null || onTarget != _cursorOnTarget)
                {
                    if (_cursor != null) Destroy(_cursor.gameObject);
                    var prefab = onTarget && cursorTargetFx != null ? cursorTargetFx : cursorIdleFx;
                    _cursor = prefab != null ? Instantiate(prefab) : null;
                    _cursorOnTarget = onTarget;
                    if (_cursor != null)
                    {
                        float s = Mathf.Clamp(_ping.CursorRadius * 2f / Mathf.Max(0.01f, cursorRingWidth), 1f, cursorMaxScale);
                        _cursor.transform.localScale = Vector3.one * Mathf.Round(s);
                        VfxBodies.SetOrder(_cursor, -1);
                    }
                }
            }
            if (_cursor != null) _cursor.transform.position = VfxBodies.Lift(aim, liftTowardsCamera);
        }

        private static bool EnemyNear(Vector3 p, float radius)
        {
            float sq = radius * radius;
            foreach (var e in Object.FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None))
            {
                if (e == null || !e.IsAlive || e.IsHeroAlly || e.IsSpawning) continue;
                Vector3 d = e.transform.position - p;
                d.y = 0f;
                if (d.sqrMagnitude <= sq) return true;
            }
            return false;
        }

        // N-07: one ring per enemy with Pings waiting, from the replicated Marks.
        private void UpdateCounters()
        {
            if (_ping == null || _ping.Marks == null) return;
            _gone.Clear();
            foreach (var id in _counters.Keys) _gone.Add(id);

            foreach (var mark in _ping.Marks)
            {
                _gone.Remove(mark.EnemyId);
                if (!_counters.TryGetValue(mark.EnemyId, out var c))
                {
                    if (NetworkManager == null || !NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(mark.EnemyId, out var no)) continue;
                    _counters[mark.EnemyId] = c = CreateCounter(no.transform);
                }
                if (c.Enemy == null) continue;
                if (c.Digit != null && counterDigits != null && counterDigits.Length > 0)
                    c.Digit.sprite = counterDigits[Mathf.Clamp(mark.Count, 1, counterDigits.Length) - 1];
                Vector3 feet = c.Body != null ? c.Body.transform.position - c.Body.transform.up * enemyFeetBelowCentre : c.Enemy.position;
                if (c.Ring != null) c.Ring.transform.position = feet + Vector3.up * counterHeight;
            }

            foreach (var id in _gone) { DestroyCounter(_counters[id]); _counters.Remove(id); }
        }

        private Counter CreateCounter(Transform enemy)
        {
            var c = new Counter { Enemy = enemy, Body = enemy.GetComponentInChildren<SpriteRenderer>() };
            if (counterRingFx == null) return c;
            c.Ring = Instantiate(counterRingFx);
            var ringRenderer = c.Ring.GetComponent<SpriteRenderer>();
            var digit = new GameObject("Digit");
            digit.transform.SetParent(c.Ring.transform, false);
            digit.transform.localPosition = new Vector3(0f, 0f, -0.01f); // the digit sprites pivot on their centre
            c.Digit = digit.AddComponent<SpriteRenderer>();
            if (ringRenderer != null)
            {
                c.Digit.sharedMaterial = ringRenderer.sharedMaterial;
                c.Digit.sortingOrder = ringRenderer.sortingOrder + 1;
            }
            return c;
        }

        private static void DestroyCounter(Counter c)
        {
            if (c.Ring != null) Destroy(c.Ring.gameObject);
        }

        private Vector3 MyBody()
        {
            var t = transform.Find("Sprite");
            return t != null ? t.position : transform.position + Vector3.up * 0.5f;
        }
    }
}
