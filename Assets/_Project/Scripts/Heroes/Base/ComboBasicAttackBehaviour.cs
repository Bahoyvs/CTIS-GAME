using System;
using CBuilding.Abilities;
using CBuilding.Core;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.Heroes
{
    /// <summary>
    /// Data-driven combo Primary Attack (Trinity Brawler: right arc → left arc → heavy
    /// punch; Duelist's Advance: thrust + micro-dash → bash + micro-backstep). Each
    /// Primary Attack fires the next step of the active ComboAttackSO; the loop restarts
    /// at step 1 after the last step or after the asset's comboResetSeconds without an attack.
    ///
    /// Stage upgrades: like ComposedBasicAttackBehaviour, one asset per Section; a null
    /// Section 2/3 asset falls back to the previous Section's.
    ///
    /// Hits resolve on the SERVER at the hero's current position (lunge steps use a
    /// delivery long enough to cover the dash path); the self-move is sent to the OWNER,
    /// which moves the hero locally (owner-authoritative movement, like Roll).
    ///
    /// PREFAB: hero root, next to HeroController + AbilityController (+ NetworkObject).
    /// </summary>
    public class ComboBasicAttackBehaviour : NetworkBehaviour, IBasicAttackBehaviour
    {
        [Header("Per-Section combo (Stage 1 = Section 1)")]
        [SerializeField] private ComboAttackSO section1Combo;
        [Tooltip("null = falls back to Section 1's asset.")]
        [SerializeField] private ComboAttackSO section2Combo;
        [Tooltip("null = falls back to Section 2's (then Section 1's) asset.")]
        [SerializeField] private ComboAttackSO section3Combo;

        private ComboAttackSO _active;
        private AbilityController _abilities;
        private HeroController _hero;
        private int _nextStep;                                   // SERVER
        private float _lastAttackTime = float.NegativeInfinity;  // SERVER

        /// <summary>SERVER: index (0-based) of the step that fires next — for HUD/animation hooks.</summary>
        public int NextStepIndex => _nextStep;

        /// <summary>SERVER: fired after a step fires (step index, aim direction).</summary>
        public event Action<int, Vector3> OnStepFired;

        private void Awake()
        {
            _abilities = GetComponent<AbilityController>();
            _hero = GetComponent<HeroController>();
            if (_abilities == null)
                Debug.LogError("[ComboBasicAttackBehaviour] Requires an AbilityController sibling (delivery cast context).", this);
        }

        private void OnEnable()
        {
            _active = ResolveForSection(SectionManager.CurrentSection);
            SectionManager.OnSectionChanged += HandleSectionChanged;
        }

        private void OnDisable() => SectionManager.OnSectionChanged -= HandleSectionChanged;

        private void HandleSectionChanged(int sectionIndex)
        {
            _active = ResolveForSection(sectionIndex);
            _nextStep = 0;
        }

        private ComboAttackSO ResolveForSection(int sectionIndex) => sectionIndex switch
        {
            2 => section2Combo != null ? section2Combo : section1Combo,
            3 => section3Combo != null ? section3Combo : (section2Combo != null ? section2Combo : section1Combo),
            _ => section1Combo
        };

        public float DefaultAttackInterval
        {
            get
            {
                ComboAttackSO c = _active != null ? _active : ResolveForSection(SectionManager.CurrentSection);
                return c != null ? c.attackInterval : 0f;
            }
        }

        /// <summary>SERVER-only (HeroController's validated attack path).</summary>
        public void Fire(HeroController hero, Vector3 aimPoint)
        {
            if (_abilities == null || _active == null || _active.steps == null || _active.steps.Length == 0) return;

            if (Time.time - _lastAttackTime > _active.comboResetSeconds) _nextStep = 0;
            _lastAttackTime = Time.time;

            int index = Mathf.Clamp(_nextStep, 0, _active.steps.Length - 1);
            ComboStep step = _active.steps[index];
            _nextStep = (index + 1) % _active.steps.Length;

            Vector3 dir = aimPoint - hero.transform.position;
            dir.y = 0f;
            dir = dir.sqrMagnitude > 0.01f ? dir.normalized : hero.transform.forward;

            if (step?.ability != null) step.ability.ExecuteDelivery(_abilities, aimPoint);

            if (step != null && !Mathf.Approximately(step.lungeDistance, 0f))
            {
                var toOwner = new ClientRpcParams
                {
                    Send = new ClientRpcSendParams { TargetClientIds = new[] { OwnerClientId } }
                };
                LungeClientRpc(dir * Mathf.Sign(step.lungeDistance), Mathf.Abs(step.lungeDistance),
                    step.lungeDuration, toOwner);
            }

            OnStepFired?.Invoke(index, dir);
        }

        [ClientRpc]
        private void LungeClientRpc(Vector3 direction, float distance, float duration, ClientRpcParams rpcParams = default)
        {
            if (_hero != null) _hero.StartAttackLunge(direction, distance, duration);
        }
    }
}
