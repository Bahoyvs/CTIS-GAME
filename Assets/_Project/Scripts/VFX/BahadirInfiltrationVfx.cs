using CBuilding.StatusEffects;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Bahadır's Feature (Infiltration) visuals. Driven by the replicated Stealth control flag,
    /// so every peer plays them without extra network traffic:
    ///   - F-01 enter burst and F-05 exit burst at his body when Stealth turns on / off;
    ///   - his body fades to <see cref="stealthAlpha"/> and gets the F-02 hologram shimmer, masked
    ///     to his current sprite (any facing, any frame) with a SpriteMask;
    ///   - F-03 trail bits dropped at his feet every <see cref="trailSpacing"/> metres while stealthed.
    /// F-04 (the stun on enemies he runs through) is the one server-driven part: the server sees
    /// every Stun applied (<see cref="StatusEffectController.OnAnyStunApplied"/>), keeps those
    /// caused by this hero while stealthed, and tells everyone to play the spark on that enemy.
    ///
    /// Enemies are AI, so "allies still see him" is everyone: nothing here is hidden per viewer.
    /// </summary>
    public class BahadirInfiltrationVfx : NetworkBehaviour
    {
        [Header("One-shot effects")]
        [Tooltip("F-01 — VFX_Bahadir_InfiltrationEnter.")]
        [SerializeField] private PixelFxSprite enterFx;
        [Tooltip("F-05 — VFX_Bahadir_InfiltrationExit.")]
        [SerializeField] private PixelFxSprite exitFx;
        [Tooltip("F-03 — VFX_Bahadir_StealthTrail.")]
        [SerializeField] private PixelFxSprite trailFx;
        [Tooltip("F-04 — VFX_Bahadir_PassThroughStun.")]
        [SerializeField] private PixelFxSprite stunHitFx;

        [Header("F-02 shimmer (masked to his sprite)")]
        [SerializeField] private Sprite[] shimmerFrames;
        [SerializeField] private float shimmerFps = 10f;
        [Tooltip("Unlit sprite material, so the shimmer glows the same in any lighting.")]
        [SerializeField] private Material shimmerMaterial;

        [Header("Body")]
        [Tooltip("His body SpriteRenderer. Empty = the child named \"Sprite\".")]
        [SerializeField] private SpriteRenderer body;
        [Range(0f, 1f)] [SerializeField] private float stealthAlpha = 0.4f;
        [Min(0.1f)] [SerializeField] private float trailSpacing = 0.7f;
        [Tooltip("His feet, in world units below the body sprite's centre (28 px at 64 PPU).")]
        [SerializeField] private float feetBelowCentre = 0.44f;
        [Tooltip("Height above an enemy's root where the F-04 spark plays.")]
        [SerializeField] private float stunHitHeight = 0.5f;
        [Tooltip("The pass-through stun re-applies every tick while he overlaps an enemy; play the spark at most this often per enemy.")]
        [Min(0f)] [SerializeField] private float stunHitCooldown = 1f;

        private StatusEffectController _status;
        private SpriteRenderer _shimmer;
        private SpriteMask _mask;
        private bool _stealthed;
        private float _shimmerTime;
        private Vector3 _lastTrailPos;
        private readonly System.Collections.Generic.Dictionary<StatusEffectController, float> _lastStunHit = new();

        private void Awake()
        {
            _status = GetComponent<StatusEffectController>();
            if (body == null)
            {
                foreach (var r in GetComponentsInChildren<SpriteRenderer>(true))
                    if (r.gameObject.name == "Sprite") { body = r; break; }
            }
        }

        public override void OnNetworkSpawn()
        {
            if (_status != null)
            {
                _status.OnControlFlagsChanged += HandleControlFlagsChanged;
                if (_status.IsStealthed) SetStealthed(true, playBurst: false); // late join
            }
            if (IsServer) StatusEffectController.OnAnyStunApplied += HandleAnyStunApplied;
        }

        public override void OnNetworkDespawn()
        {
            if (_status != null) _status.OnControlFlagsChanged -= HandleControlFlagsChanged;
            StatusEffectController.OnAnyStunApplied -= HandleAnyStunApplied;
            SetStealthed(false, playBurst: false);
        }

        private void HandleControlFlagsChanged(ControlFlags previous, ControlFlags current)
        {
            bool on = (current & ControlFlags.Stealth) != 0;
            if (on != _stealthed) SetStealthed(on, playBurst: true);
        }

        private void SetStealthed(bool on, bool playBurst)
        {
            _stealthed = on;
            if (body != null)
            {
                Color c = body.color;
                c.a = on ? stealthAlpha : 1f;
                body.color = c;
            }

            if (on) EnsureShimmer();
            if (_shimmer != null) _shimmer.enabled = on;
            if (_mask != null) _mask.enabled = on;

            _shimmerTime = 0f;
            _lastTrailPos = transform.position;
            _lastStunHit.Clear();
            if (playBurst) Play(on ? enterFx : exitFx, BodyPosition);
        }

        private Vector3 BodyPosition => body != null ? body.transform.position : transform.position + Vector3.up * 0.5f;

        private void EnsureShimmer()
        {
            if (_shimmer != null || body == null || shimmerFrames == null || shimmerFrames.Length == 0) return;

            // The mask lives on its own child so it can mirror body.flipX (SpriteMask has no flip).
            var maskGo = new GameObject("StealthMask");
            maskGo.transform.SetParent(body.transform, false);
            _mask = maskGo.AddComponent<SpriteMask>();
            _mask.alphaCutoff = 0.5f;
            _mask.isCustomRangeActive = true; // only touch the shimmer, never other sprites
            _mask.backSortingLayerID = body.sortingLayerID;
            _mask.backSortingOrder = body.sortingOrder;
            _mask.frontSortingLayerID = body.sortingLayerID;
            _mask.frontSortingOrder = body.sortingOrder + 1;

            var shimmerGo = new GameObject("StealthShimmer");
            shimmerGo.transform.SetParent(body.transform, false);
            _shimmer = shimmerGo.AddComponent<SpriteRenderer>();
            if (shimmerMaterial != null) _shimmer.sharedMaterial = shimmerMaterial;
            _shimmer.sortingLayerID = body.sortingLayerID;
            _shimmer.sortingOrder = body.sortingOrder + 1;
            _shimmer.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            _shimmer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _shimmer.receiveShadows = false;
        }

        private void LateUpdate()
        {
            if (!_stealthed) return;

            if (_shimmer != null && body != null)
            {
                _mask.sprite = body.sprite;
                _mask.transform.localScale = new Vector3(body.flipX ? -1f : 1f, body.flipY ? -1f : 1f, 1f);
                _shimmerTime += Time.deltaTime;
                _shimmer.sprite = shimmerFrames[Mathf.FloorToInt(_shimmerTime * shimmerFps) % shimmerFrames.Length];
            }

            Vector3 pos = transform.position, delta = pos - _lastTrailPos;
            delta.y = 0f;
            if (delta.sqrMagnitude >= trailSpacing * trailSpacing)
            {
                _lastTrailPos = pos;
                Play(trailFx, body != null ? body.transform.position - body.transform.up * feetBelowCentre : pos);
            }
        }

        // ---- F-04: server sees the stun, everyone plays the spark ----

        private void HandleAnyStunApplied(StatusEffectController target, EffectDataSO data, GameObject source)
        {
            if (source != gameObject || target == null || _status == null || !_status.IsStealthed) return;
            if (_lastStunHit.TryGetValue(target, out float last) && Time.time - last < stunHitCooldown) return;
            _lastStunHit[target] = Time.time;
            PlayStunHitRpc(target.transform.position + Vector3.up * stunHitHeight);
        }

        [Rpc(SendTo.Everyone)]
        private void PlayStunHitRpc(Vector3 position) => Play(stunHitFx, position);

        private static void Play(PixelFxSprite prefab, Vector3 position)
        {
            if (prefab != null) PixelFxSprite.Spawn(prefab, position, Vector3.zero);
        }
    }
}
