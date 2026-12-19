using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;
using CBuilding.Core;
using CBuilding.Heroes;
using CBuilding.Heroes.Ironworks;
using CBuilding.StatusEffects;

namespace CBuilding.Bosses
{
    /// <summary>
    /// Stage 1 boss (01-stage-regular.md): Tectonic Slam (Basic Attack) + 6 abilities on a
    /// cooldown rotation. Server runs every ability as a coroutine; clients only see
    /// NetworkTransform movement, the Bulwark NetworkVariable and BossBase.Fx shapes.
    /// Monolith walls are plain local GameObjects created on every peer from one ClientRpc
    /// (collider + carving NavMeshObstacle), so no extra network prefabs are needed.
    /// Barrier Block works through BaseHero.TakeDamage (see BossBase.HitHero); the dash breaks
    /// Ironworks' Hex Barrier.
    /// </summary>
    public class WallWeaver : BossBase
    {
        private enum Ability { Seismic, Spikes, Focal, Monolith, Demolition, Bulwark }

        [SerializeField] private WallWeaverDataSO ww;
        [SerializeField] private SiphonBulwark bulwark;

        private static readonly Color Telegraph = new(1f, 0.85f, 0.2f);
        private static readonly Color Earth = new(0.45f, 0.32f, 0.2f);
        private static readonly Color Rock = new(0.35f, 0.33f, 0.3f);

        private readonly float[] _readyAt = new float[6];
        private readonly Dictionary<int, GameObject> _walls = new(); // all peers; null = expired
        private float _nextAbilityTime;
        private float _nextSlamTime;
        private int _nextWallId;
        private bool _casting;

        protected override bool BrainPaused => _casting;

        protected override void ResetServerState()
        {
            base.ResetServerState();
            System.Array.Clear(_readyAt, 0, _readyAt.Length);
            _nextAbilityTime = Time.time + ww.FirstAbilityDelay;
            _nextSlamTime = 0f;
            _casting = false;
        }

        public override void OnNetworkDespawn()
        {
            base.OnNetworkDespawn();
            ClearWallsLocal();
        }

        protected override void Update()
        {
            base.Update();
            if (!IsServer || !IsAlive || IsSpawning || _casting || IsBossStunned) return;
            if (Time.time >= _nextAbilityTime) TryStartAbility();
        }

        protected override void OnBossDied()
        {
            _casting = false;
            if (bulwark != null) bulwark.Lower();
            ClearWallsLocal();
            ClearWallsClientRpc();
        }

        // ---------------------------------------------------------------- Basic Attack (SERVER)

        /// <summary>Tectonic Slam: AoE around itself + 0.25 s Micro-Stun.</summary>
        protected override void TickAttack()
        {
            if (Time.time < _nextSlamTime) return;
            _nextSlamTime = Time.time + Data.AttackCooldown;

            float r = ww.SlamRadius;
            Fx(FxShape.Disc, transform.position, Vector3.forward, new Vector3(r * 2f, 0.05f, r * 2f), Earth, 0.3f);
            foreach (BaseHero hero in LivingHeroes())
                if (Flat(hero.transform.position - transform.position).sqrMagnitude <= r * r)
                    HitHero(hero, Data.AttackDamage, ww.SlamMicroStun, DamageFlags.Melee);
            CombatLogManager.LogAction(DisplayName, "used", "Tectonic_Slam", transform.position);
        }

        // ---------------------------------------------------------------- Rotation (SERVER)

        private WallWeaverDataSO.Timing TimingOf(Ability a) => a switch
        {
            Ability.Seismic => ww.Seismic,
            Ability.Spikes => ww.Spikes,
            Ability.Focal => ww.Focal,
            Ability.Monolith => ww.Monolith,
            Ability.Demolition => ww.Demolition,
            _ => ww.Bulwark
        };

        private void TryStartAbility()
        {
            if (TargetableHeroes().Count == 0) return;

            var options = new List<Ability>();
            for (int i = 0; i < _readyAt.Length; i++)
            {
                var a = (Ability)i;
                if (Time.time < _readyAt[i]) continue;
                if (a == Ability.Demolition && ActiveWallIds().Count == 0) continue;
                if (a == Ability.Bulwark && bulwark == null) continue;
                options.Add(a);
            }
            if (options.Count == 0) return;

            Ability pick = options[Random.Range(0, options.Count)];
            _readyAt[(int)pick] = Time.time + TimingOf(pick).Cooldown;
            if (ServerTryCancelCastByHack(pick.ToString()))
            {
                _nextAbilityTime = Time.time + ww.AbilityGap; // the cancelled cast still costs its turn
                return;
            }
            StartCoroutine(Cast(pick));
        }

