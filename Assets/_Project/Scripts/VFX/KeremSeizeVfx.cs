using System.Collections.Generic;
using CBuilding.Core;
using CBuilding.Enemies;
using CBuilding.Heroes;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

namespace CBuilding.VFX
{
    /// <summary>
    /// Kerem's Seize on every client: the cage round each held enemy and its shadow on the floor (K09), the tether from his
    /// hand (K08), rings left behind while dragging, the slam (K10) and an elite breaking free (K11). Follows the
    /// replicated KeremBasicAttackController.GrabbedIds; never touches gameplay.
    /// </summary>
    [RequireComponent(typeof(KeremBasicAttackController), typeof(KeremVfx))]
    public class KeremSeizeVfx : MonoBehaviour
    {
        [Header("While held")]
        [SerializeField] private PixelFxSprite gripBackFx;
        [SerializeField] private PixelFxSprite gripFrontFx;
        [SerializeField] private PixelFxSprite gripShadowFx;
        [Tooltip("Tiled segment (full rect), the enemy's end on the right.")]
        [SerializeField] private PixelFxSprite tetherFx;
        [SerializeField] private PixelFxSprite dragFx;
        [Tooltip("A ring is left behind every time the enemy has moved this far.")]
        [SerializeField] private float dragSpacing = 0.8f;

        [Header("Let go")]
        [SerializeField] private PixelFxSprite slamGroundFx;
        [SerializeField] private PixelFxSprite slamFrontFx;
        [SerializeField] private PixelFxSprite breakFx;
        [Tooltip("Screen shake for the player who slams (0.5 light, 2 heavy). 0 = none.")]
        [SerializeField] private float slamShake = 0.6f;

        // The cage is drawn for a body this tall (world units); it grows with bigger ones.
        private const float CageBody = 0.8f, MaxScale = 2.2f;
        private const float CageEdge = 0.42f; // the tether stops here, short of the enemy's middle

        private class Held
        {
            public BaseEnemy Enemy;
            public Transform Body;
            public float Centre, Feet, Scale; // from the body's origin, along the screen's up
            public PixelFxSprite Back, Front, Shadow, Tether;
            public Vector3 LastRing;
        }

        private static readonly HashSet<BaseEnemy> AllHeld = new();

        /// <summary>Is any Kerem holding this enemy in the air right now (as this client knows it)?</summary>
        public static bool IsHeld(BaseEnemy enemy) => AllHeld.Contains(enemy);

        private readonly Dictionary<ulong, Held> _held = new();
        private readonly List<ulong> _gone = new();
        private KeremBasicAttackController _attack;
        private KeremVfx _kerem;
        private float _lastShake;

        private void Awake()
        {
            _attack = GetComponent<KeremBasicAttackController>();
            _kerem = GetComponent<KeremVfx>();
        }

        private void OnEnable() => _attack.OnSeizeEnded += HandleEnded;

        private void OnDisable()
        {
            _attack.OnSeizeEnded -= HandleEnded;
            _gone.AddRange(_held.Keys);
            foreach (ulong id in _gone) Remove(id);
            _gone.Clear();
        }

        private void LateUpdate()
        {
            if (!_attack.IsSpawned) return;

            foreach (ulong id in _attack.GrabbedIds)
                if (!_held.ContainsKey(id)) TryAdd(id);

            foreach (var pair in _held)
            {
                Held h = pair.Value;
                if (h.Enemy == null || !h.Enemy.IsAlive || h.Body == null || !_attack.GrabbedIds.Contains(pair.Key)) _gone.Add(pair.Key);
                else Follow(h);
            }
            foreach (ulong id in _gone) Remove(id);
            _gone.Clear();
        }

        private void TryAdd(ulong id)
        {
            Held h = Measure(id);
            if (h == null || !h.Enemy.IsAlive) return;
            h.Back = Make(gripBackFx, h, -1);
            h.Front = Make(gripFrontFx, h, 101);
            h.Shadow = Make(gripShadowFx, h, -1);
            h.Tether = Make(tetherFx, h, 100);
            if (h.Tether != null) h.Tether.transform.localScale = Vector3.one;
            h.LastRing = CentreOf(h);
            _held.Add(id, h);
            AllHeld.Add(h.Enemy);
            Follow(h);
        }

