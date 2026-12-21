using System.Collections;
using System.Collections.Generic;
using CBuilding.Heroes;
using CBuilding.Heroes.Ironworks;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Skill 1, Hex Barrier visuals (art in Art/Sprites/VFX/Ironworks/Skill1). On the barrier prefab.
    /// All cosmetic: the server reports what happened to the barrier, every client draws it.
    ///   - thrown core flies from the owner to the landing spot (E1), then the barrier unfolds (E2)
    ///     and loops its idle (E3)
    ///   - a hit that FP soaks rings the wall where it came from (E4)
    ///   - FP gone / broken: the walls shatter (E5)
    ///   - picked up (or replaced): the barrier folds away in a gold pulse (E6); on a real pickup each
    ///     ally inside gets a plate-snap and the orbiting DR plates for the length of the effect (E7)
    /// The old placeholder mesh is hidden on the barrier while the art is in use.
    /// The art was drawn so that scale 2 fits the barrier's default 3 unit radius.
    /// </summary>
    [RequireComponent(typeof(IronworksHexBarrier))]
    public class IronworksHexBarrierVfx : NetworkBehaviour
    {
        [Header("Effects")]
        [SerializeField] private PixelFxSprite projectileFx;
        [SerializeField] private PixelFxSprite deployFx;
        [Tooltip("Looping; child of the barrier.")]
        [SerializeField] private PixelFxSprite idleFx;
        [SerializeField] private PixelFxSprite hitFx;
        [SerializeField] private PixelFxSprite destroyedFx;
        [SerializeField] private PixelFxSprite pickupFx;
        [Tooltip("Looping DR plates on each ally inside at pickup; removed after the effect's duration.")]
        [SerializeField] private PixelFxSprite buffFx;
        [Tooltip("One-shot snap on each ally when the plates land.")]
        [SerializeField] private PixelFxSprite plateSnapFx;

        [Header("Timing / placement")]
        [Min(0.05f)] [SerializeField] private float throwDuration = 0.3f;
        [Min(0f)] [SerializeField] private float arcHeight = 1.1f;
        [Tooltip("How long the deploy animation runs before the idle loop takes over (frames / fps).")]
        [Min(0.05f)] [SerializeField] private float deployDuration = 0.9f;
        [Min(0f)] [SerializeField] private float hitMinGap = 0.12f;
        [Min(0f)] [SerializeField] private float hitHeight = 0.55f;
        [SerializeField] private float lift = 0.03f;
        [SerializeField] private bool hidePlaceholderMesh = true;
        [SerializeField] private int zoneOrder = 52;
        [SerializeField] private int overlayOrder = 104;

        private IronworksHexBarrier _barrier;
        private PixelFxSprite _idle;
        private Coroutine _intro;
        private float _lastHit;

        private void Awake() => _barrier = GetComponent<IronworksHexBarrier>();

        public override void OnNetworkSpawn()
        {
            if (hidePlaceholderMesh)
                foreach (var r in GetComponentsInChildren<MeshRenderer>(true)) r.enabled = false;

            if (IsServer)
            {
                _barrier.ServerAbsorbedHit += HandleHit;
                _barrier.ServerEnding += HandleEnding;
            }
            _intro = StartCoroutine(Intro());
        }

        public override void OnNetworkDespawn()
        {
            if (_barrier != null)
            {
                _barrier.ServerAbsorbedHit -= HandleHit;
                _barrier.ServerEnding -= HandleEnding;
            }
            if (_intro != null) StopCoroutine(_intro);
            if (_idle != null) Destroy(_idle.gameObject);
        }

        private Vector3 Ground() => VfxBodies.Lift(transform.position, lift);

        // ---------------- throw -> deploy -> idle ----------------

        private IEnumerator Intro()
        {
            Vector3 land = Ground();
            Vector3 from = _barrier.ThrowOrigin.Value;
            if (projectileFx != null && from != Vector3.zero && (from - transform.position).sqrMagnitude > 0.25f)
            {
                from = VfxBodies.Lift(from + Vector3.up * 0.8f, lift);
                PixelFxSprite core = Instantiate(projectileFx, from, Quaternion.identity);
                VfxBodies.SetOrder(core, overlayOrder);
                var cam = Camera.main;
                Vector3 up = cam != null ? cam.transform.up : Vector3.up;
                for (float t = 0f; t < throwDuration; t += Time.deltaTime)
                {
                    float k = t / throwDuration;
                    if (core != null) core.transform.position = Vector3.Lerp(from, land, k) + up * (Mathf.Sin(k * Mathf.PI) * arcHeight);
                    yield return null;
                }
                if (core != null) Destroy(core.gameObject);
            }

            PixelFxSprite deploy = PixelFxSprite.Spawn(deployFx, land, Vector3.zero);
            VfxBodies.SetOrder(deploy, zoneOrder);
            yield return new WaitForSeconds(deployDuration);

            if (idleFx != null)
            {
                _idle = Instantiate(idleFx, land, Quaternion.identity);
                VfxBodies.SetOrder(_idle, zoneOrder);
                _idle.transform.SetParent(transform, true);
            }
            _intro = null;
        }

        // ---------------- server reports ----------------

        private void HandleHit(Vector3 source)
        {
            if (Time.time - _lastHit < hitMinGap) return;
            Vector3 d = source - transform.position;
            d.y = 0f;
            if (d.sqrMagnitude < 0.01f) return;
            _lastHit = Time.time;
            HitRpc(transform.position + d.normalized * _barrier.radius);
        }

        private void HandleEnding()
        {
            bool shattered = !_barrier.WasPickedUp && _barrier.Broken;
            var allies = new List<ulong>();
            float duration = 0f;
            if (_barrier.WasPickedUp && _barrier.pickupDamageReduction != null)
            {
                duration = _barrier.pickupDamageReduction.duration;
                foreach (BaseHero hero in BaseHero.ActiveHeroes)
                {
                    if (hero != null && hero.IsAlive && _barrier.Contains(hero.transform.position) &&
                        hero.TryGetComponent(out NetworkObject no))
                        allies.Add(no.NetworkObjectId);
                }
            }
            EndRpc(shattered, allies.ToArray(), duration);
        }

        // ---------------- clients ----------------

        [Rpc(SendTo.Everyone, Delivery = RpcDelivery.Unreliable)]
        private void HitRpc(Vector3 wallPoint)
        {
            Vector3 p = VfxBodies.Lift(wallPoint + Vector3.up * hitHeight, lift);
            VfxBodies.SetOrder(PixelFxSprite.Spawn(hitFx, p, Vector3.zero), overlayOrder);
        }

        [Rpc(SendTo.Everyone)]
        private void EndRpc(bool shattered, ulong[] allyIds, float buffDuration)
        {
            if (_idle != null) { Destroy(_idle.gameObject); _idle = null; }
            if (_intro != null) { StopCoroutine(_intro); _intro = null; }
            VfxBodies.SetOrder(PixelFxSprite.Spawn(shattered ? destroyedFx : pickupFx, Ground(), Vector3.zero), zoneOrder);

            var nm = NetworkManager.Singleton;
            if (nm == null || allyIds == null) return;
            foreach (ulong id in allyIds)
            {
                if (!nm.SpawnManager.SpawnedObjects.TryGetValue(id, out NetworkObject ally) || ally == null) continue;
                Vector3 centre = VfxBodies.Centre(VfxBodies.BodyOf(ally.gameObject), ally.transform);
                PixelFxSprite snap = PixelFxSprite.Spawn(plateSnapFx, VfxBodies.Lift(centre, lift), Vector3.zero);
                if (snap != null) { VfxBodies.SetOrder(snap, overlayOrder + 1); snap.transform.SetParent(ally.transform, true); }

                if (buffFx == null || buffDuration <= 0f) continue;
                PixelFxSprite buff = Instantiate(buffFx, VfxBodies.Lift(centre, lift), Quaternion.identity);
                VfxBodies.SetOrder(buff, overlayOrder);
                buff.transform.SetParent(ally.transform, true);
                Destroy(buff.gameObject, buffDuration);
            }
        }
    }
}