        private IEnumerator Cast(Ability a)
        {
            _casting = true;
            CombatLogManager.LogAction(DisplayName, "used", a.ToString(), transform.position);
            yield return a switch
            {
                Ability.Seismic => SeismicExpanse(),
                Ability.Spikes => ConcentricSpikes(),
                Ability.Focal => FocalFire(),
                Ability.Monolith => MonolithConjure(),
                Ability.Demolition => Demolition(),
                _ => SiphonBulwarkCast()
            };
            _casting = false;
            _nextAbilityTime = Time.time + ww.AbilityGap;
        }

        private BaseHero PickTarget()
        {
            List<BaseHero> heroes = TargetableHeroes();
            if (CurrentTarget != null && heroes.Contains(CurrentTarget)) return CurrentTarget;
            return heroes.Count > 0 ? heroes[Random.Range(0, heroes.Count)] : null;
        }

        private Vector3 DirTo(Vector3 point)
        {
            Vector3 d = Flat(point - transform.position);
            return d.sqrMagnitude > 0.01f ? d.normalized : Flat(transform.forward).normalized;
        }

        private void Face(Vector3 dir) => transform.rotation = Quaternion.LookRotation(dir);

        // ---------------------------------------------------------------- Seismic Expanse

        /// <summary>180° frontal shockwave to the arena edge; ignores walls; damage + 1.5 s Stun.</summary>
        private IEnumerator SeismicExpanse()
        {
            BaseHero target = PickTarget();
            if (target == null) yield break;
            Vector3 fwd = DirTo(target.transform.position);
            Face(fwd);
            Vector3 origin = transform.position;

            for (int deg = -90; deg <= 90; deg += 30)
            {
                Vector3 d = Quaternion.Euler(0f, deg, 0f) * fwd;
                Fx(FxShape.Box, origin + d * 3f, d, new Vector3(0.4f, 0.05f, 6f), Telegraph, ww.Seismic.Windup);
            }
            yield return Wait(ww.Seismic.Windup);

            float life = ww.SeismicRange / ww.SeismicSpeed;
            for (int deg = -90; deg <= 90; deg += 15)
            {
                Vector3 d = Quaternion.Euler(0f, deg, 0f) * fwd;
                Fx(FxShape.Box, origin, d, new Vector3(2f, 0.4f, 0.6f), Earth, life, d * ww.SeismicSpeed);
            }

            var hit = new HashSet<BaseHero>();
            for (float front = 0f; front < ww.SeismicRange; front += ww.SeismicSpeed * Time.deltaTime)
            {
                foreach (BaseHero hero in LivingHeroes())
                {
                    if (hit.Contains(hero)) continue;
                    Vector3 d = Flat(hero.transform.position - origin);
                    if (d.magnitude > front || Vector3.Dot(d, fwd) < 0f) continue;
                    hit.Add(hero);
                    HitHero(hero, ww.SeismicDamage, ww.SeismicStun, DamageFlags.Ability | DamageFlags.IgnoresBarriers);
                }
                yield return null;
            }
        }

        // ---------------------------------------------------------------- Concentric Spikes

        /// <summary>3 casts back-to-back, each on a different hero when possible.</summary>
        private IEnumerator ConcentricSpikes()
        {
            int offset = Random.Range(0, 4);
            for (int i = 0; i < ww.SpikeCasts; i++)
            {
                List<BaseHero> heroes = TargetableHeroes();
                if (heroes.Count == 0) yield break;
                StartCoroutine(SpikeField(heroes[(i + offset) % heroes.Count].transform.position));
                yield return Wait(ww.SpikeCastInterval);
            }
        }

