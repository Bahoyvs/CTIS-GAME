using System.Collections;
using System.Collections.Generic;
using CBuilding.Heroes;
using CBuilding.Heroes.Ironworks;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Skill 2, Magnetic Pylon visuals (art in Art/Sprites/VFX/Ironworks/Skill2). On the pylon prefab.
    /// Cosmetic: the server reports, every client draws.
    ///   - thrown spire flies from the owner (F1), plants and unfolds its crown (F2), then idles (F3)
    ///   - one tiling tether per connected hero, redrawn every frame from the synced list (F4)
    ///   - the periodic tether Shield sends a bead down each tether and pops a hex shield on the ally (F5)
    ///   - an enemy crossing a tether is jolted (F6) and wears the slow dial under its feet (F7)
    ///   - destroyed / replaced: the pylon breaks apart (F8)
    ///   - picked up: it folds away and streams into the owner (F9); every ally gets the charge burst
    ///     (F9) and a speed trail for the length of the boost (F10)
    /// The old placeholder mesh and LineRenderer are hidden while the art is in use.
    /// </summary>
    [RequireComponent(typeof(IronworksMagneticPylon))]
    public class IronworksPylonVfx : NetworkBehaviour
    {
        [Header("Pylon")]
        [SerializeField] private PixelFxSprite projectileFx;
        [SerializeField] private PixelFxSprite deployFx;
        [Tooltip("Looping; child of the pylon.")]
        [SerializeField] private PixelFxSprite idleFx;
        [SerializeField] private PixelFxSprite destroyedFx;
        [SerializeField] private PixelFxSprite foldFx;
        [SerializeField] private PixelFxSprite retractStreamFx;

        [Header("Tether")]
        [Tooltip("Tiled (Draw Mode: Tiled), looping, pivot on its left end.")]
        [SerializeField] private PixelFxSprite tetherFx;
        [SerializeField] private PixelFxSprite pulseBeadFx;
        [SerializeField] private PixelFxSprite pulsePopFx;
        [SerializeField] private PixelFxSprite zapFx;
        [SerializeField] private PixelFxSprite slowedFx;

        [Header("Pickup, allies")]
        [SerializeField] private PixelFxSprite allyBurstFx;
        [SerializeField] private PixelFxSprite speedTrailFx;

        [Header("Timing / placement")]
        [Min(0.05f)] [SerializeField] private float throwDuration = 0.3f;
        [Min(0f)] [SerializeField] private float arcHeight = 1.2f;
        [Min(0.05f)] [SerializeField] private float deployDuration = 0.9f;
        [Tooltip("The gem's height above the pylon's base; tethers leave from here.")]
        [Min(0f)] [SerializeField] private float headHeight = 0.95f;
        [Tooltip("How far down an ally's body the tether ties on, from its centre.")]
        [SerializeField] private float tetherDrop = 0.05f;
        [Min(0.05f)] [SerializeField] private float beadDuration = 0.35f;
        [Min(0.05f)] [SerializeField] private float streamDuration = 0.5f;
        [Min(0f)] [SerializeField] private float zapMinGap = 0.8f;
        [Tooltip("Pulled this far towards the camera (invisible on screen: orthographic) so the floor doesn't cut the lower half of the art.")]
        [SerializeField] private float lift = 0.5f;
        [SerializeField] private bool hidePlaceholder = true;
        [SerializeField] private int zoneOrder = 52;
        [SerializeField] private int overlayOrder = 104;
        [SerializeField] private int tetherOrder = 100;

        private IronworksMagneticPylon _pylon;
        private PixelFxSprite _idle;
        private Coroutine _intro;
        private bool _planted;
        private readonly Dictionary<ulong, PixelFxSprite> _tethers = new();
        private readonly List<ulong> _stale = new();
        private readonly Dictionary<ulong, float> _lastZap = new();
        private readonly Dictionary<ulong, (PixelFxSprite fx, float until)> _slowed = new();

        private void Awake() => _pylon = GetComponent<IronworksMagneticPylon>();

        public override void OnNetworkSpawn()
        {
            if (hidePlaceholder)
            {
                foreach (var r in GetComponentsInChildren<MeshRenderer>(true)) r.enabled = false;
                if (_pylon.tetherLine != null) _pylon.tetherLine.enabled = false;
            }
            if (IsServer)
            {
                _pylon.ServerShieldPulsed += HandlePulse;
                _pylon.ServerSlowed += HandleSlowed;
                _pylon.ServerEnding += HandleEnding;
            }
            _intro = StartCoroutine(Intro());
        }

        public override void OnNetworkDespawn()
        {
            if (_pylon != null)
            {
                _pylon.ServerShieldPulsed -= HandlePulse;
                _pylon.ServerSlowed -= HandleSlowed;
                _pylon.ServerEnding -= HandleEnding;
            }
            if (_intro != null) StopCoroutine(_intro);
            foreach (var kv in _tethers) if (kv.Value != null) Destroy(kv.Value.gameObject);
            _tethers.Clear();
            foreach (var kv in _slowed) if (kv.Value.fx != null) Destroy(kv.Value.fx.gameObject);
            _slowed.Clear();
            if (_idle != null) Destroy(_idle.gameObject);
        }

        private Vector3 Ground() => VfxBodies.Lift(transform.position, lift);

        private Vector3 Head()
        {
            var cam = Camera.main;
            return Ground() + (cam != null ? cam.transform.up : Vector3.up) * headHeight;
        }

        private static NetworkObject Find(ulong id)
        {
            var nm = NetworkManager.Singleton;
            return nm != null && nm.SpawnManager.SpawnedObjects.TryGetValue(id, out NetworkObject o) ? o : null;
        }

        // ---------------- throw -> plant -> idle ----------------

        private IEnumerator Intro()
        {
            Vector3 land = Ground();
            Vector3 from = _pylon.ThrowOrigin.Value;
            if (projectileFx != null && from != Vector3.zero && (from - transform.position).sqrMagnitude > 0.25f)
            {
                from = VfxBodies.Lift(from + Vector3.up * 0.8f, lift);
                PixelFxSprite spire = Instantiate(projectileFx, from, Quaternion.identity);
                VfxBodies.SetOrder(spire, overlayOrder);
                var cam = Camera.main;
                Vector3 up = cam != null ? cam.transform.up : Vector3.up;
                for (float t = 0f; t < throwDuration; t += Time.deltaTime)
                {
                    float k = t / throwDuration;
                    if (spire != null) spire.transform.position = Vector3.Lerp(from, land, k) + up * (Mathf.Sin(k * Mathf.PI) * arcHeight);
                    yield return null;
                }
                if (spire != null) Destroy(spire.gameObject);
            }

            VfxBodies.SetOrder(PixelFxSprite.Spawn(deployFx, land, Vector3.zero), zoneOrder);
            _planted = true;
            yield return new WaitForSeconds(deployDuration);

            if (idleFx != null)
            {
                _idle = Instantiate(idleFx, land, Quaternion.identity);
                VfxBodies.SetOrder(_idle, zoneOrder);
                _idle.transform.SetParent(transform, true);
            }
            _intro = null;
        }

        // ---------------- tethers (every client, from the synced list) ----------------

        private void Update()
        {
            ClearExpiredSlows();
            if (tetherFx == null || !_planted) return;

            Vector3 head = Head();
            _stale.Clear();
            foreach (var kv in _tethers) _stale.Add(kv.Key);

            for (int ci = 0; ci < _pylon.ConnectedCount; ci++)
            {
                ulong id = _pylon.ConnectedAt(ci);
                NetworkObject ally = Find(id);
                if (ally == null) continue;
                _stale.Remove(id);
                if (!_tethers.TryGetValue(id, out PixelFxSprite fx) || fx == null)
                {
                    fx = Instantiate(tetherFx, head, Quaternion.identity);
                    VfxBodies.SetOrder(fx, tetherOrder);
                    _tethers[id] = fx;
                }
                Vector3 end = AllyPoint(ally);
                fx.transform.position = head;
                VfxBodies.StretchTiled(fx, end - head);
            }

            foreach (ulong id in _stale)
            {
                if (_tethers.TryGetValue(id, out PixelFxSprite fx) && fx != null) Destroy(fx.gameObject);
                _tethers.Remove(id);
            }
        }

        private Vector3 AllyPoint(NetworkObject ally)
        {
            var cam = Camera.main;
            Vector3 c = VfxBodies.Centre(VfxBodies.BodyOf(ally.gameObject), ally.transform);
            return VfxBodies.Lift(cam != null ? c - cam.transform.up * tetherDrop : c, lift);
        }

        // ---------------- server reports ----------------

        private void HandlePulse(IReadOnlyList<BaseHero> heroes)
        {
            var ids = new List<ulong>();
            foreach (BaseHero h in heroes)
                if (h != null && h.TryGetComponent(out NetworkObject no)) ids.Add(no.NetworkObjectId);
            if (ids.Count > 0) PulseRpc(ids.ToArray());
        }

        private void HandleSlowed(GameObject enemy)
        {
            if (enemy == null) return;
            ulong id = 0;
            var no = enemy.GetComponentInParent<NetworkObject>();
            if (no != null) id = no.NetworkObjectId;
            if (_lastZap.TryGetValue(id, out float last) && Time.time - last < zapMinGap) return;
            _lastZap[id] = Time.time;
            // Reports come at most every zapMinGap: the dial must outlast that gap or it blinks on an enemy
            // that stays on the tether.
            float duration = Mathf.Max(_pylon.tetherSlow != null ? _pylon.tetherSlow.duration : 1.5f, zapMinGap + 0.25f);
            ZapRpc(id, enemy.transform.position, duration);
        }

        private void HandleEnding()
        {
            bool picked = _pylon.WasPickedUp;
            var allies = new List<ulong>();
            float boost = 0f;
            if (picked)
            {
                if (_pylon.pickupSpeedBoost != null) boost = _pylon.pickupSpeedBoost.duration;
                foreach (BaseHero h in _pylon.ServerConnectedHeroes)
                    if (h != null && h.IsAlive && h.TryGetComponent(out NetworkObject no)) allies.Add(no.NetworkObjectId);
            }
            ulong owner = _pylon.Kit != null ? _pylon.Kit.NetworkObjectId : 0;
            EndRpc(picked, owner, allies.ToArray(), boost);
        }

        // ---------------- clients ----------------

        [Rpc(SendTo.Everyone, Delivery = RpcDelivery.Unreliable)]
        private void PulseRpc(ulong[] allyIds)
        {
            Vector3 head = Head();
            foreach (ulong id in allyIds)
            {
                NetworkObject ally = Find(id);
                if (ally != null) StartCoroutine(Bead(head, ally));
            }
        }

        private IEnumerator Bead(Vector3 head, NetworkObject ally)
        {
            PixelFxSprite bead = Instantiate(pulseBeadFx, head, Quaternion.identity);
            VfxBodies.SetOrder(bead, tetherOrder + 2);
            for (float t = 0f; t < beadDuration; t += Time.deltaTime)
            {
                if (ally == null || bead == null) break;
                Vector3 end = AllyPoint(ally);
                bead.SetDirection(end - head);
                bead.transform.position = Vector3.Lerp(head, end, t / beadDuration);
                yield return null;
            }
            if (bead != null) Destroy(bead.gameObject);
            if (ally == null) yield break;
            PixelFxSprite pop = PixelFxSprite.Spawn(pulsePopFx, AllyPoint(ally), Vector3.zero);
            if (pop != null) { VfxBodies.SetOrder(pop, overlayOrder + 1); pop.transform.SetParent(ally.transform, true); }
        }

        [Rpc(SendTo.Everyone, Delivery = RpcDelivery.Unreliable)]
        private void ZapRpc(ulong enemyId, Vector3 where, float duration)
        {
            NetworkObject enemy = enemyId != 0 ? Find(enemyId) : null;
            Transform follow = enemy != null ? enemy.transform : null;
            Vector3 feet = follow != null ? VfxBodies.Feet(VfxBodies.BodyOf(enemy.gameObject), follow) : where;
            feet = VfxBodies.Lift(feet, lift);

            PixelFxSprite zap = PixelFxSprite.Spawn(zapFx, feet, Vector3.zero);
            if (zap != null)
            {
                VfxBodies.SetOrder(zap, overlayOrder);
                if (follow != null) zap.transform.SetParent(follow, true);
            }
            if (follow == null || slowedFx == null) return;

            if (_slowed.TryGetValue(enemyId, out var s) && s.fx != null)
            {
                _slowed[enemyId] = (s.fx, Time.time + duration);
                return;
            }
            PixelFxSprite ring = Instantiate(slowedFx, feet, Quaternion.identity);
            VfxBodies.SetOrder(ring, zoneOrder + 1);
            ring.transform.SetParent(follow, true);
            _slowed[enemyId] = (ring, Time.time + duration);
        }

        private void ClearExpiredSlows()
        {
            if (_slowed.Count == 0) return;
            _stale.Clear();
            foreach (var kv in _slowed)
                if (kv.Value.fx == null || Time.time >= kv.Value.until) _stale.Add(kv.Key);
            foreach (ulong id in _stale)
            {
                if (_slowed[id].fx != null) Destroy(_slowed[id].fx.gameObject);
                _slowed.Remove(id);
            }
        }

        [Rpc(SendTo.Everyone)]
        private void EndRpc(bool picked, ulong ownerId, ulong[] allyIds, float boostDuration)
        {
            if (_idle != null) { Destroy(_idle.gameObject); _idle = null; }
            if (_intro != null) { StopCoroutine(_intro); _intro = null; }
            foreach (var kv in _tethers) if (kv.Value != null) Destroy(kv.Value.gameObject);
            _tethers.Clear();
            _planted = false;

            if (!picked)
            {
                VfxBodies.SetOrder(PixelFxSprite.Spawn(destroyedFx, Ground(), Vector3.zero), zoneOrder);
                return;
            }

            VfxBodies.SetOrder(PixelFxSprite.Spawn(foldFx, Ground(), Vector3.zero), zoneOrder);
            NetworkObject owner = ownerId != 0 ? Find(ownerId) : null;
            if (owner != null) StartCoroutine(Stream(Head(), owner));

            if (allyIds == null) return;
            Vector3 fromPylon = transform.position;
            foreach (ulong id in allyIds)
            {
                NetworkObject ally = Find(id);
                if (ally == null) continue;
                Vector3 away = ally.transform.position - fromPylon;
                away.y = 0f;
                if (away.sqrMagnitude < 0.01f) away = Vector3.right;
                Vector3 c = VfxBodies.Lift(VfxBodies.Centre(VfxBodies.BodyOf(ally.gameObject), ally.transform), lift);
                PixelFxSprite burst = PixelFxSprite.Spawn(allyBurstFx, c, away);
                if (burst != null) { VfxBodies.SetOrder(burst, overlayOrder + 1); burst.transform.SetParent(ally.transform, true); }

                if (speedTrailFx == null || boostDuration <= 0f) continue;
                PixelFxSprite trail = Instantiate(speedTrailFx, c, Quaternion.identity);
                VfxBodies.SetOrder(trail, overlayOrder - 1);
                var follow = trail.gameObject.GetComponent<PixelFxFollowFeet>();
                if (follow == null) follow = trail.gameObject.AddComponent<PixelFxFollowFeet>();
                follow.target = ally.transform;
                follow.lift = lift;
                Destroy(trail.gameObject, boostDuration);
            }
        }

        private IEnumerator Stream(Vector3 from, NetworkObject owner)
        {
            PixelFxSprite fx = Instantiate(retractStreamFx, from, Quaternion.identity);
            VfxBodies.SetOrder(fx, overlayOrder);
            var cam = Camera.main;
            for (float t = 0f; t < streamDuration; t += Time.deltaTime)
            {
                if (fx == null || owner == null) break;
                Vector3 to = VfxBodies.Centre(VfxBodies.BodyOf(owner.gameObject), owner.transform);
                fx.SetDirection(to - from);
                fx.transform.position = Vector3.Lerp(from, to, t / streamDuration);
                yield return null;
            }
            if (fx != null) Destroy(fx.gameObject);
        }
    }
}
