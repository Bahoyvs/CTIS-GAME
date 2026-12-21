using System.Collections;
using System.Collections.Generic;
using CBuilding.Enemies;
using CBuilding.Heroes.Gobluna;
using CBuilding.StatusEffects;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Gobluna's Skill 2 (Green Fire) visuals. Sits on Hero_Gobluna next to GoblunaSkill2Controller.
    ///   Cone cast:  S2-03 hand flare, a neon range-border flash drawn along the arc and both radii,
    ///               then S2-01 eruptions spawned with short delays along the half circle (direction-free,
    ///               cheap) with an S2-02 scorch decal under each.
    ///   Ignite:     S2-04 pop at the enemy's feet.
    ///   Burning:    S2-05 loop overlay (XS/S/M/L by body size; XS when the screen is crowded).
    ///   Step 2:     S2-06 ready cue on her while armed (flash once, then a loop); S2-07 detonate ring
    ///               on her; S2-08 consume burst on every purged enemy; S2-09 stun halo above stunned heads.
    ///   Death:      S2-10 puff when an enemy dies while burning.
    /// Server events become RPCs; overlays are read from the replicated status lists. Never touches gameplay.
    /// </summary>
    public class GoblunaSkill2Vfx : NetworkBehaviour
    {
        [Header("Cone cast")]
        [SerializeField] private PixelFxSprite castFlareFx;
        [SerializeField] private PixelFxSprite eruptionFx;
        [SerializeField] private PixelFxSprite[] scorchFx;
        [SerializeField] private PixelFxSprite rangeEdgeFx;
        [Min(1)] [SerializeField] private int eruptionsOnArc = 14;
        [Min(0)] [SerializeField] private int eruptionsInside = 5;
        [Tooltip("Seconds for the eruption wave to sweep from one end of the arc to the other.")]
        [Min(0f)] [SerializeField] private float sweepSeconds = 0.35f;
        [Range(0.3f, 1.1f)] [SerializeField] private float arcRadiusFraction = 0.88f;
        [Tooltip("World length covered by one range-border segment (the sprite is ~0.23 units).")]
        [Min(0.05f)] [SerializeField] private float edgeStep = 0.2f;
        [Tooltip("The hand flare is anchored this far below the body's centre.")]
        [SerializeField] private float handsBelowCentre = 0.1f;

        [Header("Burning")]
        [SerializeField] private EffectDataSO greenFire;
        [SerializeField] private PixelFxSprite ignitePopFx;
        [SerializeField] private PixelFxSprite burnXS, burnS, burnM, burnL;
        [Tooltip("Body heights (world units) separating S / M / L overlays.")]
        [SerializeField] private float mediumFromHeight = 1.3f, largeFromHeight = 2.4f;
        [Tooltip("With more burning enemies than this on screen, small ones get the low-noise XS overlay.")]
        [Min(0)] [SerializeField] private int crowdThreshold = 14;
        [SerializeField] private PixelFxSprite deathPuffFx;

        [Header("Step 2")]
        [SerializeField] private PixelFxSprite readyFlashFx;
        [SerializeField] private PixelFxSprite readyLoopFx;
        [SerializeField] private PixelFxSprite detonateFx;
        [SerializeField] private PixelFxSprite consumeSmallFx, consumeLargeFx;
        [SerializeField] private EffectDataSO stunEffect;
        [SerializeField] private PixelFxSprite stunFx;
        [SerializeField] private float stunAboveHead = 0.08f;

        [SerializeField] private float scanInterval = 0.15f;
        [SerializeField] private float lift = 0.05f;

        private GoblunaSkill2Controller _s2;
        private PixelFxSprite _readyLoop;
        private bool _armed;

        private class Live { public PixelFxSprite Fx; public SpriteRenderer Body; public bool Seen; public bool Above; public int Size; }
        private readonly Dictionary<(StatusEffectController, int), Live> _live = new();
        private readonly List<(StatusEffectController, int)> _gone = new();
        private float _scanTimer;

        private void Awake() => _s2 = GetComponent<GoblunaSkill2Controller>();

        public override void OnNetworkSpawn()
        {
            if (IsServer)
            {
                GoblunaSkill2Controller.OnConeCast += HandleCone;
                GoblunaSkill2Controller.OnIgnited += HandleIgnited;
                GoblunaSkill2Controller.OnPurged += HandlePurged;
                GoblunaSkill2Controller.OnBurningEnemyDied += HandleDied;
            }
        }

        public override void OnNetworkDespawn()
        {
            GoblunaSkill2Controller.OnConeCast -= HandleCone;
            GoblunaSkill2Controller.OnIgnited -= HandleIgnited;
            GoblunaSkill2Controller.OnPurged -= HandlePurged;
            GoblunaSkill2Controller.OnBurningEnemyDied -= HandleDied;
            if (_readyLoop != null) Destroy(_readyLoop.gameObject);
            foreach (var l in _live.Values) if (l.Fx != null) Destroy(l.Fx.gameObject);
            _live.Clear();
        }

        // ================= server =================

        private void HandleCone(GameObject caster, Vector3 origin, Vector3 dir, float range, float arc)
        {
            if (caster == gameObject) ConeRpc(origin, dir, range, arc);
        }

        private void HandleIgnited(GameObject caster, BaseEnemy enemy)
        {
            if (caster == gameObject && enemy != null) IgniteRpc(FeetOf(enemy.gameObject));
        }

        private void HandleDied(GameObject caster, BaseEnemy enemy)
        {
            if (caster == gameObject && enemy != null) DeathRpc(FeetOf(enemy.gameObject));
        }

        private void HandlePurged(GameObject caster, List<BaseEnemy> enemies)
        {
            if (caster != gameObject) return;
            int n = 0;
            foreach (var e in enemies) if (e != null && e.IsAlive) n++;
            var centres = new Vector3[n];
            var large = new bool[n];
            int k = 0;
            foreach (var e in enemies)
            {
                if (e == null || !e.IsAlive) continue;
                var body = VfxBodies.BodyOf(e.gameObject);
                centres[k] = VfxBodies.Centre(body, e.transform);
                large[k] = VfxBodies.Height(body) >= largeFromHeight * 0.75f;
                k++;
            }
            PurgeRpc(centres, large);
        }

        private static Vector3 FeetOf(GameObject go) => VfxBodies.Feet(VfxBodies.BodyOf(go), go.transform);

        // ================= clients =================

        [Rpc(SendTo.Everyone)]
        private void ConeRpc(Vector3 origin, Vector3 dir, float range, float arc)
        {
            var flare = PixelFxSprite.Spawn(castFlareFx, HandsPoint(), dir);
            VfxBodies.SetOrder(flare, 102);
            DrawRangeBorder(origin, dir, range, arc);
            StartCoroutine(EruptionWave(origin, dir, range, arc));
        }

        private void DrawRangeBorder(Vector3 origin, Vector3 dir, float range, float arc)
        {
            if (rangeEdgeFx == null) return;
            float half = arc * 0.5f;
            // the arc
            int steps = Mathf.Max(2, Mathf.CeilToInt(range * arc * Mathf.Deg2Rad / edgeStep));
            for (int i = 0; i <= steps; i++)
            {
                float a = -half + arc * i / steps;
                Vector3 radial = Quaternion.Euler(0f, a, 0f) * dir;
                Vector3 tangent = Quaternion.Euler(0f, 90f, 0f) * radial;
                PixelFxSprite.Spawn(rangeEdgeFx, VfxBodies.Lift(origin + radial * range, lift), tangent);
            }
            // both radii (a full 360 arc has none)
            if (arc >= 359f) return;
            int rs = Mathf.Max(1, Mathf.CeilToInt(range / edgeStep));
            foreach (float a in new[] { -half, half })
            {
                Vector3 radial = Quaternion.Euler(0f, a, 0f) * dir;
                for (int i = 1; i <= rs; i++)
                    PixelFxSprite.Spawn(rangeEdgeFx, VfxBodies.Lift(origin + radial * (range * i / rs), lift), radial);
            }
        }

        private IEnumerator EruptionWave(Vector3 origin, Vector3 dir, float range, float arc)
        {
            var spots = new List<(float delay, Vector3 pos)>();
            float half = arc * 0.5f;
            for (int i = 0; i < eruptionsOnArc; i++)
            {
                float t = (i + 0.5f) / eruptionsOnArc;
                float a = -half + arc * t + Random.Range(-3f, 3f);
                float r = range * arcRadiusFraction * Random.Range(0.88f, 1.04f);
                spots.Add((sweepSeconds * t, origin + Quaternion.Euler(0f, a, 0f) * dir * r));
            }
            for (int i = 0; i < eruptionsInside; i++)
            {
                float t = Random.value;
                float a = -half * 0.85f + arc * 0.85f * t;
                float r = range * Random.Range(0.35f, 0.65f);
                spots.Add((sweepSeconds * t + 0.05f, origin + Quaternion.Euler(0f, a, 0f) * dir * r));
            }
            spots.Sort((x, y) => x.delay.CompareTo(y.delay));

            float start = Time.time;
            foreach (var (delay, pos) in spots)
            {
                while (Time.time - start < delay) yield return null;
                if (scorchFx != null && scorchFx.Length > 0)
                    VfxBodies.SetOrder(PixelFxSprite.Spawn(scorchFx[Random.Range(0, scorchFx.Length)], VfxBodies.Lift(pos, 0.01f), Vector3.zero), 40);
                VfxBodies.SetOrder(PixelFxSprite.Spawn(eruptionFx, VfxBodies.Lift(pos, lift), Vector3.zero), 101);
            }
        }

        [Rpc(SendTo.Everyone, Delivery = RpcDelivery.Unreliable)]
        private void IgniteRpc(Vector3 feet)
        {
            VfxBodies.SetOrder(PixelFxSprite.Spawn(ignitePopFx, VfxBodies.Lift(feet, lift), Vector3.zero), 102);
        }

        [Rpc(SendTo.Everyone, Delivery = RpcDelivery.Unreliable)]
        private void DeathRpc(Vector3 feet)
        {
            VfxBodies.SetOrder(PixelFxSprite.Spawn(deathPuffFx, VfxBodies.Lift(feet, lift), Vector3.zero), 102);
        }

        [Rpc(SendTo.Everyone)]
        private void PurgeRpc(Vector3[] centres, bool[] large)
        {
            VfxBodies.SetOrder(PixelFxSprite.Spawn(detonateFx, VfxBodies.Lift(FeetOf(gameObject), lift), Vector3.zero), 60);
            if (centres == null) return;
            for (int i = 0; i < centres.Length; i++)
            {
                var prefab = large != null && i < large.Length && large[i] ? consumeLargeFx : consumeSmallFx;
                VfxBodies.SetOrder(PixelFxSprite.Spawn(prefab, VfxBodies.Lift(centres[i], lift), Vector3.zero), 103);
            }
        }

        private Vector3 HandsPoint()
        {
            var body = VfxBodies.BodyOf(gameObject);
            Vector3 c = VfxBodies.Centre(body, transform);
            var cam = Camera.main;
            return cam != null ? c - cam.transform.up * handsBelowCentre - cam.transform.forward * lift : c;
        }

        // ================= per-frame: Step-2 ready cue + overlays =================

        private void LateUpdate()
        {
            if (!IsSpawned) return;
            UpdateReadyCue();

            _scanTimer -= Time.deltaTime;
            if (_scanTimer <= 0f)
            {
                _scanTimer = scanInterval;
                if (IsOverlayOwner()) Scan(); else ClearOverlays();
            }
            foreach (var kv in _live) Place(kv.Key.Item1, kv.Value);
        }

        private void UpdateReadyCue()
        {
            bool armed = _s2 != null && _s2.NetLocked.Value && _s2.NetResource.Value >= _s2.ResourceMax;
            if (armed && !_armed)
            {
                VfxBodies.SetOrder(PixelFxSprite.Spawn(readyFlashFx, HandsPoint(), Vector3.zero), 102);
                if (readyLoopFx != null && _readyLoop == null) _readyLoop = Instantiate(readyLoopFx, HandsPoint(), Quaternion.identity);
                VfxBodies.SetOrder(_readyLoop, 102);
            }
            else if (!armed && _armed && _readyLoop != null)
            {
                Destroy(_readyLoop.gameObject);
                _readyLoop = null;
            }
            _armed = armed;
            if (_readyLoop != null) _readyLoop.transform.position = HandsPoint();
        }

        // One Gobluna per peer draws everyone's burn / stun overlays: the lowest network id.
        private bool IsOverlayOwner()
        {
            foreach (var other in FindObjectsByType<GoblunaSkill2Vfx>(FindObjectsSortMode.None))
                if (other != this && other.IsSpawned && other.NetworkObjectId < NetworkObjectId) return false;
            return true;
        }

        private void Scan()
        {
            foreach (var l in _live.Values) l.Seen = false;
            int fireHash = greenFire != null ? greenFire.EffectHash : 0;
            int stunHash = stunEffect != null ? stunEffect.EffectHash : 0;

            var burning = new List<StatusEffectController>();
            var stunned = new List<StatusEffectController>();
            foreach (var st in FindObjectsByType<StatusEffectController>(FindObjectsSortMode.None))
            {
                if (st == null || st.GetComponent<BaseEnemy>() == null) continue;
                foreach (var e in st.SyncedEffects)
                {
                    if (fireHash != 0 && e.EffectHash == fireHash) burning.Add(st);
                    else if (stunHash != 0 && e.EffectHash == stunHash) stunned.Add(st);
                }
            }

            bool crowded = burning.Count > crowdThreshold;
            foreach (var st in burning)
            {
                var body = VfxBodies.BodyOf(st.gameObject);
                float h = VfxBodies.Height(body);
                int size = h >= largeFromHeight ? 3 : h >= mediumFromHeight ? 2 : crowded ? 0 : 1;
                Keep(st, 0, size, false, body);
            }
            foreach (var st in stunned) Keep(st, 1, 0, true, VfxBodies.BodyOf(st.gameObject));

            _gone.Clear();
            foreach (var kv in _live) if (!kv.Value.Seen || kv.Key.Item1 == null) _gone.Add(kv.Key);
            foreach (var k in _gone) { if (_live[k].Fx != null) Destroy(_live[k].Fx.gameObject); _live.Remove(k); }
        }

        private void Keep(StatusEffectController st, int kind, int size, bool above, SpriteRenderer body)
        {
            var key = (st, kind);
            if (_live.TryGetValue(key, out var l) && l.Size != size && l.Fx != null)
            {
                Destroy(l.Fx.gameObject); // the crowd crossed the threshold: swap the overlay size
                _live.Remove(key);
                l = null;
            }
            if (l == null)
            {
                var prefab = kind == 1 ? stunFx : size == 3 ? burnL : size == 2 ? burnM : size == 1 ? burnS : burnXS;
                if (prefab == null) return;
                l = new Live { Body = body, Fx = Instantiate(prefab), Above = above, Size = size };
                VfxBodies.SetOrder(l.Fx, above ? 104 : 101);
                _live[key] = l;
            }
            l.Seen = true;
        }

        private void Place(StatusEffectController st, Live l)
        {
            if (st == null || l.Fx == null) return;
            // stun halo floats above the head; the burn flame sits on the body's centre
            Vector3 p = l.Above
                ? VfxBodies.Top(l.Body, st.transform) + (Camera.main != null ? Camera.main.transform.up * stunAboveHead : Vector3.up * stunAboveHead)
                : VfxBodies.Centre(l.Body, st.transform);
            l.Fx.transform.position = VfxBodies.Lift(p, lift);
        }

        private void ClearOverlays()
        {
            foreach (var l in _live.Values) if (l.Fx != null) Destroy(l.Fx.gameObject);
            _live.Clear();
        }
    }
}