        /// <summary>One cast: ripple → main spike (burst + Stun) → 4 rings outward → lingering field.</summary>
        private IEnumerator SpikeField(Vector3 c)
        {
            const int rings = 4;
            float outer = ww.SpikeCenterRadius + rings * ww.SpikeRingWidth;
            float fieldEnd = 1f + rings * ww.SpikeRingInterval + ww.SpikeLingerDuration;

            Fx(FxShape.Disc, c, Vector3.forward, new Vector3(outer * 2f, 0.02f, outer * 2f), Earth, ww.Spikes.Windup);
            Fx(FxShape.Disc, c + Vector3.up * 0.01f, Vector3.forward,
               new Vector3(ww.SpikeCenterRadius * 2f, 0.03f, ww.SpikeCenterRadius * 2f), Telegraph, ww.Spikes.Windup);
            yield return new WaitForSeconds(ww.Spikes.Windup);

            float d0 = ww.SpikeCenterRadius * 2f;
            Fx(FxShape.Box, c + Vector3.up, Vector3.forward, new Vector3(d0 * 0.6f, 2f, d0 * 0.6f), Rock, fieldEnd);
            foreach (BaseHero hero in LivingHeroes())
                if (Flat(hero.transform.position - c).magnitude <= ww.SpikeCenterRadius)
                    HitHero(hero, ww.SpikeCenterDamage, ww.SpikeStun);

            float t0 = Time.time, nextTick = Time.time;
            int activeBands = 1; // band 0 = main spike, bands 1..4 = rings
            while (Time.time - t0 < fieldEnd)
            {
                float t = Time.time - t0;
                while (activeBands <= rings && t >= 1f + (activeBands - 1) * ww.SpikeRingInterval)
                {
                    float r = ww.SpikeCenterRadius + activeBands * ww.SpikeRingWidth;
                    Fx(FxShape.Disc, c - Vector3.up * 0.01f * activeBands, Vector3.forward,
                       new Vector3(r * 2f, 0.3f, r * 2f), Earth, fieldEnd - t);
                    activeBands++;
                }

                if (Time.time >= nextTick)
                {
                    nextTick += ww.SpikeLingerTick;
                    foreach (BaseHero hero in LivingHeroes())
                    {
                        float d = Flat(hero.transform.position - c).magnitude;
                        int band = d <= ww.SpikeCenterRadius ? 0
                            : Mathf.CeilToInt((d - ww.SpikeCenterRadius) / ww.SpikeRingWidth);
                        if (band >= activeBands) continue;
                        HitHero(hero, Pick(ww.SpikeLingerDamage, band), Pick(ww.SpikeLingerSlow, band), DamageFlags.DoT);
                    }
                }
                yield return null;
            }
        }

        private static T Pick<T>(T[] arr, int i) => arr == null || arr.Length == 0 ? default : arr[Mathf.Min(i, arr.Length - 1)];

        // ---------------------------------------------------------------- Focal Fire

        /// <summary>4 parallel seismic lines; first hero struck is Stunned and takes 3 artillery rocks.</summary>
        private IEnumerator FocalFire()
        {
            BaseHero target = PickTarget();
            if (target == null) yield break;
            Vector3 fwd = DirTo(target.transform.position);
            Vector3 right = Vector3.Cross(Vector3.up, fwd);
            Face(fwd);
            Vector3 origin = transform.position;
            float width = (ww.FocalLines - 1) * ww.FocalLineSpacing;

            Fx(FxShape.Box, origin + fwd * ww.FocalRange * 0.5f, fwd,
               new Vector3(width + 1f, 0.02f, ww.FocalRange), Telegraph, ww.Focal.Windup);
            yield return Wait(ww.Focal.Windup);

            float life = ww.FocalRange / ww.FocalSpeed;
            for (int l = 0; l < ww.FocalLines; l++)
            {
                Vector3 p = origin + right * (l * ww.FocalLineSpacing - width * 0.5f);
                Fx(FxShape.Box, p, fwd, new Vector3(0.25f, 0.15f, 1.2f), Earth, life, fwd * ww.FocalSpeed);
            }

            BaseHero victim = null;
            var hit = new HashSet<BaseHero>();
            bool waveDone = false;
            StartCoroutine(FocalWave(origin, fwd, right, width * 0.5f + 0.5f, hit, h => victim ??= h, () => waveDone = true));
            while (victim == null && !waveDone) yield return null;
            if (victim == null) yield break;

            // Aggro lock: rocks at the victim's spot (the victim is Stunned in place).
            float lastTravel = 0f;
            for (int i = 0; i < ww.RockCount && victim.IsAlive; i++)
            {
                Vector3 from = transform.position + Vector3.up * 2f;
                Vector3 to = victim.transform.position;
                lastTravel = Vector3.Distance(from, to) / ww.RockSpeed;
                Fx(FxShape.Ball, from, fwd, Vector3.one * 0.9f, Rock, lastTravel, (to - from).normalized * ww.RockSpeed);
                StartCoroutine(RockImpact(to, lastTravel));
                yield return Wait(ww.RockInterval);
            }
            yield return new WaitForSeconds(lastTravel);

            if (victim != null && victim.TryGetComponent(out StatusEffectController s) && ww.FocalStun != null)
                s.RemoveEffect(ww.FocalStun); // Freed after the volley.
        }

