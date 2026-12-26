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
    ///   - a Fortification Points bar over the barrier, shown once it has been damaged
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

        [Header("Fortification Points bar")]
        [SerializeField] private Vector2 fpBarSize = new(1.6f, 0.1f);
        [Min(0f)] [SerializeField] private float fpBarHeight = 1.7f;
        [SerializeField] private Color fpBarColor = new(0.36f, 0.88f, 1f, 1f);
        [SerializeField] private Color fpBarBackColor = new(0.07f, 0.09f, 0.18f, 0.85f);

        [Header("Timing / placement")]
        [Min(0.05f)] [SerializeField] private float throwDuration = 0.3f;
        [Min(0f)] [SerializeField] private float arcHeight = 1.1f;
        [Tooltip("How long the deploy animation runs before the idle loop takes over (frames / fps).")]
        [Min(0.05f)] [SerializeField] private float deployDuration = 0.9f;
        [Min(0f)] [SerializeField] private float hitMinGap = 0.12f;
        [Min(0f)] [SerializeField] private float hitHeight = 0.55f;
        [Tooltip("Pulled this far towards the camera (invisible on screen: orthographic) so the floor doesn't cut the lower half of the art.")]
        [SerializeField] private float lift = 1.5f;
        [SerializeField] private bool hidePlaceholderMesh = true;
        [Tooltip("The barrier itself: just under the bodies (0), so whoever stands inside stays visible.")]
        [SerializeField] private int zoneOrder = -1;
        [SerializeField] private int overlayOrder = 104;

        private IronworksHexBarrier _barrier;
        private PixelFxSprite _idle;
        private Coroutine _intro;
        private float _lastHit;
        private Transform _fpBar;
        private Transform _fpFill;
        private static Sprite _pixel;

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
            _barrier.FortificationPoints.OnValueChanged += HandleFpChanged;
            RefreshFpBar(_barrier.FortificationPoints.Value);
            _intro = StartCoroutine(Intro());
        }

        public override void OnNetworkDespawn()
        {
            if (_barrier != null)
            {
                _barrier.ServerAbsorbedHit -= HandleHit;
                _barrier.ServerEnding -= HandleEnding;
                _barrier.FortificationPoints.OnValueChanged -= HandleFpChanged;
            }
            if (_intro != null) StopCoroutine(_intro);
            if (_idle != null) Destroy(_idle.gameObject);
        }

        private Vector3 Ground() => VfxBodies.Lift(transform.position, lift);

        // ---------------- FP bar (every client, from the synced FP) ----------------

        private void HandleFpChanged(float previous, float current) => RefreshFpBar(current);

        private void RefreshFpBar(float fp)
        {
            float k = Mathf.Clamp01(fp / _barrier.maxFortificationPoints);
            // 0 is also the value before the server fills it at spawn.
            bool show = k > 0f && k < 1f;
            if (show && _fpBar == null) BuildFpBar();
            if (_fpBar == null) return;
            _fpBar.gameObject.SetActive(show);
            _fpFill.localScale = new Vector3(fpBarSize.x * k, fpBarSize.y, 1f);
            _fpFill.localPosition = new Vector3(-fpBarSize.x * (1f - k) * 0.5f, 0f, 0f);
        }

        private void BuildFpBar()
        {
            if (_pixel == null)
            {
                Texture2D white = Texture2D.whiteTexture;
                _pixel = Sprite.Create(white, new Rect(0, 0, white.width, white.height), new Vector2(0.5f, 0.5f), white.width);
            }
            _fpBar = new GameObject("FpBar").transform;
            _fpBar.SetParent(transform, false);
            const float border = 0.05f;
            BarPart("Back", fpBarBackColor, overlayOrder + 2).localScale = new Vector3(fpBarSize.x + border, fpBarSize.y + border, 1f);
            _fpFill = BarPart("Fill", fpBarColor, overlayOrder + 3);
        }

        private Transform BarPart(string partName, Color color, int order)
        {
            var part = new GameObject(partName).AddComponent<SpriteRenderer>();
            part.sprite = _pixel;
            part.color = color;
            part.sortingOrder = order;
            part.transform.SetParent(_fpBar, false);
            return part.transform;
        }

        private void LateUpdate()
        {
            var cam = Camera.main;
            if (_fpBar == null || cam == null) return;
            _fpBar.SetPositionAndRotation(Ground() + cam.transform.up * fpBarHeight, cam.transform.rotation);
        }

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
