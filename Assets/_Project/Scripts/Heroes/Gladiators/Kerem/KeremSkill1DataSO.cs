using CBuilding.Abilities;
using CBuilding.Abilities.Delivery;
using UnityEngine;

namespace CBuilding.Heroes
{
    /// <summary>
    /// Kerem Skill 1 — Arcane. Up to 6 charges with an internal cooldown between casts.
    /// Fires a volatile orb (a piercing Projectile ComposedAbilitySO whose effects include
    /// KeremMicroExplosionEffectSO) that pierces every enemy in a line until max range.
    /// The charge clock is the AbilityController's; this runtime only adds the 1.5 s gate.
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Abilities/Heroes/Kerem/Skill1", fileName = "Ability_Kerem_Skill1")]
    public class KeremSkill1DataSO : AbilityDataSO
    {
        [Tooltip("CA_Kerem_S1_Orb — Projectile (pierceCount 99) + Damage + Micro Explosion.")]
        public ComposedAbilitySO orbAbility;
        [Tooltip("GDD: 1.5 s internal cooldown between consecutive casts.")]
        [Min(0f)] public float internalCooldown = 1.5f;

        public override AbilityRuntime CreateRuntime() => new Runtime();

        protected override void OnValidate()
        {
            base.OnValidate();
            mode = AbilityMode.ChargeBased;
        }

        private class Runtime : AbilityRuntime
        {
            private float _nextCastTime;

            public override bool CanActivate() => Time.time >= _nextCastTime;

            public override void Execute()
            {
                var data = (KeremSkill1DataSO)Data;
                _nextCastTime = Time.time + data.internalCooldown;
                if (data.orbAbility != null) data.orbAbility.ExecuteDelivery(Controller, Controller.CurrentAimPoint);
            }
        }
    }
}