        private IEnumerator FocalWave(Vector3 origin, Vector3 fwd, Vector3 right, float halfWidth,
                                      HashSet<BaseHero> hit, System.Action<BaseHero> onHit, System.Action onDone)
        {
            for (float front = 0f; front < ww.FocalRange; front += ww.FocalSpeed * Time.deltaTime)
            {
                foreach (BaseHero hero in LivingHeroes())
                {
                    if (hit.Contains(hero)) continue;
                    Vector3 d = Flat(hero.transform.position - origin);
                    float along = Vector3.Dot(d, fwd);
                    if (along < 0f || along > front || Mathf.Abs(Vector3.Dot(d, right)) > halfWidth) continue;
                    hit.Add(hero);
                    if (HitHero(hero, ww.FocalDamage, ww.FocalStun)) onHit(hero); // a Blocked line frees no rocks
                }
                yield return null;
            }
            onDone();
        }

        private IEnumerator RockImpact(Vector3 at, float delay)
        {
            yield return new WaitForSeconds(delay);
            float r = ww.RockRadius;
            Fx(FxShape.Disc, at, Vector3.forward, new Vector3(r * 2f, 0.05f, r * 2f), new Color(1f, 0.45f, 0.1f), 0.3f);
            foreach (BaseHero hero in LivingHeroes())
                if (Flat(hero.transform.position - at).sqrMagnitude <= r * r)
                    HitHero(hero, ww.RockDamage, null);
        }

        // ---------------------------------------------------------------- Monolith Conjure

        /// <summary>3 impassable walls between heroes (or around a lone hero) to split the team.</summary>
        private IEnumerator MonolithConjure()
        {
            Fx(FxShape.Disc, transform.position, Vector3.forward, new Vector3(4f, 0.05f, 4f), Telegraph, ww.Monolith.Windup);
            yield return Wait(ww.Monolith.Windup);

            List<BaseHero> heroes = TargetableHeroes();
            if (heroes.Count == 0) yield break;

            var positions = new List<Vector3>();
            var forwards = new List<Vector3>(); // wall's thin axis; its long axis cuts the line between heroes
            float minGap = ww.WallSize.z * 2f + 1f;
            for (int i = 0; i < heroes.Count && positions.Count < ww.WallCount; i++)
            for (int j = i + 1; j < heroes.Count && positions.Count < ww.WallCount; j++)
            {
                Vector3 a = heroes[i].transform.position, b = heroes[j].transform.position;
                Vector3 d = Flat(b - a);
                if (d.magnitude < minGap) continue;
                positions.Add((a + b) * 0.5f);
                forwards.Add(d.normalized);
            }

            Vector3 anchor = heroes[Random.Range(0, heroes.Count)].transform.position;
            float baseYaw = Random.Range(0f, 360f);
            for (int k = 0; positions.Count < ww.WallCount; k++)
            {
                Vector3 dir = Quaternion.Euler(0f, baseYaw + k * 120f, 0f) * Vector3.forward;
                positions.Add(anchor + dir * ww.WallOffset);
                forwards.Add(dir);
            }

            int firstId = _nextWallId;
            _nextWallId += positions.Count;
            SpawnWallsLocal(firstId, positions.ToArray(), forwards.ToArray());
            SpawnWallsClientRpc(firstId, positions.ToArray(), forwards.ToArray());
        }

        [ClientRpc]
        private void SpawnWallsClientRpc(int firstId, Vector3[] positions, Vector3[] forwards)
        {
            if (!IsServer) SpawnWallsLocal(firstId, positions, forwards); // Host already built them.
        }

        private void SpawnWallsLocal(int firstId, Vector3[] positions, Vector3[] forwards)
        {
            for (int i = 0; i < positions.Length; i++)
            {
                GameObject go;
                if (ww.WallPrefab != null) go = Instantiate(ww.WallPrefab);
                else
                {
                    go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    go.GetComponent<Renderer>().material.color = Rock;
                    go.transform.localScale = ww.WallSize;
                    go.AddComponent<NavMeshObstacle>().carving = true;
                }
                go.name = $"Monolith_{firstId + i}";
                go.transform.SetPositionAndRotation(positions[i] + Vector3.up * ww.WallSize.y * 0.5f,
                    Quaternion.LookRotation(forwards[i]));
                _walls[firstId + i] = go;
                Destroy(go, ww.WallDuration);
            }
        }

        private List<int> ActiveWallIds()
        {
            var ids = new List<int>();
            foreach (var kv in _walls) if (kv.Value != null) ids.Add(kv.Key);
            return ids;
        }

        [ClientRpc]
        private void ShatterWallClientRpc(int id)
        {
            if (_walls.TryGetValue(id, out GameObject go) && go != null) Destroy(go);
            _walls.Remove(id);
        }