        private Held Measure(ulong id)
        {
            if (_attack.NetworkManager == null || !_attack.NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(id, out NetworkObject no)) return null;
            SpriteRenderer body = VfxBodies.BodyOf(no.gameObject);
            if (body == null || !no.TryGetComponent(out BaseEnemy enemy)) return null;
            VfxBodies.DrawnExtent(body, out float bottom, out float top);
            return new Held
            {
                Enemy = enemy, Body = body.transform, Feet = bottom, Centre = (bottom + top) / 2f,
                Scale = Mathf.Clamp((top - bottom) / CageBody, 1f, MaxScale),
            };
        }

        private static PixelFxSprite Make(PixelFxSprite prefab, Held h, int order)
        {
            PixelFxSprite fx = PixelFxSprite.Spawn(prefab, h.Body.position, Vector3.zero);
            if (fx == null) return null;
            fx.transform.localScale = Vector3.one * h.Scale;
            VfxBodies.SetOrder(fx, order);
            return fx;
        }

        private static Vector3 CentreOf(Held h) => h.Body.position + h.Body.up * h.Centre;

        /// <summary>Where its feet are drawn when it stands on the floor under (x, z). The floor is y = 0, as in the attack itself.</summary>
        private static Vector3 FloorUnder(Held h, Vector3 at)
        {
            at.y = h.Enemy.TryGetComponent(out NavMeshAgent agent) ? agent.baseOffset : 0f;
            return at + h.Body.up * h.Feet;
        }

        private void Follow(Held h)
        {
            Vector3 centre = CentreOf(h);
            if (h.Back != null) { h.Back.transform.position = centre; VfxBodies.LiftClear(h.Back); }
            if (h.Front != null) { h.Front.transform.position = centre; VfxBodies.LiftClear(h.Front); }
            if (h.Shadow != null) { h.Shadow.transform.position = FloorUnder(h, h.Enemy.transform.position); VfxBodies.LiftClear(h.Shadow); }

            if (h.Tether != null)
            {
                Vector3 hand = _kerem.HandPoint(), d = centre - hand;
                float length = VfxBodies.ScreenLength(d), keep = Mathf.Max(0f, 1f - CageEdge * h.Scale / Mathf.Max(0.01f, length));
                var cam = Camera.main;
                float down = cam != null ? Mathf.Max(0f, -Vector3.Dot(d, cam.transform.up)) : 0f;
                h.Tether.transform.position = VfxBodies.Lift(hand, down + 0.6f); // clear of the floor along its whole length
                VfxBodies.StretchTiled(h.Tether, d * keep);
                VfxBodies.SetOrder(h.Tether, _kerem.HandIsBehind ? -1 : 100);
                h.Tether.gameObject.SetActive(keep > 0.05f);
            }

            if (VfxBodies.ScreenLength(centre - h.LastRing) >= dragSpacing * h.Scale)
            {
                PixelFxSprite ring = Make(dragFx, h, -1);
                if (ring != null)
                {
                    ring.transform.position = h.LastRing;
                    VfxBodies.LiftClear(ring);
                }
                h.LastRing = centre;
            }
        }

        private void HandleEnded(ulong id, Vector3 heldAt, bool brokeFree)
        {
            if (!_held.TryGetValue(id, out Held h) || h.Body == null) h = Measure(id);
            Remove(id);
            if (h == null || h.Body == null) return;

            if (brokeFree)
            {
                PixelFxSprite burst = Make(breakFx, h, 102);
                if (burst == null) return;
                burst.transform.position = heldAt + h.Body.up * h.Centre;
                VfxBodies.LiftClear(burst);
                return;
            }

            Vector3 floor = FloorUnder(h, heldAt);
            foreach (PixelFxSprite prefab in new[] { slamGroundFx, slamFrontFx })
            {
                PixelFxSprite fx = Make(prefab, h, prefab == slamGroundFx ? -1 : 102);
                if (fx == null) continue;
                fx.transform.localScale = Vector3.one * Mathf.Min(h.Scale, 1.5f);
                fx.transform.position = floor;
                VfxBodies.LiftClear(fx);
            }
            if (slamShake > 0f && _attack.IsOwner && Time.time - _lastShake > 0.1f && GameFeelManager.Instance != null)
            {
                _lastShake = Time.time; // one shake for the whole group
                GameFeelManager.Instance.RequestScreenShake(slamShake);
            }
        }

        private void Remove(ulong id)
        {
            if (!_held.TryGetValue(id, out Held h)) return;
            _held.Remove(id);
            AllHeld.Remove(h.Enemy);
            foreach (PixelFxSprite fx in new[] { h.Back, h.Front, h.Shadow, h.Tether })
                if (fx != null) Destroy(fx.gameObject);
        }
    }
}
