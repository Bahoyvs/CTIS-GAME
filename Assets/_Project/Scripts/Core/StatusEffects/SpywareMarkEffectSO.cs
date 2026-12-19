using System;
using CBuilding.Core;
using CBuilding.Enemies;
using UnityEngine;

namespace CBuilding.StatusEffects
{
    /// <summary>
    /// GS-9 — Bahadır's Spyware mark. The damage-modifier (incomingDamageMultiplier) and
    /// chip DoT (damagePerTick) come from the EffectDataSO fields, like GenericStatusEffect.
    ///
    /// Several Spyware can sit on one enemy (stackingPolicy = StackIntensity, maxStacks): each
    /// extra one adds less than the last (<see cref="stackFalloff"/>), so the bonus grows but
    /// flattens out. However many it carries, its death returns ONE Spyware (one status
    /// instance, one <see cref="SpywareMarkStatus.OnMarkedTargetDied"/>).
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Status Effects/Spyware Mark", fileName = "Fx_Spyware")]
    public class SpywareMarkEffectSO : EffectDataSO
    {
        [Header("Stacked Spyware")]
        [Tooltip("Each extra Spyware adds this fraction of the previous one's bonus. 0.4 with +25%: x1 +25%, x2 +35%, x3 +39%, x4 +40.6%. Chip damage scales the same way.")]
        [Range(0f, 1f)] public float stackFalloff = 0.4f;

        [Header("Return")]
        [Tooltip("Off for the Rootkit's spawn-zone Spyware: its carriers' deaths return nothing (no cooldown cut, no chain window, no Speed Sync).")]
        public bool returnsToSource = true;

        /// <summary>1 + f + f² + ... for <paramref name="stacks"/> terms: how many "Spyware's worth" n stacks add up to.</summary>
        public float StackFactor(int stacks)
        {
            float factor = 0f, term = 1f;
            for (int i = 0; i < Mathf.Max(1, stacks); i++) { factor += term; term *= stackFalloff; }
            return factor;
        }

        public override IStatusEffect CreateRuntime() => new SpywareMarkStatus(this);
    }

    /// <summary>
    /// Public (not nested) so <see cref="CBuilding.Enemies.EnemyRegistry"/> and hero runtimes
    /// can query/filter for it by type via StatusEffectController.GetActiveEffectOfType&lt;T&gt;.
    /// </summary>
    public class SpywareMarkStatus : GenericStatusEffect
    {
        /// <summary>(source who applied the mark, the enemy that died while marked). Server-only.</summary>
        public static event Action<GameObject, GameObject> OnMarkedTargetDied;

        private readonly SpywareMarkEffectSO _spyware;
        private BaseEnemy _markedEnemy;
        private GameObject _markSource;
        private int _stacks = 1;

        public int Stacks => _stacks;

        public SpywareMarkStatus(SpywareMarkEffectSO data) : base(data) { _spyware = data; }

        public override void OnApply(StatusEffectContext context)
        {
            base.OnApply(context);

            _markSource = context.Source;
            if (context.Target.TryGetComponent(out _markedEnemy))
            {
                _markedEnemy.OnDied += HandleMarkedTargetDied;
            }
        }

        public override void OnStacksChanged(StatusEffectContext context, int stacks)
        {
            base.OnStacksChanged(context, stacks);
            _stacks = Mathf.Max(1, stacks);
        }

        public override void OnTick(StatusEffectContext context, float deltaTime)
        {
            if (Data.damagePerTick <= 0f) return;
            if (!context.Target.TryGetComponent<IDamageable>(out var damageable)) return;

            damageable.TakeDamage(new DamageInfo(
                Data.damagePerTick * _spyware.StackFactor(_stacks), context.Target.transform.position,
                Vector3.zero, 0f, _markSource, DamageFlags.DoT));
        }

        public override float Modify(in DamageInfo info, float currentAmount)
        {
            if (info.IsHealing) return base.Modify(in info, currentAmount);
            float bonus = Data.incomingDamageMultiplier - 1f;
            return currentAmount * (1f + bonus * _spyware.StackFactor(_stacks));
        }

        public override void OnExpire(StatusEffectContext context)
        {
            base.OnExpire(context);
            Unsubscribe();
        }

        private void HandleMarkedTargetDied(BaseEnemy enemy)
        {
            if (_spyware.returnsToSource)
                OnMarkedTargetDied?.Invoke(_markSource, enemy.gameObject); // once, whatever the stack count
            Unsubscribe();
        }

        private void Unsubscribe()
        {
            if (_markedEnemy != null) _markedEnemy.OnDied -= HandleMarkedTargetDied;
            _markedEnemy = null;
        }
    }
}