        [ClientRpc]
        private void ClearWallsClientRpc() => ClearWallsLocal();

        private void ClearWallsLocal()
        {
            foreach (GameObject go in _walls.Values) if (go != null) Destroy(go);
            _walls.Clear();
        }

        // ---------------------------------------------------------------- Demolition

        /// <summary>Unstoppable dash into a wall; path hits knock aside, the shatter crushes and knocks back.</summary>
        private IEnumerator Demolition()
        {
            List<int> ids = ActiveWallIds();
            if (ids.Count == 0) yield break;

            // The wall with the most heroes in shatter range (ties: the first).
            int wallId = ids[0];
            int best = -1;
            foreach (int id in ids)
            {
                int n = 0;
                foreach (BaseHero h in LivingHeroes())
                    if (Flat(h.transform.position - _walls[id].transform.position).magnitude <= ww.ShatterRadius) n++;
                if (n > best) { best = n; wallId = id; }
            }

            Vector3 wallPos = _walls[wallId].transform.position;
            wallPos.y = transform.position.y;
            Vector3 dir = DirTo(wallPos);
            float dist = Mathf.Max(0f, Flat(wallPos - transform.position).magnitude - ww.WallSize.z);
            Face(dir);
            Fx(FxShape.Box, transform.position + dir * dist * 0.5f, dir,
               new Vector3(ww.DashPathRadius * 2f, 0.02f, dist), Telegraph, ww.Demolition.Windup);
            yield return Wait(ww.Demolition.Windup);

            Agent.enabled = false; // Manual, unstoppable movement (no Wait: Stuns don't stop the dash).
            var hit = new HashSet<BaseHero>();
            for (float traveled = 0f; traveled < dist; )
            {
                float step = Mathf.Min(ww.DashSpeed * Time.deltaTime, dist - traveled);
                transform.position += dir * step;
                traveled += step;
                // The dash breaks any player barrier in its path (copy: ServerBreak despawns → edits Active).
                foreach (IronworksHexBarrier barrier in IronworksHexBarrier.Active.ToArray())
                    if (barrier != null && barrier.Contains(transform.position)) barrier.ServerBreak();
                foreach (BaseHero hero in LivingHeroes())
                {
                    Vector3 d = Flat(hero.transform.position - transform.position);
                    if (hit.Contains(hero) || d.magnitude > ww.DashPathRadius) continue;
                    hit.Add(hero);
                    Vector3 side = d - dir * Vector3.Dot(d, dir);
                    if (HitHero(hero, ww.DashPathDamage, null))
                        KnockbackHero(hero, side.sqrMagnitude > 0.01f ? side : Vector3.Cross(Vector3.up, dir), ww.DashPathKnockback);
                }
                yield return null;
            }

            if (_walls.TryGetValue(wallId, out GameObject wall) && wall != null) Destroy(wall);
            _walls.Remove(wallId);
            ShatterWallClientRpc(wallId);

            float r = ww.ShatterRadius;
            Fx(FxShape.Disc, wallPos, Vector3.forward, new Vector3(r * 2f, 0.05f, r * 2f), Rock, 0.4f);
            foreach (BaseHero hero in LivingHeroes())
            {
                Vector3 d = Flat(hero.transform.position - wallPos);
                if (d.magnitude > r) continue;
                if (HitHero(hero, ww.ShatterDamage, null)) // shrapnel can be Blocked
                    KnockbackHero(hero, d.sqrMagnitude > 0.01f ? d : dir, ww.ShatterKnockback);
            }

            Agent.enabled = true;
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit navHit, 3f, NavMesh.AllAreas))
                Agent.Warp(navHit.position);
        }

        // ---------------------------------------------------------------- Siphon Bulwark

        /// <summary>4 s barrier eating projectiles; leftover FP becomes a permanent Shield.</summary>
        private IEnumerator SiphonBulwarkCast()
        {
            BaseHero target = PickTarget();
            if (target != null) Face(DirTo(target.transform.position));
            yield return Wait(ww.Bulwark.Windup);

            bulwark.Raise(ww.BulwarkFp);
            float end = Time.time + ww.BulwarkDuration;
            while (Time.time < end && bulwark.IsAlive) yield return null;

            float left = bulwark.Lower();
            if (left > 0f && Shield != null)
            {
                Shield.ServerAddShield(left); // duration 0 = permanent until consumed
                CombatLogManager.LogAction(DisplayName, "gained", $"{left:F0} Shield", transform.position);
            }
        }
    }
}
