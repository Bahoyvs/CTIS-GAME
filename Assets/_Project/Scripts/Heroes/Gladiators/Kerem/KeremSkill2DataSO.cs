using System.Collections;
using System.Collections.Generic;
using CBuilding.Abilities;
using CBuilding.Abilities.Delivery;
using CBuilding.Core;
using CBuilding.Data;
using CBuilding.Enemies;
using CBuilding.StatusEffects;
using CBuilding.VFX;
using UnityEngine;
using UnityEngine.AI;

namespace CBuilding.Heroes
{
    /// <summary>
    /// Kerem Skill 2 — Convergence. Up to 3 charges. Pulls every nearby enemy into a tight
    /// straight line in front of Kerem, then immediately pushes them away along the aim
    /// direction. They are Stunned where they land; one that hits a wall takes damage and
    /// a longer Stun. Stage Bosses are immune to forced movement (global rule).
    /// Movement is server-driven like the telekinesis drag (NavMeshAgent off while moved).
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Abilities/Heroes/Kerem/Skill2", fileName = "Ability_Kerem_Skill2")]
    public class KeremSkill2DataSO : AbilityDataSO
    {
        [Header("Pull")]
        [Min(0.5f)] public float pullRadius = 6f;
        [Tooltip("Line starts this far in front of Kerem.")]
        [Min(0f)] public float lineStart = 1.5f;
        [Min(0.5f)] public float lineLength = 5f;
        [Tooltip("Max gap between enemies in the line (they pack tighter when many).")]
        [Min(0.1f)] public float maxSpacing = 1f;
        [Min(0.05f)] public float pullDuration = 0.25f;

        [Header("Push")]
        [Min(0f)] public float pushDistance = 5f;
        [Min(0.05f)] public float pushDuration = 0.2f;
        public LayerMask enemyLayers = 1 << 8; // Enemy
        public LayerMask wallLayers = 1 << 6;  // Level

        [Header("Landing")]
        public EffectDataSO stunEffect;     // Fx_Kerem_Stun
        public EffectDataSO wallStunEffect; // Fx_Kerem_StunWall (longer)
        [Min(0f)] public float wallDamage = 25f;

        public override AbilityRuntime CreateRuntime() => new Runtime();

        protected override void OnValidate()
        {
            base.OnValidate();
            mode = AbilityMode.ChargeBased;
        }

        private class Runtime : AbilityRuntime
        {
            private static readonly Collider[] Buffer = new Collider[64];

            public override void Execute()
            {
                var data = (KeremSkill2DataSO)Data;
                Vector3 origin = Controller.transform.position;
                Vector3 dir = Controller.CurrentAimPoint - origin;
                dir.y = 0f;
                dir = dir.sqrMagnitude > 0.01f ? dir.normalized : Controller.transform.forward;

                var targets = new List<BaseEnemy>();
                int count = Physics.OverlapSphereNonAlloc(origin, data.pullRadius, Buffer, data.enemyLayers,
                    QueryTriggerInteraction.Collide);
                for (int i = 0; i < count; i++)
                {
                    GameObject root = AbilityTargeting.ResolveRoot(Buffer[i]);
                    if (!AbilityTargeting.PassesFilter(root, Controller.gameObject, TeamFilter.Enemies)) continue;
                    if (!root.TryGetComponent<BaseEnemy>(out var enemy) || enemy.Tier == EnemyTier.Boss) continue;
                    if (!targets.Contains(enemy)) targets.Add(enemy);
                }
                if (targets.Count == 0)
                {
                    if (Controller.TryGetComponent(out KeremConvergeVfx empty)) empty.ServerPlay(origin, dir, System.Array.Empty<KeremConvergeVfx.Landing>());
                    LeaveTrace(data, origin, dir, data.lineStart + data.pushDistance);
                    return;
                }

                targets.Sort((a, b) =>
                    (a.transform.position - origin).sqrMagnitude.CompareTo((b.transform.position - origin).sqrMagnitude));

                Controller.StartCoroutine(Converge(data, targets, origin, dir));
            }

