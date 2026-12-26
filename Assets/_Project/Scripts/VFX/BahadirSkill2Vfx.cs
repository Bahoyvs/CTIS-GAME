using System.Collections;
using System.Collections.Generic;
using CBuilding.Abilities;
using CBuilding.Abilities.Delivery;
using CBuilding.Enemies;
using CBuilding.Heroes.Bahadir;
using CBuilding.StatusEffects;
using CBuilding.UI;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Bahadır's Skill 2 (Insecure Payload) visuals. The mark projectile's own look is on
    /// Bahadır_SpyWare (AbilityProjectileVfx); the rest is here:
    ///   - V-01 + V-02: whenever HE applies Spyware (the shot, or the free re-upload on a stun in
    ///     the chain window), a short upload beam from him to the target and the infection burst;
    ///   - V-03b: a chip spark on Spyware'd enemies every tick (the overlay itself, V-03a, is a status
    ///     overlay on <see cref="BahadirSkill1Vfx"/>). Timed on each peer, not synced to the server tick;
    ///   - V-04 + V-05: when a marked enemy dies the virus flies back to him and orbits him for the
    ///     chain window, blinking in its last second; it vanishes when the window closes;
    ///   - V-06: on the owner's HUD, the cooldown-refund flash over the Skill 2 icon.
    /// </summary>
    public class BahadirSkill2Vfx : NetworkBehaviour
    {
        [Tooltip("Fx_Spyware.")]
        [SerializeField] private EffectDataSO spyware;

        [Header("V-01 / V-02 infection")]
        [Tooltip("Tiled, looping beam segment.")]
        [SerializeField] private PixelFxSprite beamFx;
        [SerializeField] private float beamSeconds = 0.25f;
        [SerializeField] private PixelFxSprite infectFx;

        [Header("V-03b chip ticks")]
        [SerializeField] private PixelFxSprite chipFx;

        [Header("V-04 / V-05 returning virus")]
        [SerializeField] private PixelFxSprite returnFx;
        [SerializeField] private float returnSpeed = 9f;
        [SerializeField] private PixelFxSprite hoverFx;
        [SerializeField] private PixelFxSprite hoverExpiringFx;
        [SerializeField] private float expiringSeconds = 1f;
        [Tooltip("Orbit radius on the ground plane; drawn flattened by the isometric camera.")]
        [SerializeField] private float orbitRadius = 0.55f;
        [SerializeField] private float orbitDegreesPerSecond = 220f;

        [Header("V-06 HUD")]
        [SerializeField] private Sprite[] refundFrames;
        [SerializeField] private float refundFps = 20f;

        [Header("Bodies")]
        [Tooltip("Enemy sprites have a centre pivot; their feet are this far below the centre.")]
        [SerializeField] private float enemyFeetBelowCentre = 0.28f;

        private Coroutine _virusRoutine;
        private GameObject _hover;
        private readonly Dictionary<StatusEffectController, float> _nextChip = new();
        private readonly List<StatusEffectController> _gone = new();
        private float _scanTimer;

        public override void OnNetworkSpawn()
        {
            if (!IsServer) return;
            ApplyStatusEffectSO.OnAnyStatusApplied += HandleStatusApplied;
            BahadirSkill2Runtime.OnVirusReturned += HandleVirusReturned;
            BahadirSkill2Runtime.OnChainWindowClosed += HandleWindowClosed;
        }

        public override void OnNetworkDespawn()
        {
            ApplyStatusEffectSO.OnAnyStatusApplied -= HandleStatusApplied;
            BahadirSkill2Runtime.OnVirusReturned -= HandleVirusReturned;
            BahadirSkill2Runtime.OnChainWindowClosed -= HandleWindowClosed;
            StopVirus();
        }

        // ---------------- server → everyone ----------------

        private void HandleStatusApplied(EffectDataSO effect, GameObject caster, GameObject target)
        {
            if (caster != gameObject || target == null || spyware == null || effect != spyware) return;
            if (!target.TryGetComponent(out NetworkObject no)) return;
            PlayInfectRpc(new NetworkObjectReference(no));
        }

        private void HandleVirusReturned(GameObject caster, Vector3 from, float window)
        {
            if (caster != gameObject) return;
            PlayVirusReturnRpc(from + Vector3.up * 0.5f, window);
        }

        private void HandleWindowClosed(GameObject caster)
        {
            if (caster != gameObject) return;
            EndVirusRpc();
        }

        [Rpc(SendTo.Everyone)]
        private void PlayInfectRpc(NetworkObjectReference targetRef)
        {
            if (!targetRef.TryGet(out NetworkObject target)) return;
            var body = target.GetComponentInChildren<SpriteRenderer>();
            Vector3 centre = body != null ? body.transform.position : target.transform.position;
            Vector3 feet = centre - (body != null ? body.transform.up : Vector3.up) * enemyFeetBelowCentre;

            PixelFxSprite.Spawn(infectFx, feet, Vector3.zero);

            if (beamFx == null) return;
            Vector3 from = MyBodyCentre(), d = centre - from;
            var cam = Camera.main;
            if (cam == null) return;
            float sx = Vector3.Dot(d, cam.transform.right), sy = Vector3.Dot(d, cam.transform.up);
            var beam = PixelFxSprite.Spawn(beamFx, from, d);
            if (beam == null) return;
            if (beam.TryGetComponent(out SpriteRenderer r)) r.size = new Vector2(Mathf.Sqrt(sx * sx + sy * sy), r.size.y);
            Destroy(beam.gameObject, beamSeconds);
        }

        [Rpc(SendTo.Everyone)]
        private void PlayVirusReturnRpc(Vector3 from, float window)
        {
            StopVirus();
            _virusRoutine = StartCoroutine(VirusRoutine(from, window));
            if (IsOwner && refundFrames != null && refundFrames.Length > 0)
            {
                var bar = FindFirstObjectByType<AbilityBarController>();
                if (bar != null) bar.PlaySlotFlash(AbilitySlot.Skill2, refundFrames, refundFps);
            }
        }

        [Rpc(SendTo.Everyone)]
        private void EndVirusRpc() => StopVirus();

        // ---------------- the virus: fly home, then orbit ----------------

        private IEnumerator VirusRoutine(Vector3 from, float window)
        {
            float start = Time.time;
            if (returnFx != null)
            {
                var orb = Instantiate(returnFx, from, Quaternion.identity);
                _hover = orb.gameObject;
                Vector3 p = from;
                while (true)
                {
                    Vector3 to = MyBodyCentre(), d = to - p;
                    float step = returnSpeed * Time.deltaTime;
                    if (d.magnitude <= step || Time.time - start > 2f) break;
                    p += d.normalized * step;
                    orb.transform.position = p;
                    orb.SetDirection(d);
                    yield return null;
                }
                Destroy(orb.gameObject);
                _hover = null;
            }

            if (hoverFx == null) { _virusRoutine = null; yield break; }
            float angle = 0f;
            bool expiring = false;
            var fx = Instantiate(hoverFx);
            _hover = fx.gameObject;
            while (Time.time - start < window + 0.5f) // the server ends it; this is only a safety net
            {
                if (!expiring && hoverExpiringFx != null && window - (Time.time - start) <= expiringSeconds)
                {
                    expiring = true;
                    Destroy(fx.gameObject);
                    fx = Instantiate(hoverExpiringFx);
                    _hover = fx.gameObject;
                }
                angle += orbitDegreesPerSecond * Time.deltaTime;
                float rad = angle * Mathf.Deg2Rad;
                Vector3 offset = new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad)) * orbitRadius;
                fx.transform.position = MyBodyCentre() + offset;
                // behind him on the far half of the orbit
                var cam = Camera.main;
                if (cam != null && fx.TryGetComponent(out SpriteRenderer r))
                    r.sortingOrder = Vector3.Dot(offset, cam.transform.forward) > 0f ? -1 : 100;
                yield return null;
            }
            StopVirus();
        }

        private void StopVirus()
        {
            if (_virusRoutine != null) { StopCoroutine(_virusRoutine); _virusRoutine = null; }
            if (_hover != null) { Destroy(_hover); _hover = null; }
        }

        private Vector3 MyBodyCentre()
        {
            var t = transform.Find("Sprite");
            return t != null ? t.position : transform.position + Vector3.up * 0.5f;
        }

        // ---------------- V-03b chip ticks, on every peer ----------------

        // One Bahadır per peer draws everyone's ticks: the lowest network id.
        private bool IsTickOwner()
        {
            foreach (var other in FindObjectsByType<BahadirSkill2Vfx>(FindObjectsSortMode.None))
                if (other != this && other.IsSpawned && other.NetworkObjectId < NetworkObjectId) return false;
            return true;
        }

        private void Update()
        {
            if (!IsSpawned || chipFx == null || spyware == null || spyware.tickInterval <= 0f) return;
            _scanTimer -= Time.deltaTime;
            if (_scanTimer > 0f) return;
            _scanTimer = 0.1f;
            if (!IsTickOwner()) { _nextChip.Clear(); return; }

            int hash = spyware.EffectHash;
            foreach (var st in FindObjectsByType<StatusEffectController>(FindObjectsSortMode.None))
            {
                if (st == null || st.GetComponent<BaseEnemy>() == null) continue;
                bool marked = false;
                foreach (var e in st.SyncedEffects) if (e.EffectHash == hash) { marked = true; break; }
                if (!marked) { _nextChip.Remove(st); continue; }
                if (!_nextChip.TryGetValue(st, out float next)) { _nextChip[st] = Time.time + spyware.tickInterval; continue; }
                if (Time.time < next) continue;
                _nextChip[st] = next + spyware.tickInterval;
                var body = st.GetComponentInChildren<SpriteRenderer>();
                Vector3 c = body != null ? body.transform.position : st.transform.position;
                var cam = Camera.main;
                if (cam != null) c += cam.transform.right * Random.Range(-0.12f, 0.12f) + cam.transform.up * Random.Range(-0.1f, 0.15f);
                PixelFxSprite.Spawn(chipFx, c, Vector3.zero);
            }
            _gone.Clear();
            foreach (var k in _nextChip.Keys) if (k == null) _gone.Add(k);
            foreach (var k in _gone) _nextChip.Remove(k);
        }
    }
}
