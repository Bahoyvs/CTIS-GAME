using CBuilding.Abilities;
using CBuilding.Abilities.Delivery;
using UnityEngine;

namespace CBuilding.Heroes.Bahadir
{
    /// <summary>Logic half of <see cref="BahadirSkill1DataSO"/>. See that class for the design note.</summary>
    public class BahadirSkill1Runtime : AbilityRuntime
    {
        private int _currentForm; // 0 = Form0 ("0"), 1 = Form1 ("1")

        // Form 0 ride: until _rideWindowEnd a second press rides the 0 to _rideDestination.
        private float _rideWindowEnd = -1f;
        private Vector3 _rideDestination;
        private float _zeroSpeed;

        /// <summary>
        /// Double-press during Form 0: the controller asks this before the cooldown check, so
        /// the second press works although Skill 1 is cooling down.
        /// </summary>
        public override bool TryRecast()
        {
            if (Time.time > _rideWindowEnd) return false;
            _rideWindowEnd = -1f;
            if (Controller.TryGetComponent(out BahadirZeroRide ride)) ride.ServerRide(_rideDestination, _zeroSpeed);
            return true;
        }

        /// <summary>Fires the current form, then flips to the other one for next time.</summary>
        public override void Execute()
        {
            FireCurrentForm((BahadirSkill1DataSO)Data);
            _currentForm = 1 - _currentForm;
            Controller.ServerSetSlotVariant(Slot, _currentForm); // HUD shows the form the next press fires
        }

        private void FireCurrentForm(BahadirSkill1DataSO data)
        {
            if (_currentForm == 0)
            {
                data.form0Ability?.ExecuteDelivery(Controller, Controller.CurrentAimPoint);
                OpenRideWindow(data);
                return;
            }

            // The Spyware chain lives in Form 1's own effect list (SpywareChainStabEffectSO),
            // so it only fires when the "1" actually stabs a Spyware carrier.
            data.form1Ability?.ExecuteDelivery(Controller, Controller.CurrentAimPoint);
        }

        /// <summary>Where the 0 will stop (its full range; walls stop his ride the same way) and when.</summary>
        private void OpenRideWindow(BahadirSkill1DataSO data)
        {
            if (data.form0Ability == null || data.form0Ability.delivery is not ProjectileDeliverySO zero) return;

            Vector3 origin = Controller.transform.position;
            Vector3 dir = Controller.CurrentAimPoint - origin;
            dir.y = 0f;
            dir = dir.sqrMagnitude > 0.01f ? dir.normalized : Controller.transform.forward;

            _rideDestination = origin + dir * (zero.maxRange + 0.6f); // it spawns 0.6 in front of him
            _zeroSpeed = zero.speed;
            _rideWindowEnd = Time.time + zero.maxRange / zero.speed + data.rideRecastGrace;
        }
    }
}
