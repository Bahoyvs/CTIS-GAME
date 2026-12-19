using System;
using CBuilding.Abilities.Delivery;
using UnityEngine;

namespace CBuilding.Heroes
{
    /// <summary>
    /// One step of a Primary Attack combo loop: what it hits with, and an optional
    /// short self-move (Duelist's Advance micro-dash / micro-backstep).
    /// </summary>
    [Serializable]
    public class ComboStep
    {
        [Tooltip("Delivery + effects of this hit (e.g. Arc right swing, Line punch).")]
        public ComposedAbilitySO ability;
        [Tooltip("Self-move along the aim direction when this step fires. + = forward (micro-dash), - = backward (micro-backstep), 0 = none.")]
        public float lungeDistance = 0f;
        [Min(0.01f)] public float lungeDuration = 0.12f;
    }

    /// <summary>
    /// A combo Primary Attack archetype for one Stage (Trinity Brawler, Duelist's Advance).
    /// Shared data: every hero with this archetype points at the same asset, one asset per
    /// Section tier (…_Sec1 / _Sec2 / _Sec3), consumed by ComboBasicAttackBehaviour.
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Abilities/Combo Primary Attack", fileName = "Combo_PrimaryAttack")]
    public class ComboAttackSO : ScriptableObject
    {
        public string displayName;
        [Tooltip("Fired in order, one per Primary Attack; loops back to the first.")]
        public ComboStep[] steps = Array.Empty<ComboStep>();
        [Tooltip("The combo restarts at step 1 if no Primary Attack lands within this many seconds.")]
        [Min(0.1f)] public float comboResetSeconds = 1.2f;
        [Tooltip("Seconds between combo hits: the archetype's default attack speed. A hero overrides it only by setting HeroStatsData.AttackCooldown > 0.")]
        [Min(0f)] public float attackInterval = 0.5f;
    }
}
