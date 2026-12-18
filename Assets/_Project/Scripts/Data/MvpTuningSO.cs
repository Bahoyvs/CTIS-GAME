using UnityEngine;

namespace CBuilding.Data
{
    /// <summary>
    /// The single MVP tuning table (08-mvp-scope.md). GDD TBDs live here as provisional
    /// values so they can change after playtests without code edits.
    /// </summary>
    [CreateAssetMenu(fileName = "MvpTuning", menuName = "C-Building/Data/MVP Tuning")]
    public class MvpTuningSO : ScriptableObject
    {
        [Header("Stun Safety Rule")]
        [Tooltip("Accumulated Stun (s) inside the window that triggers break-free.")]
        [Min(0f)] public float StunSafetyThreshold = 4f;
        [Tooltip("Rolling window (s) in which Stun is accumulated.")]
        [Min(0f)] public float StunSafetyWindow = 6f;
        [Tooltip("Stun immunity (s) granted after breaking free.")]
        [Min(0f)] public float StunSafetyImmunity = 2f;

        [Header("Boss Stagger")]
        [Tooltip("Stun immunity (s) when the Stage Boss's Stagger bar is full.")]
        [Min(0f)] public float BossStaggerImmunity = 6f;

        [Header("Player-count scaling (all enemies, incl. Stage Boss)")]
        [Tooltip("Player count at or below which the multipliers below apply.")]
        [Min(1)] public int ReducedScalingPlayerCount = 3;
        [Min(0f)] public float ReducedEnemyHpMultiplier = 0.8f;
        [Min(0f)] public float ReducedEnemyDamageMultiplier = 0.8f;

        [Header("Revive")]
        [Tooltip("Provisional (GDD: TBD). Pixel Point cost of a hero's first revive each Stage.")]
        [Min(0)] public int ReviveBaseCost = 30;
        [Tooltip("Each revive multiplies that hero's next revive cost by this.")]
        [Min(1f)] public float ReviveCostMultiplier = 2f;
        [Min(0f)] public float ReviveHoldSeconds = 3f;

        [Header("Per-floor risk/reward (Basement & Floor 2)")]
        [Tooltip("Pixel Point drop multiplier on Basement and Floor 2. Ground and Floor 1 are 1.")]
        [Min(0f)] public float HardFloorPixelPointMultiplier = 1.5f;

        [Header("Boss summon")]
        [Min(0f)] public float BossSummonCountdown = 5f;

        [Header("Horde phases (seconds since run start)")]
        [Tooltip("Early → Mid at this time.")]
        [Min(0f)] public float MidPhaseStart = 240f;
        [Tooltip("Mid → Late at this time.")]
        [Min(0f)] public float LatePhaseStart = 480f;
    }
}
