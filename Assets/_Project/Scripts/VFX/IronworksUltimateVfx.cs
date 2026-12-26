using System.Collections;
using System.Collections.Generic;
using CBuilding.Heroes.Ironworks;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Ironworks' Ultimate, Overdrive Overlord (art in Art/Sprites/VFX/Ironworks/Ultimate). On the hero
    /// prefab. Cosmetic: the server reports what IronworksKit did, every client draws it.
    ///   - activation burst (G1), then the body aura loop for as long as Overdrive lasts (G2)
    ///   - afterimages while he runs fast (G3)
    ///   - the Taunt pulse on the floor (G4) and a mark over each taunted enemy (G5)
    ///   - cheat death: the "Royal Reboot" (G7) with a short glitch flicker of his sprite
    ///   - power down when it ends (G8)
    /// The Taunt pulse art is 4 units wide; it is scaled to the real Taunt radius. The mini-barriers
    /// (G6) have their own component on the mini-barrier prefab (IronworksMiniBarrierVfx).
    /// </summary>
    [RequireComponent(typeof(IronworksKit))]
    public class IronworksUltimateVfx : NetworkBehaviour
    {
        [Header("Effects")]
        [SerializeField] private PixelFxSprite activationFx;
        [Tooltip("Looping. Keep Upright on, Max Tilt 0: it mirrors to the way he runs (the cape trails behind).")]
        [SerializeField] private PixelFxSprite auraFx;
        [Tooltip("Keep Upright on, Max Tilt 0: faces the way he runs.")]
        [SerializeField] private PixelFxSprite afterimageFx;
        [SerializeField] private PixelFxSprite tauntPulseFx;
        [Tooltip("Looping; follows each taunted enemy.")]
        [SerializeField] private PixelFxSprite tauntMarkFx;
        [SerializeField] private PixelFxSprite rebootFx;
        [SerializeField] private PixelFxSprite endFx;

        [Header("Timing / placement")]
        [Tooltip("Seconds of the activation animation before the aura takes over (frames / fps).")]
        [Min(0.05f)] [SerializeField] private float activationDuration = 1.1f;
        [Min(0.02f)] [SerializeField] private float afterimageGap = 0.09f;
        [Tooltip("Afterimages only spawn above this speed (units/s).")]
        [Min(0f)] [SerializeField] private float afterimageMinSpeed = 1.5f;
        [Tooltip("Taunt pulse art: half-width of its ring in world units at scale 1 (122 px / 64).")]
        [Min(0.1f)] [SerializeField] private float pulseArtRadius = 1.9f;
        [Min(0f)] [SerializeField] private float markHeight = 0.3f;
        [Min(0f)] [SerializeField] private float glitchTime = 0.3f;
        [Tooltip("Pulled this far towards the camera (invisible on screen: orthographic) so the floor doesn't cut the lower half of the art.")]
        [SerializeField] private float lift = 1f;
        [SerializeField] private int zoneOrder = 53;
        [SerializeField] private int overlayOrder = 106;

        private IronworksKit _kit;
        private readonly NetworkVariable<bool> _active = new(false);
        private PixelFxSprite _aura;
        private Coroutine _auraRoutine;
        private Vector3 _lastPos;
        private float _nextAfterimage;
        private readonly Dictionary<ulong, (PixelFxSprite fx, float until)> _marks = new();
        private readonly List<ulong> _stale = new();

        private void Awake() => _kit = GetComponent<IronworksKit>();

        public override void OnNetworkSpawn()
        {
            _lastPos = transform.position;
            _active.OnValueChanged += OnActiveChanged;
            if (_active.Value) _auraRoutine = StartCoroutine(AuraAfter(0f));
            if (!IsServer) return;
            IronworksKit.OnOverdriveBegan += HandleBegan;
            IronworksKit.OnOverdriveEnded += HandleEnded;
            IronworksKit.OnTaunt += HandleTaunt;
            IronworksKit.OnCheatDeath += HandleCheatDeath;
        }

        public override void OnNetworkDespawn()
        {
            _active.OnValueChanged -= OnActiveChanged;
            IronworksKit.OnOverdriveBegan -= HandleBegan;
            IronworksKit.OnOverdriveEnded -= HandleEnded;
            IronworksKit.OnTaunt -= HandleTaunt;
            IronworksKit.OnCheatDeath -= HandleCheatDeath;
            ClearAura();
            foreach (var kv in _marks) if (kv.Value.fx != null) Destroy(kv.Value.fx.gameObject);
            _marks.Clear();
        }

        private Vector3 Feet() => VfxBodies.Lift(VfxBodies.Feet(VfxBodies.BodyOf(gameObject), transform), lift);

        // ---------------- every frame ----------------

        private void Update()
        {
            if (IsServer && IsSpawned) _active.Value = _kit.InOverdrive;
            ExpireMarks();
        }

        private void LateUpdate()
        {
            Vector3 v = transform.position - _lastPos;
            v.y = 0f;
            float speed = Time.deltaTime > 0f ? v.magnitude / Time.deltaTime : 0f;
            _lastPos = transform.position;

            if (_aura != null)
            {
                _aura.transform.position = Feet();
                if (speed > 0.2f) _aura.SetDirection(v);
            }

            if (_active.Value && afterimageFx != null && speed >= afterimageMinSpeed && Time.time >= _nextAfterimage)
            {
                _nextAfterimage = Time.time + afterimageGap;
                PixelFxSprite ghost = PixelFxSprite.Spawn(afterimageFx, Feet(), v);
                var body = VfxBodies.BodyOf(gameObject);
                VfxBodies.SetOrder(ghost, (body != null ? body.sortingOrder : overlayOrder) - 1);
            }
        }

        // ---------------- aura ----------------

        private void OnActiveChanged(bool was, bool on)
        {
            if (on)
            {
                if (_auraRoutine != null) StopCoroutine(_auraRoutine);
                _auraRoutine = StartCoroutine(AuraAfter(activationDuration));
            }
            else ClearAura();
        }

        private IEnumerator AuraAfter(float delay)
        {
            if (delay > 0f) yield return new WaitForSeconds(delay);
            _auraRoutine = null;
            if (_aura != null || auraFx == null) yield break;
            _aura = Instantiate(auraFx, Feet(), Quaternion.identity);
            VfxBodies.SetOrder(_aura, overlayOrder);
        }

        private void ClearAura()
        {
            if (_auraRoutine != null) { StopCoroutine(_auraRoutine); _auraRoutine = null; }
            if (_aura != null) { Destroy(_aura.gameObject); _aura = null; }
        }

        // ---------------- server reports ----------------

        private void HandleBegan(GameObject caster) { if (caster == gameObject) ActivationRpc(); }

        private void HandleEnded(GameObject caster) { if (caster == gameObject) EndRpc(); }

        private void HandleCheatDeath(GameObject caster) { if (caster == gameObject) CheatDeathRpc(); }

        private void HandleTaunt(GameObject caster, IReadOnlyList<GameObject> enemies, float duration, float radius)
        {
            if (caster != gameObject) return;
            var ids = new List<ulong>();
            foreach (GameObject e in enemies)
            {
                var no = e != null ? e.GetComponentInParent<NetworkObject>() : null;
                if (no != null) ids.Add(no.NetworkObjectId);
            }
            TauntRpc(ids.ToArray(), duration, radius);
        }

        // ---------------- clients ----------------

        [Rpc(SendTo.Everyone)]
        private void ActivationRpc()
        {
            VfxBodies.SetOrder(PixelFxSprite.Spawn(activationFx, Feet(), Vector3.zero), overlayOrder + 1);
        }

        [Rpc(SendTo.Everyone)]
        private void EndRpc()
        {
            ClearAura();
            VfxBodies.SetOrder(PixelFxSprite.Spawn(endFx, Feet(), Vector3.zero), overlayOrder);
        }

        [Rpc(SendTo.Everyone)]
        private void CheatDeathRpc()
        {
            PixelFxSprite fx = PixelFxSprite.Spawn(rebootFx, Feet(), Vector3.zero);
            VfxBodies.SetOrder(fx, overlayOrder + 2);
            StartCoroutine(Glitch());
        }

        private IEnumerator Glitch()
        {
            var body = VfxBodies.BodyOf(gameObject);
            if (body == null) yield break;
            for (float t = 0f; t < glitchTime; t += Time.deltaTime)
            {
                body.enabled = Mathf.FloorToInt(t / 0.04f) % 3 != 0;
                yield return null;
            }
            body.enabled = true;
        }

        [Rpc(SendTo.Everyone, Delivery = RpcDelivery.Unreliable)]
        private void TauntRpc(ulong[] enemyIds, float duration, float radius)
        {
            PixelFxSprite pulse = PixelFxSprite.Spawn(tauntPulseFx, Feet(), Vector3.zero);
            if (pulse != null)
            {
                pulse.transform.localScale = Vector3.one * (radius / pulseArtRadius);
                VfxBodies.LiftClear(pulse);
                VfxBodies.SetOrder(pulse, zoneOrder);
            }

            var nm = NetworkManager.Singleton;
            if (nm == null || tauntMarkFx == null || enemyIds == null) return;
            var cam = Camera.main;
            foreach (ulong id in enemyIds)
            {
                if (!nm.SpawnManager.SpawnedObjects.TryGetValue(id, out NetworkObject enemy) || enemy == null) continue;
                float until = Time.time + duration + 0.2f;
                if (_marks.TryGetValue(id, out var m) && m.fx != null) { _marks[id] = (m.fx, until); continue; }

                Vector3 top = VfxBodies.Top(VfxBodies.BodyOf(enemy.gameObject), enemy.transform);
                Vector3 at = top + (cam != null ? cam.transform.up : Vector3.up) * markHeight;
                PixelFxSprite mark = Instantiate(tauntMarkFx, VfxBodies.Lift(at, lift), Quaternion.identity);
                VfxBodies.SetOrder(mark, overlayOrder);
                mark.transform.SetParent(enemy.transform, true);
                _marks[id] = (mark, until);
            }
        }

        private void ExpireMarks()
        {
            if (_marks.Count == 0) return;
            _stale.Clear();
            foreach (var kv in _marks)
                if (kv.Value.fx == null || Time.time >= kv.Value.until) _stale.Add(kv.Key);
            foreach (ulong id in _stale)
            {
                if (_marks[id].fx != null) Destroy(_marks[id].fx.gameObject);
                _marks.Remove(id);
            }
        }
    }
}
