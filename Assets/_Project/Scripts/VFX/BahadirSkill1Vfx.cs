using System;
using System.Collections;
using System.Collections.Generic;
using CBuilding.Enemies;
using CBuilding.Heroes.Bahadir;
using CBuilding.StatusEffects;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Bahadır's Skill 1 (Binary World) visuals that aren't on the projectiles themselves
    /// (those are AbilityProjectileVfx on Bahadır_Form0 / Bahadır_Form1):
    ///   - status overlays on enemies, read from the replicated status list (no extra traffic):
    ///     B-04 Bugged loops at the feet; B-11 the stuck "1" holds its first frame while
    ///     the Slow lasts, then plays out its fade;
    ///   - B-12 the Form1 chain stab: the server sees which Spyware-marked enemies it hit and
    ///     tells everyone to drop a spike on each, with B-12b network links from the nearest one;
    ///   - B-05 the ride: a hop as he jumps on the 0, then its trail under him until he stops;
    ///   - B-06 / B-08: an enemy turning into his Bodyguard, and a Bodyguard dissolving when it dies
    ///     (B-07, the Bodyguard's own look, is a status overlay on Fx_Bodyguard).
    /// </summary>
    public class BahadirSkill1Vfx : NetworkBehaviour
    {
        [Serializable]
        private class Overlay
        {
            public EffectDataSO effect;
            public PixelFxSprite prefab;
            [Tooltip("Hold the first frame while the status lasts, then play the rest once (B-11).")]
            public bool holdFirstFrame;
            [Tooltip("Offset from the enemy's feet, in world units along the camera's right / up.")]
            public Vector2 offset;
        }

        [SerializeField] private Overlay[] overlays;

        [Header("B-12 chain stab")]
        [SerializeField] private PixelFxSprite chainStabFx;
        [Tooltip("Tiled link segment (sprite mesh FullRect).")]
        [SerializeField] private PixelFxSprite chainLinkFx;
        [Tooltip("Where the link attaches above an enemy's feet.")]
        [SerializeField] private float linkHeight = 0.32f;

        [Header("B-05 ride")]
        [SerializeField] private PixelFxSprite rideHopFx;
        [Tooltip("Looping trail; its pivot (the disc) sits under his feet.")]
        [SerializeField] private PixelFxSprite rideTrailFx;
        [SerializeField] private float rideMaxSeconds = 1.5f;
        [SerializeField] private float heroFeetBelowBody = 0.44f;

        [Header("B-06 / B-08 Bodyguards")]
        [SerializeField] private PixelFxSprite bodyguardConvertFx;
        [SerializeField] private PixelFxSprite bodyguardDeathFx;

        [Tooltip("Enemy sprites have a centre pivot; their feet are this far below the centre (the Grunt: 19 px at 68 PPU).")]
        [SerializeField] private float enemyFeetBelowCentre = 0.28f;
        [SerializeField] private float scanInterval = 0.15f;

        private readonly Dictionary<(StatusEffectController, int), Live> _live = new();
        private readonly List<(StatusEffectController, int)> _gone = new();
        private float _scanTimer;

        private class Live
        {
            public PixelFxSprite Fx;
            public SpriteRenderer Body;
            public bool Seen;
        }

        public override void OnNetworkSpawn()
        {
            if (!IsServer) return;
            SpywareChainStabEffectSO.OnChainStab += HandleChainStab;
            BahadirZeroRide.OnRideStarted += HandleRide;
            BahadirBodyguards.OnBodyguardConverted += HandleConverted;
            BahadirBodyguards.OnBodyguardDied += HandleGuardDied;
        }

        public override void OnNetworkDespawn()
        {
            SpywareChainStabEffectSO.OnChainStab -= HandleChainStab;
            BahadirZeroRide.OnRideStarted -= HandleRide;
            BahadirBodyguards.OnBodyguardConverted -= HandleConverted;
            BahadirBodyguards.OnBodyguardDied -= HandleGuardDied;
            if (_ride != null) Destroy(_ride.gameObject);
            foreach (var l in _live.Values) if (l.Fx != null) Destroy(l.Fx.gameObject);
            _live.Clear();
        }

        // ---------------- B-05 ride ----------------

        private PixelFxSprite _ride;
        private Coroutine _rideRoutine;

        private void HandleRide(GameObject caster, Vector3 from, Vector3 to)
        {
            if (caster == gameObject) RideRpc(from, to);
        }

        [Rpc(SendTo.Everyone)]
        private void RideRpc(Vector3 from, Vector3 to)
        {
            PixelFxSprite.Spawn(rideHopFx, MyFeet(), Vector3.zero);
            if (rideTrailFx == null) return;
            if (_rideRoutine != null) StopCoroutine(_rideRoutine);
            if (_ride != null) Destroy(_ride.gameObject);
            _rideRoutine = StartCoroutine(RideRoutine(from, to));
        }

        private IEnumerator RideRoutine(Vector3 from, Vector3 to)
        {
            _ride = Instantiate(rideTrailFx, MyFeet(), Quaternion.identity);
            _ride.SetDirection(to - from);
            float start = Time.time, still = 0f;
            Vector3 last = transform.position;
            while (_ride != null && Time.time - start < rideMaxSeconds)
            {
                _ride.transform.position = MyFeet();
                Vector3 left = to - transform.position;
                left.y = 0f;
                if (left.sqrMagnitude < 0.09f) break;
                // he stopped short (a wall): end it once he hasn't moved for a moment
                still = (transform.position - last).sqrMagnitude < 1e-6f ? still + Time.deltaTime : 0f;
                last = transform.position;
                if (Time.time - start > 0.15f && still > 0.1f) break;
                yield return null;
            }
            if (_ride != null) Destroy(_ride.gameObject);
            _ride = null;
            _rideRoutine = null;
        }

        private Vector3 MyFeet()
        {
            var t = transform.Find("Sprite");
            return t != null ? t.position - t.up * heroFeetBelowBody : transform.position;
        }

        // ---------------- B-06 / B-08 Bodyguards ----------------

        private void HandleConverted(GameObject caster, BaseEnemy enemy)
        {
            if (caster == gameObject && enemy != null) PlayAtRpc(0, Feet(BodyOf(enemy.gameObject), enemy.transform));
        }

        private void HandleGuardDied(GameObject caster, BaseEnemy enemy)
        {
            if (caster == gameObject && enemy != null) PlayAtRpc(1, Feet(BodyOf(enemy.gameObject), enemy.transform));
        }

        [Rpc(SendTo.Everyone)]
        private void PlayAtRpc(byte which, Vector3 feet)
        {
            var prefab = which == 0 ? bodyguardConvertFx : bodyguardDeathFx;
            Behind(PixelFxSprite.Spawn(prefab, feet, Vector3.zero), 101);
        }

        // ---------------- B-12 ----------------

        private void HandleChainStab(GameObject caster, List<BaseEnemy> marked)
        {
            if (caster != gameObject || marked.Count == 0) return;
            var feet = new Vector3[marked.Count];
            for (int i = 0; i < marked.Count; i++) feet[i] = Feet(BodyOf(marked[i].gameObject), marked[i].transform);
            PlayChainRpc(feet);
        }

        [Rpc(SendTo.Everyone)]
        private void PlayChainRpc(Vector3[] feet)
        {
            if (feet == null || feet.Length == 0) return;
            foreach (var f in feet) Behind(PixelFxSprite.Spawn(chainStabFx, f, Vector3.zero), 101);

            if (chainLinkFx == null || feet.Length < 2) return;
            // links from the enemy nearest to Bahadır to every other one
            int first = 0;
            for (int i = 1; i < feet.Length; i++)
                if ((feet[i] - transform.position).sqrMagnitude < (feet[first] - transform.position).sqrMagnitude) first = i;
            var cam = Camera.main;
            if (cam == null) return;
            Vector3 a = feet[first] + cam.transform.up * linkHeight;
            for (int i = 0; i < feet.Length; i++)
            {
                if (i == first) continue;
                Vector3 b = feet[i] + cam.transform.up * linkHeight, d = b - a;
                float sx = Vector3.Dot(d, cam.transform.right), sy = Vector3.Dot(d, cam.transform.up);
                var link = PixelFxSprite.Spawn(chainLinkFx, a, d);
                if (link != null && link.TryGetComponent(out SpriteRenderer r))
                    r.size = new Vector2(Mathf.Sqrt(sx * sx + sy * sy), r.size.y);
            }
        }

        // ---------------- overlays ----------------

        // One Bahadır per peer draws everyone's overlays: the lowest network id.
        private bool IsOverlayOwner()
        {
            foreach (var other in FindObjectsByType<BahadirSkill1Vfx>(FindObjectsSortMode.None))
                if (other != this && other.IsSpawned && other.NetworkObjectId < NetworkObjectId) return false;
            return true;
        }

        private void LateUpdate()
        {
            if (!IsSpawned || overlays == null || overlays.Length == 0) return;

            _scanTimer -= Time.deltaTime;
            if (_scanTimer <= 0f)
            {
                _scanTimer = scanInterval;
                if (IsOverlayOwner()) Scan(); else ClearAll();
            }
            foreach (var kv in _live) Follow(kv.Key.Item1, overlays[kv.Key.Item2], kv.Value);
        }

        private void Scan()
        {
            foreach (var l in _live.Values) l.Seen = false;
            foreach (var st in FindObjectsByType<StatusEffectController>(FindObjectsSortMode.None))
            {
                if (st == null || st.GetComponent<BaseEnemy>() == null) continue;
                for (int i = 0; i < overlays.Length; i++)
                {
                    var o = overlays[i];
                    if (o.effect == null || o.prefab == null || !Has(st, o.effect.EffectHash)) continue;
                    var key = (st, i);
                    if (!_live.TryGetValue(key, out var l)) _live[key] = l = Create(st, o);
                    l.Seen = true;
                }
            }
            _gone.Clear();
            foreach (var kv in _live) if (!kv.Value.Seen || kv.Key.Item1 == null) _gone.Add(kv.Key);
            foreach (var k in _gone) { End(overlays[k.Item2], _live[k]); _live.Remove(k); }
        }

        private void ClearAll()
        {
            foreach (var kv in _live) End(overlays[kv.Key.Item2], kv.Value);
            _live.Clear();
        }

        private Live Create(StatusEffectController st, Overlay o)
        {
            var l = new Live { Body = BodyOf(st.gameObject), Fx = Instantiate(o.prefab) };
            if (o.holdFirstFrame) l.Fx.enabled = false; // the renderer keeps frame 0 from the prefab
            Follow(st, o, l);
            return l;
        }

        private static void End(Overlay o, Live l)
        {
            if (l.Fx == null) return;
            if (o.holdFirstFrame) l.Fx.enabled = true; // plays the fade once, then destroys itself
            else Destroy(l.Fx.gameObject);
        }

        private void Follow(StatusEffectController st, Overlay o, Live l)
        {
            if (st == null || l.Fx == null) return;
            var cam = Camera.main;
            Vector3 p = Feet(l.Body, st.transform);
            if (cam != null) p += cam.transform.right * o.offset.x + cam.transform.up * o.offset.y - cam.transform.forward * 0.05f;
            l.Fx.transform.position = p;
            if (o.holdFirstFrame && !l.Fx.enabled && cam != null) l.Fx.transform.rotation = cam.transform.rotation;
        }

        private static bool Has(StatusEffectController st, int hash)
        {
            foreach (var e in st.SyncedEffects) if (e.EffectHash == hash) return true;
            return false;
        }

        private static SpriteRenderer BodyOf(GameObject go) => go.GetComponentInChildren<SpriteRenderer>();

        private Vector3 Feet(SpriteRenderer body, Transform fallback)
        {
            if (body == null) return fallback.position;
            return body.transform.position - body.transform.up * enemyFeetBelowCentre;
        }

        private static void Behind(PixelFxSprite fx, int order)
        {
            if (fx != null && fx.TryGetComponent(out SpriteRenderer r)) r.sortingOrder = order;
        }
    }
}
