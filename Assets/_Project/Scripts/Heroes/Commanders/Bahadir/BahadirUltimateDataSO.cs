using CBuilding.Abilities;
using CBuilding.StatusEffects;
using UnityEngine;

namespace CBuilding.Heroes.Bahadir
{
    /// <summary>
    /// Ultimate — Rootkit (GDD). Bahadır roots himself and hacks a target: the Stage Boss or the
    /// spawn zone under the cursor (with neither there, nothing happens and no cooldown is spent).
    /// The hack is a Channel: a Stun pauses it (it resumes after), his death cancels it, and while
    /// it runs he can't use other skills or his normal Primary Attack.
    ///   - Spawn zone: enemies emerging from it spawn carrying a Spyware that never returns to him.
    ///   - Stage Boss: Hacked — its next casts are cancelled, each one damaging it.
    /// Either way he then enters Root Access (BahadirRootAccess).
    /// </summary>
    [CreateAssetMenu(menuName = "CBuilding/Abilities/Heroes/Bahadir/Ultimate", fileName = "Ability_Bahadir_Ultimate")]
    public class BahadirUltimateDataSO : AbilityDataSO
    {
        [Header("Self root for the hack (removed when the hack ends)")]
        [Tooltip("Fx_Root_Self — give it a duration longer than any paused hack can last.")]
        public EffectDataSO selfRootEffect;

        [Header("Targeting (cursor)")]
        [Tooltip("A spawn zone this close to the cursor can be picked.")]
        [Min(0.1f)] public float spawnZoneCursorRadius = 2f;
        [Tooltip("The Stage Boss can be picked with the cursor this close to it (it's big).")]
        [Min(0.1f)] public float bossCursorRadius = 3.5f;
        [Tooltip("The target must be within this distance of Bahadır (TBD).")]
        [Min(1f)] public float maxHackRange = 14f;

        [Header("Spawn zone")]
        [Tooltip("Fx_Spyware_Hacked — Spyware that doesn't return to him and cuts no cooldowns.")]
        public EffectDataSO spawnZoneSpyware;
        [Tooltip("How long the zone keeps infecting what emerges from it (TBD).")]
        [Min(0f)] public float spawnHackWindowSeconds = 6f;

        [Header("Stage Boss")]
        [Tooltip("Fx_Hacked — shows Hacked on the boss while it lasts.")]
        public EffectDataSO bossHackedStatus;
        [Min(1)] public int bossCastsCancelled = 2;
        [Tooltip("How long Hacked waits for those casts (TBD).")]
        [Min(0.5f)] public float bossHackedSeconds = 12f;
        [Tooltip("Damage per cancelled cast, as a fraction of the boss's max HP (TBD).")]
        [Range(0f, 0.5f)] public float bossDamagePerCancel = 0.04f;

        [Header("Root Access")]
        [Min(0f)] public float rootAccessSeconds = 10f;

        public override AbilityRuntime CreateRuntime() => new BahadirUltimateRuntime();

        protected override void OnValidate()
        {
            base.OnValidate();
            mode = AbilityMode.Channel;
            stunPausesChannel = true;
            channelBlocksPrimaryAttack = true;
        }
    }
}
