using System.Collections;
using System.Collections.Generic;
using CBuilding.Abilities;
using CBuilding.Data;
using CBuilding.Enemies;
using CBuilding.Heroes;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Kerem's Skill 2, Convergence, on every client (art in Art/Sprites/VFX/Kerem/Converge and <see cref="KeremGroundFx"/>).
    /// The skill moves enemies on the server only, so the server sends one message when it starts and each client plays
    /// the whole sequence from it with the skill's own timings: space folds and drags them in (K27), the thread snaps
    /// through them (K28), it goes off and throws them forward (K29), and each one lands or hits a wall (K30).
    /// For the player himself it also draws the lane guide (K26). Cosmetic only.
    /// </summary>
    [RequireComponent(typeof(HeroController), typeof(AbilityController))]
    public class KeremConvergeVfx : NetworkBehaviour
    {
        /// <summary>Where one enemy ends up. WallNormal is zero when it lands on open floor.</summary>
        public struct Landing : INetworkSerializable
        {
            public ulong EnemyId;
            public Vector3 Position, WallNormal;

            public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
            {
                serializer.SerializeValue(ref EnemyId);
                serializer.SerializeValue(ref Position);
                serializer.SerializeValue(ref WallNormal);
            }
        }

        private class Dragged
        {
            public Landing Land;
            public BaseEnemy Enemy;
            public Vector3 ToFeet;
            public SpriteRenderer Body;
            public PixelFxSprite Streak;
            public float SeenAt;
        }

        [SerializeField] private KeremGroundFx previewFx;
        [SerializeField] private KeremGroundFx pullFx;
        [Tooltip("The arcs on the floor round him that show what he sweeps together.")]
        [SerializeField] private KeremGroundFx sweepFx;
        [SerializeField] private KeremGroundFx lineFx;
        [SerializeField] private KeremGroundFx pushFx;
        [SerializeField] private PixelFxSprite streakFx;
        [SerializeField] private PixelFxSprite landFx;
        [SerializeField] private PixelFxSprite wallFx;

        [Header("Timing")]
        [Tooltip("The thread snaps tight this long before the push, while the last enemies slide into place.")]
        [SerializeField] private float lineLead = 0.1f;
        [SerializeField] private float lineSeconds = 0.14f;

        private const float PullShut = 7.5f / 11f; // the pull is closed this far into its drawing
        private const float WaveReach = 0.75f;     // the wave dies out as the front ones land
        private const float WallGap = 0.5f;        // the skill stops an enemy this far from the wall

        private static readonly Collider[] Buffer = new Collider[32];
        private readonly List<Dragged> _dragged = new();
        private HeroController _hero;
        private Vector3 _toFeet; // his position is in the middle of his body; the floor art lies at his feet
        private bool _measured;
        private AbilityController _abilities;
        private KeremGroundFx _preview;
        private int _charges = int.MaxValue; // the owner only hears about changes: full until told otherwise
        private float _quietUntil, _nextLook;
        private bool _enemyInRange;

        private KeremSkill2DataSO Data => _abilities.GetAssignedData(AbilitySlot.Skill2) as KeremSkill2DataSO;

        private void Awake()
        {
            _hero = GetComponent<HeroController>();
            _abilities = GetComponent<AbilityController>();
        }

        private void OnEnable() => _abilities.OnChargesUpdated += HandleCharges;

        private void OnDisable()
        {
            _abilities.OnChargesUpdated -= HandleCharges;
            if (_preview != null) Destroy(_preview.gameObject);
            foreach (Dragged d in _dragged) if (d.Streak != null) Destroy(d.Streak.gameObject);
            _dragged.Clear();
        }

        private void HandleCharges(AbilitySlot slot, int charges)
        {
            if (slot == AbilitySlot.Skill2) _charges = charges;
        }

        // ---- the guide ----

        private void LateUpdate()
        {
            foreach (Dragged d in _dragged) Follow(d);
            if (!IsSpawned || !IsOwner) return;

            KeremSkill2DataSO data = Data;
            bool show = data != null && _hero.IsAlive && _charges > 0 && Time.time >= _quietUntil && EnemyInRange(data);
            if (show && _preview == null && previewFx != null) _preview = Instantiate(previewFx);
            if (_preview == null) return;
            Vector3 dir = _hero.AimPoint - transform.position;
            dir.y = 0f;
            if (data == null || dir.sqrMagnitude < 0.01f) { _preview.Show(false, default, default, 0f, 0f); return; }
            dir.Normalize();
            _preview.Show(show, Middle(data, transform.position, dir), dir, data.lineLength, Wall(data, transform.position, dir));
        }

        /// <summary>The guide only shows when casting would grab somebody.</summary>
        private bool EnemyInRange(KeremSkill2DataSO data)
        {
            if (Time.time < _nextLook) return _enemyInRange;
            _nextLook = Time.time + 0.1f;
            _enemyInRange = false;
            int n = Physics.OverlapSphereNonAlloc(transform.position, data.pullRadius, Buffer, data.enemyLayers, QueryTriggerInteraction.Collide);
            for (int i = 0; i < n && !_enemyInRange; i++)
            {
                var enemy = Buffer[i].GetComponentInParent<BaseEnemy>();
                _enemyInRange = enemy != null && enemy.IsAlive && enemy.Tier != EnemyTier.Boss;
            }
            return _enemyInRange;
        }

        /// <summary>The middle of the line, on the floor.</summary>
        private Vector3 Middle(KeremSkill2DataSO data, Vector3 origin, Vector3 dir)
        {
            if (!_measured)
            {
                _toFeet = VfxBodies.ToDrawnFeet(VfxBodies.BodyOf(gameObject), transform); // once: it differs a little per frame
                _measured = _toFeet != Vector3.zero;
            }
            return origin + _toFeet + dir * (data.lineStart + data.lineLength * 0.5f);
        }

        /// <summary>From the middle of the line to the first wall in front of Kerem, so nothing is drawn through it.</summary>
        private static float Wall(KeremSkill2DataSO data, Vector3 origin, Vector3 dir)
            => Physics.Raycast(origin + Vector3.up * 0.5f, dir, out RaycastHit hit, data.lineStart + data.lineLength + data.pushDistance + 1f, data.wallLayers, QueryTriggerInteraction.Ignore)
                ? hit.distance - data.lineStart - data.lineLength * 0.5f
                : float.PositiveInfinity;

        // ---- the cast ----

        /// <summary>Server: the skill was cast. landings: one per grabbed enemy, in line order; empty when it grabbed nobody.</summary>
        public void ServerPlay(Vector3 origin, Vector3 dir, Landing[] landings) => PlayRpc(origin, dir, landings);

        [Rpc(SendTo.Everyone)]
        private void PlayRpc(Vector3 origin, Vector3 dir, Landing[] landings)
        {
            if (Data != null && isActiveAndEnabled) StartCoroutine(Sequence(Data, origin, dir, landings));
        }

        private IEnumerator Sequence(KeremSkill2DataSO data, Vector3 origin, Vector3 dir, Landing[] landings)
        {
            float start = Time.time, pull = data.pullDuration, push = data.pushDuration;
            float wall = Wall(data, origin, dir);
            Vector3 middle = Middle(data, origin, dir);
            _quietUntil = start + pull + push;

            KeremGroundFx.PlayRound(sweepFx, origin + _toFeet, data.pullRadius, dir);
            KeremGroundFx.Play(pullFx, middle, dir, data.lineLength, wall, pull / PullShut);
            int n = landings.Length;
            float spacing = n > 1 ? Mathf.Min(data.maxSpacing, data.lineLength / (n - 1)) : 0f;
            var mine = new List<Dragged>(n);
            for (int i = 0; i < n; i++)
            {
                if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(landings[i].EnemyId, out NetworkObject body) || !body.TryGetComponent(out BaseEnemy enemy)) continue;
                var d = new Dragged { Land = landings[i], Enemy = enemy, Body = VfxBodies.BodyOf(enemy.gameObject), SeenAt = Time.time };
                d.ToFeet = VfxBodies.ToDrawnFeet(d.Body, enemy.transform);
                Vector3 to = origin + dir * (data.lineStart + i * spacing) - enemy.transform.position;
                to.y = 0f;
                if (to.magnitude > 0.4f) StartStreak(d, to);
                mine.Add(d);
                _dragged.Add(d);
            }

            yield return Until(start + pull - lineLead);
            KeremGroundFx.Play(lineFx, middle, dir, data.lineLength, wall, lineSeconds);
            if (TryGetComponent(out KeremVfx kerem) && kerem.InUltimateMode) // K39: the thread burns the floor under it
            {
                Vector3 half = dir * (data.lineLength * 0.5f);
                Vector3? last = middle - half;
                kerem.Stamps.Along(KeremStamps.Kind.Medium, ref last, middle + dir * Mathf.Min(data.lineLength * 0.5f, wall));
            }
            if (n == 0) yield break;

            yield return Until(start + pull);
            KeremGroundFx.Play(pushFx, middle, dir, data.lineLength, wall, 0f, data.pushDistance * WaveReach);
            foreach (Dragged d in mine)
            {
                if (d.Streak != null) d.Streak.SetDirection(dir);
                else if (d.Enemy != null && d.Enemy.IsAlive) StartStreak(d, dir);
            }

            yield return Until(start + pull + push);
            int wallHits = 0;
            foreach (Dragged d in mine)
            {
                if (d.Streak != null) Destroy(d.Streak.gameObject);
                _dragged.Remove(d);
                if (Time.time - d.SeenAt > 0.12f) continue; // killed on the way: nobody lands. Killed by the wall itself still shows it
                if (d.Land.WallNormal == Vector3.zero) LandOnFloor(d, dir);
                else HitWall(d, dir, wallHits++);
            }
        }

        private static IEnumerator Until(float time)
        {
            while (Time.time < time) yield return null;
        }

        private void StartStreak(Dragged d, Vector3 dir)
        {
            d.Streak = PixelFxSprite.Spawn(streakFx, d.Enemy.transform.position, dir);
            if (d.Streak == null) return;
            VfxBodies.SetOrder(d.Streak, (d.Body != null ? d.Body.sortingOrder : 0) - 1); // behind them, so they stay readable
            d.Streak.Skip(d.Land.EnemyId % 6 / 30f);
            Follow(d);
        }

        private static void Follow(Dragged d)
        {
            if (d.Enemy == null || !d.Enemy.IsAlive)
            {
                if (d.Streak != null) Destroy(d.Streak.gameObject);
                return;
            }
            d.SeenAt = Time.time;
            if (d.Streak != null) d.Streak.transform.position = VfxBodies.Lift(VfxBodies.Centre(d.Body, d.Enemy.transform), 0.3f);
        }

        private void LandOnFloor(Dragged d, Vector3 dir)
        {
            PixelFxSprite land = PixelFxSprite.Spawn(landFx, d.Land.Position + d.ToFeet, Vector3.zero);
            if (land == null) return;
            VfxBodies.LiftClear(land);
            Mirror(land, Camera.main != null && Vector3.Dot(dir, Camera.main.transform.right) < 0f);
        }

        /// <summary>They all come down the same line, so the bursts are spread along the wall, one after another; after three it is covered.</summary>
        private void HitWall(Dragged d, Vector3 dir, int index)
        {
            Camera cam = Camera.main;
            if (cam == null || index > 2) return;
            // Drawn for a wall that runs down to the right on screen.
            Vector3 along = Vector3.Cross(Vector3.up, d.Land.WallNormal);
            if (Vector3.Dot(along, cam.transform.right) < 0f) along = -along;
            Vector3 at = d.Land.Position + dir * WallGap + Vector3.up * 0.25f;
            if (index > 0) at += along * (index == 1 ? 0.75f : -0.7f) + Vector3.up * (index == 1 ? 0.35f : -0.1f);
            PixelFxSprite hit = PixelFxSprite.Spawn(wallFx, VfxBodies.Lift(at, 1f), Vector3.zero);
            if (hit == null) return;
            hit.Delay(index * 0.06f);
            Mirror(hit, Vector3.Dot(along, cam.transform.up) > 0f);
        }

        private static void Mirror(PixelFxSprite fx, bool flip)
        {
            if (fx != null && fx.TryGetComponent(out SpriteRenderer r)) r.flipX = flip;
        }
    }
}
