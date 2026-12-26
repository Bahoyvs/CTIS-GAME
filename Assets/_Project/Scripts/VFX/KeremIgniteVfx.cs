using System.Collections.Generic;
using CBuilding.Enemies;
using CBuilding.Heroes;
using CBuilding.StatusEffects;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// K35: small cold flames on every enemy that Kerem's ultimate has set on fire. Reads the replicated status
    /// (StatusEffectController.SyncedEffects), so it works on every client and never touches gameplay.
    /// </summary>
    [RequireComponent(typeof(KeremUltimateController))]
    public class KeremIgniteVfx : MonoBehaviour
    {
        [SerializeField] private EffectDataSO burnEffect;
        [SerializeField] private PixelFxSprite igniteFx;
        [SerializeField] private int sortingOrder = 101;
        [SerializeField] private float scanInterval = 0.1f;

        private const float DrawnFor = 56f / 64f; // ignite.js is drawn for a body this tall

        // The status doesn't say which Kerem lit it: with two of them in a game, one draws for both.
        private static readonly List<KeremIgniteVfx> Active = new();

        private class Fire { public BaseEnemy Enemy; public SpriteRenderer Body; public PixelFxSprite Fx; public float Feet; public bool Seen; }

        private readonly Dictionary<StatusEffectController, Fire> _fires = new();
        private readonly List<StatusEffectController> _gone = new();
        private float _timer;

        private void OnEnable() => Active.Add(this);

        private void OnDisable()
        {
            Active.Remove(this);
            foreach (Fire f in _fires.Values) if (f.Fx != null) Destroy(f.Fx.gameObject);
            _fires.Clear();
        }

        private void LateUpdate()
        {
            if (Active[0] != this || burnEffect == null) return;
            _timer -= Time.deltaTime;
            if (_timer <= 0f) { _timer = scanInterval; Scan(); }

            foreach (var pair in _fires)
            {
                Fire f = pair.Value;
                if (f.Enemy == null || !f.Enemy.IsAlive || f.Body == null || f.Fx == null) _gone.Add(pair.Key);
                else Place(f);
            }
            Clear();
        }

        private void Scan()
        {
            int hash = burnEffect.EffectHash;
            foreach (Fire f in _fires.Values) f.Seen = false;
            foreach (BaseEnemy enemy in FindObjectsByType<BaseEnemy>())
            {
                if (!enemy.IsSpawned || !enemy.IsAlive || !enemy.TryGetComponent(out StatusEffectController status)) continue;
                bool burning = false;
                foreach (var e in status.SyncedEffects) burning |= e.EffectHash == hash;
                if (!burning) continue;
                if (_fires.TryGetValue(status, out Fire f)) { f.Seen = true; continue; }
                SpriteRenderer body = VfxBodies.BodyOf(enemy.gameObject);
                if (body == null) continue;
                VfxBodies.DrawnExtent(body, out float bottom, out float top);
                f = new Fire { Enemy = enemy, Body = body, Feet = bottom, Seen = true, Fx = PixelFxSprite.Spawn(igniteFx, body.transform.position, Vector3.zero) };
                if (f.Fx == null) continue;
                f.Fx.transform.localScale = Vector3.one * Mathf.Clamp((top - bottom) / DrawnFor, 0.8f, 1.8f);
                f.Fx.Skip(enemy.NetworkObjectId % 9 / 15f);
                VfxBodies.SetOrder(f.Fx, sortingOrder);
                Place(f);
                _fires.Add(status, f);
            }
            foreach (var pair in _fires) if (!pair.Value.Seen) _gone.Add(pair.Key);
            Clear();
        }

        private static void Place(Fire f)
        {
            f.Fx.transform.position = f.Body.transform.position + f.Body.transform.up * f.Feet;
            VfxBodies.LiftClear(f.Fx);
        }

        private void Clear()
        {
            foreach (StatusEffectController key in _gone)
                if (_fires.TryGetValue(key, out Fire f)) { if (f.Fx != null) Destroy(f.Fx.gameObject); _fires.Remove(key); }
            _gone.Clear();
        }
    }
}
