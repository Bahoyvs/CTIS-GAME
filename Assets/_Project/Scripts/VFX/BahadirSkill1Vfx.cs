using System;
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
    ///     B-04 Bugged (Glitch) loops at the feet; B-11 the stuck "1" holds its first frame while
    ///     the Slow lasts, then plays out its fade;
    ///   - B-12 the Form1 chain stab: the server sees which Spyware-marked enemies it hit and
    ///     tells everyone to drop a spike on each, with B-12b network links from the nearest one.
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
            if (IsServer) BahadirSkill1Runtime.OnChainStab += HandleChainStab;
        }

        public override void OnNetworkDespawn()
        {
            BahadirSkill1Runtime.OnChainStab -= HandleChainStab;
            foreach (var l in _live.Values) if (l.Fx != null) Destroy(l.Fx.gameObject);
            _live.Clear();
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
