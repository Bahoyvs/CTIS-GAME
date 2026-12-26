using System;
using System.Collections.Generic;
using CBuilding.Abilities;
using CBuilding.Bosses;
using CBuilding.Enemies.Spawning;
using CBuilding.StatusEffects;
using UnityEngine;

namespace CBuilding.Heroes.Bahadir
{
    /// <summary>Logic half of <see cref="BahadirUltimateDataSO"/>. See that class for the design note.</summary>
    public class BahadirUltimateRuntime : AbilityRuntime
    {
        /// <summary>Server: the hack started (caster, hack seconds, the target's position). VFX hook.</summary>
        public static event Action<GameObject, float, List<Vector3>> OnRootkitStarted;
        /// <summary>Server: the hack ended (caster, completed). VFX hook.</summary>
        public static event Action<GameObject, bool> OnRootkitEnded;

        // Picked in CanActivate (cursor), kept for the whole channel.
        private BossBase _boss;
        private SpawnNode _node;

        public override bool CanActivate()
        {
            var data = (BahadirUltimateDataSO)Data;
            _boss = null;
            _node = null;

            Vector3 cursor = Controller.CurrentAimPoint;
            Vector3 me = Controller.transform.position;
            float rangeSq = data.maxHackRange * data.maxHackRange;

            BossBase boss = BossBase.Active;
            if (boss != null && boss.IsAlive && !boss.IsSpawning
                && FlatSq(boss.transform.position - cursor) <= data.bossCursorRadius * data.bossCursorRadius
                && FlatSq(boss.transform.position - me) <= rangeSq)
            {
                _boss = boss;
                return true;
            }

            float bestSq = data.spawnZoneCursorRadius * data.spawnZoneCursorRadius;
            foreach (SpawnNode node in SpawnNode.ActiveNodes)
            {
                if (node == null || !node.CanBeHacked) continue;
                if (FlatSq(node.transform.position - me) > rangeSq) continue;
                float sq = FlatSq(node.transform.position - cursor);
                if (sq <= bestSq) { bestSq = sq; _node = node; }
            }
            return _node != null;
        }

        public override void Execute()
        {
            var data = (BahadirUltimateDataSO)Data;

            if (data.selfRootEffect != null && Controller.TryGetComponent(out StatusEffectController status))
                status.ApplyEffect(data.selfRootEffect, Controller.gameObject);

            Vector3 target = _boss != null ? _boss.transform.position : _node.transform.position;
            OnRootkitStarted?.Invoke(Controller.gameObject, data.channelDuration, new List<Vector3> { target });
        }

        public override void ChannelEnd(bool completed)
        {
            var data = (BahadirUltimateDataSO)Data;

            if (data.selfRootEffect != null && Controller.TryGetComponent(out StatusEffectController status))
                status.RemoveEffect(data.selfRootEffect);
            OnRootkitEnded?.Invoke(Controller.gameObject, completed);

            BossBase boss = _boss;
            SpawnNode node = _node;
            _boss = null;
            _node = null;
            if (!completed) return; // cancelled (his death): nothing of the hack happens

            if (boss != null && boss.IsAlive)
            {
                boss.ServerHack(Controller.gameObject, data.bossCastsCancelled, data.bossHackedSeconds,
                    boss.MaxHealth * data.bossDamagePerCancel, data.bossHackedStatus);
            }
            else if (node != null && data.spawnZoneSpyware != null)
            {
                node.ServerHack(Controller.gameObject, data.spawnZoneSpyware, data.spawnHackWindowSeconds);
            }

            if (Controller.TryGetComponent(out BahadirRootAccess rootAccess))
                rootAccess.ServerBegin(data.rootAccessSeconds);
        }

        private static float FlatSq(Vector3 v) { v.y = 0f; return v.sqrMagnitude; }
    }
}
