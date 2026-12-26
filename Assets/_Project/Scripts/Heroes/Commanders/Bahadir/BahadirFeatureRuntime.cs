using System.Collections;
using CBuilding.Abilities;
using CBuilding.StatusEffects;
using UnityEngine;

namespace CBuilding.Heroes.Bahadir
{
    /// <summary>
    /// Logic half of <see cref="BahadirFeatureDataSO"/>. Casts the self-buff once, then re-fires
    /// the pass-through-stun delivery at Bahadır's position on a throttled tick for as long as
    /// he stays stealthed (capped at passThroughMaxDuration). Server-side, like every runtime.
    /// </summary>
    public class BahadirFeatureRuntime : AbilityRuntime
    {
        private Coroutine _tickRoutine;

        public override void Execute()
        {
            var data = (BahadirFeatureDataSO)Data;
            data.buffAbility?.ExecuteDelivery(Controller, Controller.transform.position);

            if (data.passThroughStunAbility == null) return;

            // A new Roll (e.g. Root Access's shorter Roll cooldown) restarts the window.
            if (_tickRoutine != null) Controller.StopCoroutine(_tickRoutine);
            _tickRoutine = Controller.StartCoroutine(PassThroughRoutine(data));
        }

        private IEnumerator PassThroughRoutine(BahadirFeatureDataSO data)
        {
            Controller.TryGetComponent(out StatusEffectController status);
            float endTime = Time.time + data.passThroughMaxDuration;
            var wait = new WaitForSeconds(data.passThroughTickInterval);

            // Pulse immediately: anything already inside the radius the instant Stealth turns on
            // must not wait a full tick. The first pulse fires before the Stealth check because
            // the buff's flags may only settle on the next status tick.
            data.passThroughStunAbility.ExecuteDelivery(Controller, Controller.transform.position);

            while (Time.time < endTime)
            {
                yield return wait;
                if (status != null && !status.IsStealthed) break; // stealth broken or expired
                data.passThroughStunAbility.ExecuteDelivery(Controller, Controller.transform.position);
            }

            _tickRoutine = null;
        }
    }
}
