using System.Collections.Generic;
using CBuilding.Data;
using CBuilding.Enemies;
using CBuilding.Heroes;
using CBuilding.StatusEffects;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// K05: the 4-part seal on the floor under enemies Kerem has marked. One segment lights up per mark; with the
    /// fourth the pieces snap together and a triangle starts turning inside: that enemy can be seized. Reads the replicated
    /// stacks (StatusEffectController.SyncedEffects), so it works on every client and never touches gameplay.
    /// </summary>
    [DefaultExecutionOrder(10)] // after KeremSeizeVfx, so a seal is gone in the frame its enemy is seized
    [RequireComponent(typeof(KeremBasicAttackController))]
    public class KeremSigilVfx : MonoBehaviour
    {
        [Tooltip("1, 2, 3 and 4 segments lit.")]
        [SerializeField] private PixelFxSprite[] loops = new PixelFxSprite[4];
        [Tooltip("Segment 1, 2, 3 and 4 filling up.")]
        [SerializeField] private PixelFxSprite[] ticks = new PixelFxSprite[4];
        [SerializeField] private PixelFxSprite completeFx;
        [SerializeField] private int sortingOrder = -1;
        [Tooltip("How often enemies are checked for new marks.")]
        [SerializeField] private float scanInterval = 0.07f;

        private const float MaxScale = 1.7f;

        // The mark doesn't say which Kerem made it: with two of them in a game, one draws for both.
        private static readonly List<KeremSigilVfx> Active = new();

        private class Seal
        {
            public BaseEnemy Enemy;
            public Transform Body;
            public float Feet, Scale;
            public int Stacks;
            public PixelFxSprite Fx;
            public readonly Queue<PixelFxSprite> Next = new();
        }

        private readonly Dictionary<StatusEffectController, Seal> _seals = new();
        private readonly List<StatusEffectController> _gone = new();
        private KeremBasicAttackController _attack;
        private float _scanTimer;

        /// <summary>Any client: is there an enemy with a complete seal that Seize could grab around this point?</summary>
        public static bool CanSeizeAt(Vector3 point, float radius)
        {
            if (Active.Count == 0) return false;
            foreach (Seal s in Active[0]._seals.Values)
            {
                if (s.Stacks < 4 || s.Enemy == null || !s.Enemy.IsAlive || s.Enemy.Tier == EnemyTier.Boss) continue;
                if ((s.Enemy.transform.position - point).sqrMagnitude <= radius * radius) return true;
            }
            return false;
        }

        private void Awake() => _attack = GetComponent<KeremBasicAttackController>();
        private void OnEnable() => Active.Add(this);

        private void OnDisable()
        {
            Active.Remove(this);
            foreach (Seal s in _seals.Values) if (s.Fx != null) Destroy(s.Fx.gameObject);
            _seals.Clear();
        }

        private void LateUpdate()
        {
            if (!_attack.IsSpawned || Active[0] != this) return;

            _scanTimer -= Time.deltaTime;
            if (_scanTimer <= 0f)
            {
                _scanTimer = scanInterval;
                Scan();
            }

            foreach (var pair in _seals)
            {
                Seal s = pair.Value;
                if (s.Enemy == null || !s.Enemy.IsAlive || s.Body == null) { _gone.Add(pair.Key); continue; }
                if (KeremSeizeVfx.IsHeld(s.Enemy)) { _gone.Add(pair.Key); continue; }
                // A one-shot destroys itself when it is over: on to the next in line, the last of which loops.
                if (s.Fx == null && s.Next.Count > 0) Play(s, s.Next.Dequeue());
                Place(s);
            }
            foreach (var key in _gone) Remove(key);
            _gone.Clear();
        }

        private void Scan()
        {
            EffectDataSO mark = _attack.MarkEffect;
            if (mark == null) return;
            int hash = mark.EffectHash;

            foreach (BaseEnemy enemy in FindObjectsByType<BaseEnemy>())
            {
                if (!enemy.IsSpawned || !enemy.IsAlive || !enemy.TryGetComponent(out StatusEffectController status)) continue;
                int stacks = 0;
                foreach (var e in status.SyncedEffects) if (e.EffectHash == hash) stacks = Mathf.Clamp(e.Stacks, 0, 4);
                if (KeremSeizeVfx.IsHeld(enemy)) stacks = 0; // in the air: the cage and its shadow take over

                _seals.TryGetValue(status, out Seal s);
                if (stacks == (s?.Stacks ?? 0)) continue;
                if (stacks == 0) { Remove(status); continue; }

                if (s == null)
                {
                    SpriteRenderer body = VfxBodies.BodyOf(enemy.gameObject);
                    if (body == null) continue;
                    VfxBodies.DrawnExtent(body, out float bottom, out float top);
                    s = new Seal { Enemy = enemy, Body = body.transform, Feet = bottom, Scale = Mathf.Clamp(top - bottom, 1f, MaxScale) };
                    _seals.Add(status, s);
                }

                bool more = stacks > s.Stacks;
                s.Stacks = stacks;
                s.Next.Clear();
                if (more)
                {
                    s.Next.Enqueue(ticks[stacks - 1]);
                    if (stacks == 4) s.Next.Enqueue(completeFx);
                }
                s.Next.Enqueue(loops[stacks - 1]);
                Play(s, s.Next.Dequeue());
            }
        }

        private void Play(Seal s, PixelFxSprite prefab)
        {
            if (s.Fx != null) Destroy(s.Fx.gameObject);
            s.Fx = PixelFxSprite.Spawn(prefab, s.Body.position, Vector3.zero);
            if (s.Fx == null) return;
            s.Fx.transform.localScale = Vector3.one * s.Scale;
            VfxBodies.SetOrder(s.Fx, sortingOrder);
            Place(s);
        }

        private static void Place(Seal s)
        {
            if (s.Fx == null) return;
            s.Fx.transform.position = s.Body.position + s.Body.up * s.Feet;
            VfxBodies.LiftClear(s.Fx);
        }

        private void Remove(StatusEffectController key)
        {
            if (_seals.TryGetValue(key, out Seal s) && s.Fx != null) Destroy(s.Fx.gameObject);
            _seals.Remove(key);
        }
    }
}