            private IEnumerator Converge(KeremSkill2DataSO data, List<BaseEnemy> targets, Vector3 origin, Vector3 dir)
            {
                int n = targets.Count;
                float spacing = n > 1 ? Mathf.Min(data.maxSpacing, data.lineLength / (n - 1)) : 0f;
                var starts = new Vector3[n];
                var slots = new Vector3[n];
                var landings = new Vector3[n];
                var hitWall = new bool[n];
                var visual = new KeremConvergeVfx.Landing[n]; // what the clients need to draw it

                for (int i = 0; i < n; i++)
                {
                    starts[i] = targets[i].transform.position;
                    slots[i] = origin + dir * (data.lineStart + i * spacing);
                    slots[i].y = starts[i].y;

                    landings[i] = slots[i] + dir * data.pushDistance;
                    if (Physics.Raycast(slots[i] + Vector3.up * 0.5f, dir, out RaycastHit hit, data.pushDistance,
                            data.wallLayers, QueryTriggerInteraction.Ignore))
                    {
                        hitWall[i] = true;
                        landings[i] = slots[i] + dir * Mathf.Max(0f, hit.distance - 0.5f);
                        visual[i].WallNormal = hit.normal;
                    }
                    visual[i].EnemyId = targets[i].NetworkObjectId;
                    visual[i].Position = landings[i];

                    if (targets[i].TryGetComponent<NavMeshAgent>(out var agent)) agent.enabled = false;
                }

                if (Controller.TryGetComponent(out KeremConvergeVfx vfx)) vfx.ServerPlay(origin, dir, visual);

                yield return Move(targets, starts, slots, data.pullDuration);
                float reach = data.lineStart;
                foreach (Vector3 landing in landings) reach = Mathf.Max(reach, Vector3.Dot(landing - origin, dir));
                LeaveTrace(data, origin, dir, reach);
                yield return Move(targets, slots, landings, data.pushDuration);

                for (int i = 0; i < n; i++)
                {
                    BaseEnemy enemy = targets[i];
                    if (enemy == null || !enemy.IsAlive) continue;

                    if (enemy.TryGetComponent<NavMeshAgent>(out var agent))
                    {
                        agent.enabled = true;
                        agent.Warp(enemy.transform.position);
                    }

                    if (hitWall[i])
                    {
                        enemy.TakeDamage(new DamageInfo(data.wallDamage, enemy.transform.position, dir, 0f,
                            Controller.gameObject, DamageFlags.Ability));
                    }

                    EffectDataSO stun = hitWall[i] ? data.wallStunEffect : data.stunEffect;
                    if (stun != null && enemy.IsAlive && enemy.TryGetComponent<StatusEffectController>(out var status))
                        status.ApplyEffect(stun, Controller.gameObject);
                }
            }

            /// <summary>Ultimate Mode: the line the enemies are pushed along burns, up to the first wall.</summary>
            private void LeaveTrace(KeremSkill2DataSO data, Vector3 origin, Vector3 dir, float reach)
            {
                if (!Controller.TryGetComponent(out KeremUltimateController ult)) return;
                if (Physics.Raycast(origin + Vector3.up * 0.5f, dir, out RaycastHit hit, reach, data.wallLayers,
                        QueryTriggerInteraction.Ignore))
                    reach = Mathf.Max(0f, hit.distance - 0.5f);
                ult.ServerLeaveTraceLine(origin + dir * Mathf.Min(data.lineStart, reach), origin + dir * reach);
            }

            private static IEnumerator Move(List<BaseEnemy> targets, Vector3[] from, Vector3[] to, float duration)
            {
                for (float t = 0f; t < duration; t += Time.deltaTime)
                {
                    float k = t / duration;
                    for (int i = 0; i < targets.Count; i++)
                    {
                        if (targets[i] != null && targets[i].IsAlive)
                            targets[i].transform.position = Vector3.Lerp(from[i], to[i], k);
                    }
                    yield return null;
                }
                for (int i = 0; i < targets.Count; i++)
                    if (targets[i] != null && targets[i].IsAlive) targets[i].transform.position = to[i];
            }
        }
    }
}
