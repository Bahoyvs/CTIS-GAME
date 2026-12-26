using CBuilding.Core;
using UnityEngine;

namespace CBuilding.StatusEffects
{
    /// <summary>
    /// GDD Crush: "A Stun that also applies a Slow when it ends." Set controlFlags = Stun and
    /// duration on this asset; <see cref="slowOnEnd"/> is the Slow that follows.
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Status Effects/Crush", fileName = "Effect_Crush")]
    public class CrushEffectSO : EffectDataSO
    {
        [Header("Crush")]
        [Tooltip("Applied to the same target when the Stun ends.")]
        public EffectDataSO slowOnEnd;

        public override IStatusEffect CreateRuntime() => new CrushStatus(this);

        private class CrushStatus : GenericStatusEffect
        {
            private readonly CrushEffectSO _data;
            private GameObject _source;

            public CrushStatus(CrushEffectSO data) : base(data) => _data = data;

            public override void OnApply(StatusEffectContext context)
            {
                base.OnApply(context);
                _source = context.Source;
            }

            public override void OnExpire(StatusEffectContext context)
            {
                base.OnExpire(context);
                // A dead target is being cleaned up (pooled enemies): no new effects on it.
                if (_data.slowOnEnd != null && context.Target.TryGetComponent(out IDamageable d) && d.IsAlive &&
                    context.Target.TryGetComponent(out StatusEffectController status))
                    status.ApplyEffect(_data.slowOnEnd, _source);
            }
        }
    }
}
