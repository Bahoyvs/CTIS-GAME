using UnityEngine;

namespace CBuilding.Data
{
    /// <summary>
    /// GDD Hero Types (03-hero-system.md) — drives HUD role color coding (GS-16).
    /// Values match the old Tank/DPS/Controller/Support ints so serialized assets keep their role.
    /// </summary>
    public enum HeroRole : byte
    {
        Barrier = 0,
        Gladiator = 1,
        Commander = 2,
        Guardian = 3
    }

    /// <summary>
    /// Base stat sheet for a hero. One asset per hero (Kerem.asset, etc.) — treat it like a
    /// read-only DB schema row. Runtime state (current HP, applied modifiers) never lives here;
    /// ScriptableObject assets persist edits made in Play Mode in the Editor, so mutating them
    /// at runtime is a classic Unity footgun.
    /// </summary>
    [CreateAssetMenu(fileName = "NewHeroStats", menuName = "C-Building/Data/Hero Stats")]
    public class HeroStatsData : ScriptableObject
    {
        [Header("Identity")]
        public string HeroName = "Unnamed Hero";
        [TextArea] public string Description;
        [Tooltip("GDD class — drives HUD class color coding (GS-16).")]
        public HeroRole Role = HeroRole.Gladiator;

        [Header("Presentation (Lobby & UI)")]
        [Tooltip("Portrait used in the lobby roster grid and top-bar slots.")]
        public Sprite Icon;
        [Tooltip("Small passive icon shown left of the ability bar (the Passive has no ability circle). " +
                 "Empty = no passive icon. Flashes when the hero's IPassiveProcSource reports a proc.")]
        public Sprite PassiveIcon;
        [Tooltip("Visual-only prefab shown at the lobby desks: SpriteRenderer/Animator only, " +
                 "NO NetworkObject, NO controllers. Falls back to a bare Icon sprite if empty.")]
        public GameObject LobbyAvatarPrefab;
        [Tooltip("The real networked hero prefab spawned in GameScene (must be a registered " +
                 "Network Prefab). Read by PlayerSpawner via LobbyNetworkManager.HeroSelections.")]
        public GameObject GameplayPrefab;

        [Header("Vitals")]
        [Min(1f)] public float MaxHealth = 100f;
        [Min(0f)] public float Armor = 0f;

        [Header("Movement")]
        [Min(0f)] public float MoveSpeed = 6f;
        [Min(0f)] public float RollSpeed = 14f;

        [Header("Basic Attack")]
        [Min(0f)] public float AttackDamage = 10f;
        [Tooltip("OVERRIDE only. 0 = use the Primary Attack's own attack speed (the archetype asset's attackInterval). " +
                 "Set > 0 only if this hero should attack at a different speed than its archetype.")]
        [Min(0f)] public float AttackCooldown = 0f;
        [Tooltip("Reach of the melee hitbox, in world units.")]
        [Min(0.1f)] public float AttackRange = 1.5f;
        [Min(0f)] public float KnockbackForce = 6f;

        /// <summary>Maps the enum to the authored field. Single source of truth for base values.</summary>
        public float GetBaseValue(StatType stat)
        {
            switch (stat)
            {
                case StatType.MaxHealth:      return MaxHealth;
                case StatType.MoveSpeed:      return MoveSpeed;
                case StatType.AttackDamage:   return AttackDamage;
                case StatType.AttackCooldown: return AttackCooldown;
                case StatType.AttackRange:    return AttackRange;
                case StatType.RollSpeed:      return RollSpeed;
                case StatType.Armor:          return Armor;
                default:
                    Debug.LogWarning($"[HeroStatsData] No base value defined for {stat} on {name}.");
                    return 0f;
            }
        }
    }
}
