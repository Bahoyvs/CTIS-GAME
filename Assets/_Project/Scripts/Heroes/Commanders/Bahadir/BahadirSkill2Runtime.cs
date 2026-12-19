using System.Collections;
using CBuilding.Abilities;
using CBuilding.Abilities.Delivery;
using CBuilding.Enemies;
using CBuilding.StatusEffects;
using UnityEngine;

namespace CBuilding.Heroes.Bahadir
{
    /// <summary>Logic half of <see cref="BahadirSkill2DataSO"/>. See that class for the design note.</summary>
    public class BahadirSkill2Runtime : AbilityRuntime
    {
        /// <summary>Server-side VFX hooks: (caster, where the marked enemy died, chain window seconds).</summary>
        public static event System.Action<GameObject, Vector3, float> OnVirusReturned;
        /// <summary>Server-side VFX hook: the chain window closed (used by a stun, or timed out). (caster)</summary>
        public static event System.Action<GameObject> OnChainWindowClosed;

        private bool _returningVirus;
        private Coroutine _windowRoutine;

        protected override void OnInitialize()
        {
            SpywareMarkStatus.OnMarkedTargetDied += HandleMarkedTargetDied;
            ApplyStatusEffectSO.OnAnyStatusApplied += HandleAnyStatusApplied;
        }

        private BaseEnemy _target; // picked in CanActivate, used by the Execute right after it

        /// <summary>No enemy under the cursor → the press does nothing (no charge spent).</summary>
        public override bool CanActivate()
        {
            var data = (BahadirSkill2DataSO)Data;
            _target = FindEnemyUnderCursor(Controller.CurrentAimPoint, data.cursorRadius);
            return _target != null && data.markEffect != null;
        }

        public override void Execute()
        {
            var data = (BahadirSkill2DataSO)Data;
            if (_target == null) return;
            var ctx = new EffectContext(_target.gameObject, Controller.gameObject,
                _target.transform.position, Controller.transform.position);
            data.markEffect.Apply(in ctx);
            _target = null;
        }

        private static BaseEnemy FindEnemyUnderCursor(Vector3 cursor, float radius)
        {
            BaseEnemy best = null;
            float bestSq = radius * radius;
            foreach (BaseEnemy enemy in EnemyRegistry.GetAllAlive())
            {
                if (enemy.IsHeroAlly || enemy.IsSpawning) continue; // never a Bodyguard
                Vector3 d = enemy.transform.position - cursor;
                d.y = 0f;
                if (d.sqrMagnitude <= bestSq) { bestSq = d.sqrMagnitude; best = enemy; }
            }
            return best;
        }

        // ---- Virus-return: a target WE marked died while marked ----

        private void HandleMarkedTargetDied(GameObject source, GameObject victim)
        {
            if (source != Controller.gameObject) return;
            OnVirusReturned?.Invoke(Controller.gameObject, victim != null ? victim.transform.position : Controller.transform.position,
                ((BahadirSkill2DataSO)Data).chainWindowSeconds);
            HandleVirusReturned();
        }

        private void HandleVirusReturned()
        {
            var data = (BahadirSkill2DataSO)Data;

            if (Controller.TryGetComponent<StatusEffectController>(out var status) && data.cooldownReductionEffect != null)
            {
                status.ApplyEffect(data.cooldownReductionEffect, Controller.gameObject);
            }

            _returningVirus = true;
            if (_windowRoutine != null) Controller.StopCoroutine(_windowRoutine);
            _windowRoutine = Controller.StartCoroutine(ChainWindowCoroutine(data.chainWindowSeconds));
        }

        private IEnumerator ChainWindowCoroutine(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            _returningVirus = false;
            _windowRoutine = null;
            OnChainWindowClosed?.Invoke(Controller.gameObject);
        }

        // ---- Chain re-mark: the next Bahadır-sourced stun inside the window ----

        private void HandleAnyStatusApplied(EffectDataSO appliedEffect, GameObject caster, GameObject target)
        {
            var data = (BahadirSkill2DataSO)Data;
            if (!_returningVirus) return;
            if (caster != Controller.gameObject) return;
            if (data.bahadirStunEffect == null || appliedEffect != data.bahadirStunEffect) return;

            OnBahadirSourcedStunLanded(target, data);
        }

        private void OnBahadirSourcedStunLanded(GameObject target, BahadirSkill2DataSO data)
        {
            _returningVirus = false;
            OnChainWindowClosed?.Invoke(Controller.gameObject);
            if (_windowRoutine != null)
            {
                Controller.StopCoroutine(_windowRoutine);
                _windowRoutine = null;
            }

            if (data.chainMarkEffect == null) return;

            var ctx = new EffectContext(target, Controller.gameObject, target.transform.position, Controller.transform.position);
            data.chainMarkEffect.Apply(in ctx); // no charge spent — the mark shot itself wasn't fired
        }
    }
}
