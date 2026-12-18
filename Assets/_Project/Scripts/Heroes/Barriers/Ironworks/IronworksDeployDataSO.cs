using CBuilding.Abilities;
using CBuilding.Core;
using UnityEngine;

namespace CBuilding.Heroes.Ironworks
{
    /// <summary>
    /// Ironworks Skill 1 (Hex Barrier) and Skill 2 (Magnetic Pylon): tosses the deployment
    /// prefab to the aim point (clamped to castRange). GDD pickup: standing on your own
    /// deployment and pressing the skill again picks it up (works during cooldown) and
    /// refunds part of the cooldown. A normal recast replaces the old deployment.
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Abilities/Heroes/Ironworks/Deploy", fileName = "Ability_Ironworks_Deploy")]
    public class IronworksDeployDataSO : AbilityDataSO
    {
        [Header("Deployment")]
        public IronworksDeployment prefab;
        [Min(0f)] public float castRange = 7f;

        [Header("Pickup")]
        [Min(0.1f)] public float pickupRadius = 1.5f;
        [Tooltip("Fraction of this skill's cooldown refunded on pickup (GDD: 'part of').")]
        [Range(0f, 1f)] public float pickupRefundFraction = 0.5f;

        public override AbilityRuntime CreateRuntime() => new Runtime();

        protected override void OnValidate()
        {
            base.OnValidate();
            mode = AbilityMode.Instant;
        }

        private class Runtime : AbilityRuntime
        {
            private IronworksKit _kit;

            protected override void OnInitialize()
            {
                _kit = Controller.GetComponent<IronworksKit>();
                if (_kit == null) Debug.LogError("[IronworksDeploy] Needs IronworksKit on the hero.", Controller);
            }

            public override bool CanActivate() =>
                _kit != null && ((IronworksDeployDataSO)Data).prefab != null && !_kit.SkillsDisabled;

            public override bool TryRecast()
            {
                var data = (IronworksDeployDataSO)Data;
                IronworksDeployment own = _kit != null ? _kit.GetDeployment(Slot) : null;
                if (own == null) return false;

                Vector3 d = own.transform.position - Controller.transform.position;
                d.y = 0f;
                if (d.sqrMagnitude > data.pickupRadius * data.pickupRadius) return false;

                own.ServerPickUp();
                Controller.Cooldowns.Refund(Slot, data.cooldown * data.pickupRefundFraction);
                CombatLogManager.LogAction(_kit.Hero.DisplayName, "picked up", data.displayName, own.transform.position);
                return true;
            }

            public override void Execute()
            {
                var data = (IronworksDeployDataSO)Data;
                Vector3 origin = Controller.transform.position;
                Vector3 toAim = Controller.CurrentAimPoint - origin;
                toAim.y = 0f;
                Vector3 pos = origin + Vector3.ClampMagnitude(toAim, data.castRange);

                IronworksDeployment instance = Object.Instantiate(data.prefab, pos, Quaternion.identity);
                instance.ServerInit(_kit, Slot); // BEFORE Spawn: OnNetworkSpawn registers with the kit
                instance.NetworkObject.Spawn(true);
            }
        }
    }
}
