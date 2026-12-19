using System.Collections.Generic;
using CBuilding.Heroes;
using CBuilding.Heroes.Bahadir;
using CBuilding.StatusEffects;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Bahadır's Passive (Network Sync) visuals that have gameplay to hang on today:
    ///   - N-01 the Speed Sync pulse at his feet each time the passive procs (server event → one RPC);
    ///   - N-02 speed streaks at the feet of every hero carrying the speed buff, tinted
    ///     <see cref="streakTint"/>. Read from the replicated status list, so no extra traffic.
    ///     Root Access's speed (Fx_SpeedBuff_RootAccess) draws the same streaks in amber.
    /// Packet Stacks, Ping and Packet Drop (N-03..N-11) are on <see cref="BahadirPingVfx"/>.
    ///
    /// Ground effects sit just behind the hero sprites (sortingOrder -1) and are pulled towards the
    /// camera so the floor doesn't clip them: for an orthographic camera that doesn't move them on screen.
    /// </summary>
    public class BahadirNetworkSyncVfx : NetworkBehaviour
    {
        [Tooltip("N-01 — VFX_Bahadir_SpeedSyncPulse.")]
        [SerializeField] private PixelFxSprite pulseFx;
        [Tooltip("N-02 — VFX_Bahadir_SpeedStreaks (looping, white: tinted here).")]
        [SerializeField] private PixelFxSprite streakFx;
        [Tooltip("The status that shows the streaks (Fx_SpeedBuff).")]
        [SerializeField] private EffectDataSO speedBuff;
        [SerializeField] private Color streakTint = new(0.36f, 0.94f, 1f, 0.9f);
        [Tooltip("Root Access's speed buff (Fx_SpeedBuff_RootAccess): the same streaks, amber.")]
        [SerializeField] private EffectDataSO rootAccessSpeedBuff;
        [SerializeField] private Color rootAccessTint = new(1f, 0.76f, 0.24f, 0.95f);

        [Tooltip("Hero sprites are 64 px with a centre pivot; the feet are this far below the centre.")]
        [SerializeField] private float feetBelowCentre = 0.44f;
        [Tooltip("How far ground effects are pulled towards the camera so the floor never clips them.")]
        [SerializeField] private float liftTowardsCamera = 1f;

        private readonly Dictionary<BaseHero, Streak> _streaks = new();
        private readonly List<BaseHero> _gone = new();

        private class Streak
        {
            public PixelFxSprite Fx;
            public SpriteRenderer Renderer;
            public SpriteRenderer Body;
            public Vector3 LastPos;
        }

        public override void OnNetworkSpawn()
        {
            if (IsServer) BahadirPassiveRuntime.OnSpeedSyncProc += HandleSpeedSyncProc;
        }

        public override void OnNetworkDespawn()
        {
            BahadirPassiveRuntime.OnSpeedSyncProc -= HandleSpeedSyncProc;
            foreach (var s in _streaks.Values) if (s.Fx != null) Destroy(s.Fx.gameObject);
            _streaks.Clear();
        }

        private void HandleSpeedSyncProc(GameObject caster)
        {
            if (caster != gameObject) return;
            PlayPulseRpc();
        }

        [Rpc(SendTo.Everyone)]
        private void PlayPulseRpc()
        {
            if (pulseFx == null) return;
            var fx = PixelFxSprite.Spawn(pulseFx, Ground(Feet(BodyOf(gameObject), transform)), Vector3.zero);
            if (fx != null && fx.TryGetComponent(out SpriteRenderer r)) r.sortingOrder = -1;
        }

        // Only one Bahadır needs to draw everyone's streaks: the lowest-id one on this peer.
        private bool IsStreakOwner()
        {
            foreach (var other in FindObjectsByType<BahadirNetworkSyncVfx>(FindObjectsSortMode.None))
                if (other != this && other.IsSpawned && other.NetworkObjectId < NetworkObjectId) return false;
            return true;
        }

        private void LateUpdate()
        {
            if (!IsSpawned || streakFx == null || (speedBuff == null && rootAccessSpeedBuff == null)) return;
            if (!IsStreakOwner()) return;

            int hash = speedBuff != null ? speedBuff.EffectHash : 0;
            int amberHash = rootAccessSpeedBuff != null ? rootAccessSpeedBuff.EffectHash : 0;
            foreach (var hero in BaseHero.ActiveHeroes)
            {
                if (hero == null) continue;
                bool has = hero.TryGetComponent(out StatusEffectController st);
                bool amber = has && amberHash != 0 && HasEffect(st, amberHash);
                bool fast = amber || (has && hash != 0 && HasEffect(st, hash));
                _streaks.TryGetValue(hero, out var s);
                if (fast && s == null) _streaks[hero] = s = CreateStreak(hero);
                else if (!fast && s != null) { Destroy(s.Fx.gameObject); _streaks.Remove(hero); continue; }
                if (s != null) { s.Renderer.color = amber ? rootAccessTint : streakTint; UpdateStreak(hero, s); }
            }

            _gone.Clear();
            foreach (var kv in _streaks) if (kv.Key == null || !BaseHero.ActiveHeroes.Contains(kv.Key)) _gone.Add(kv.Key);
            foreach (var h in _gone) { if (_streaks[h].Fx != null) Destroy(_streaks[h].Fx.gameObject); _streaks.Remove(h); }
        }

        private static bool HasEffect(StatusEffectController st, int hash)
        {
            foreach (var e in st.SyncedEffects) if (e.EffectHash == hash) return true;
            return false;
        }

        private Streak CreateStreak(BaseHero hero)
        {
            var s = new Streak { Body = BodyOf(hero.gameObject), LastPos = hero.transform.position };
            s.Fx = Instantiate(streakFx);
            s.Renderer = s.Fx.GetComponent<SpriteRenderer>();
            s.Renderer.color = streakTint;
            s.Renderer.sortingOrder = -1;
            return s;
        }

        private void UpdateStreak(BaseHero hero, Streak s)
        {
            Vector3 pos = hero.transform.position;
            s.Fx.transform.position = Ground(Feet(s.Body, hero.transform));
            // The streaks are drawn running right; flip them when the hero heads left on screen.
            Vector3 delta = pos - s.LastPos;
            s.LastPos = pos;
            var cam = Camera.main;
            if (cam != null && delta.sqrMagnitude > 1e-6f)
            {
                float x = Vector3.Dot(delta, cam.transform.right);
                if (Mathf.Abs(x) > 1e-4f) s.Renderer.flipX = x < 0f;
            }
        }

        private static SpriteRenderer BodyOf(GameObject hero)
        {
            var t = hero.transform.Find("Sprite");
            return t != null ? t.GetComponent<SpriteRenderer>() : hero.GetComponentInChildren<SpriteRenderer>();
        }

        private Vector3 Feet(SpriteRenderer body, Transform fallback)
        {
            if (body == null) return fallback.position;
            return body.transform.position - body.transform.up * feetBelowCentre;
        }

        private Vector3 Ground(Vector3 p)
        {
            var cam = Camera.main;
            return cam != null ? p - cam.transform.forward * liftTowardsCamera : p;
        }
    }
}
