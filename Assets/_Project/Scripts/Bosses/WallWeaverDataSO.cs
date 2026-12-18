using System;
using UnityEngine;
using CBuilding.StatusEffects;

namespace CBuilding.Bosses
{
    /// <summary>
    /// Wall Weaver ability tuning (01-stage-regular.md). Values are provisional (GDD TBD) and
    /// live here so playtests change data, not code. Base HP/speed/basic-attack damage and
    /// cooldown come from the boss's EnemyData.
    /// </summary>
    [CreateAssetMenu(fileName = "WallWeaverData", menuName = "C-Building/Data/Bosses/Wall Weaver")]
    public class WallWeaverDataSO : ScriptableObject
    {
        [Serializable]
        public class Timing
        {
            [Min(0f)] public float Cooldown = 15f;
            [Tooltip("Telegraph / channel time before the effect lands.")]
            [Min(0f)] public float Windup = 1f;
        }

        [Header("Ability rotation")]
        [Tooltip("Seconds after spawn before the first ability.")]
        [Min(0f)] public float FirstAbilityDelay = 4f;
        [Tooltip("Minimum seconds between two abilities (Basic Attacks keep going in between).")]
        [Min(0f)] public float AbilityGap = 3f;

        [Header("Basic Attack — Tectonic Slam (damage/cooldown: EnemyData)")]
        [Min(0.5f)] public float SlamRadius = 3.5f;
        public EffectDataSO SlamMicroStun;

        [Header("Seismic Expanse")]
        public Timing Seismic = new() { Cooldown = 14f, Windup = 1.2f };
        [Min(0f)] public float SeismicDamage = 30f;
        [Min(1f)] public float SeismicSpeed = 14f;
        [Tooltip("Reaches the arena boundary: set to the Roof arena's size.")]
        [Min(1f)] public float SeismicRange = 40f;
        public EffectDataSO SeismicStun;

        [Header("Concentric Spikes")]
        public Timing Spikes = new() { Cooldown = 18f, Windup = 1f };
        [Min(1)] public int SpikeCasts = 3;
        [Min(0f)] public float SpikeCastInterval = 0.7f;
        [Min(0.1f)] public float SpikeCenterRadius = 1.5f;
        [Min(0f)] public float SpikeCenterDamage = 60f;
        public EffectDataSO SpikeStun;
        [Tooltip("Width of each of the 4 rings around the center spike.")]
        [Min(0.1f)] public float SpikeRingWidth = 1.2f;
        [Min(0f)] public float SpikeRingInterval = 0.15f;
        [Min(0f)] public float SpikeLingerDuration = 4f;
        [Min(0.1f)] public float SpikeLingerTick = 0.5f;
        [Tooltip("Damage per tick standing on the field: [center, ring 1..4]. Higher toward the center.")]
        public float[] SpikeLingerDamage = { 12f, 9f, 6f, 4f, 2f };
        [Tooltip("Slow per band: [center, ring 1..4]. Heavier toward the center (Refresh stacking).")]
        public EffectDataSO[] SpikeLingerSlow = new EffectDataSO[5];

        [Header("Focal Fire")]
        public Timing Focal = new() { Cooldown = 16f, Windup = 0.8f };
        [Min(1)] public int FocalLines = 4;
        [Min(0.1f)] public float FocalLineSpacing = 0.8f;
        [Min(0.5f)] public float FocalSpeed = 6f;
        [Min(1f)] public float FocalRange = 25f;
        [Min(0f)] public float FocalDamage = 10f;
        [Tooltip("Must outlast the rock volley; removed after the 3rd rock.")]
        public EffectDataSO FocalStun;
        [Min(1)] public int RockCount = 3;
        [Min(0f)] public float RockInterval = 0.5f;
        [Min(1f)] public float RockSpeed = 18f;
        [Min(0.1f)] public float RockRadius = 2.5f;
        [Min(0f)] public float RockDamage = 70f;

        [Header("Monolith Conjure")]
        public Timing Monolith = new() { Cooldown = 22f, Windup = 1.2f };
        [Min(1)] public int WallCount = 3;
        public Vector3 WallSize = new(6f, 3f, 1f);
        [Min(0.5f)] public float WallDuration = 10f;
        [Tooltip("Distance from a lone hero for walls that can't go between two heroes.")]
        [Min(0.5f)] public float WallOffset = 3f;
        public GameObject WallPrefab;

        [Header("Demolition")]
        public Timing Demolition = new() { Cooldown = 8f, Windup = 0.8f };
        [Min(1f)] public float DashSpeed = 22f;
        [Min(0.1f)] public float DashPathRadius = 1.5f;
        [Min(0f)] public float DashPathDamage = 25f;
        [Min(0f)] public float DashPathKnockback = 3f;
        [Min(0.1f)] public float ShatterRadius = 4f;
        [Min(0f)] public float ShatterDamage = 90f;
        [Min(0f)] public float ShatterKnockback = 5f;

        [Header("Siphon Bulwark")]
        public Timing Bulwark = new() { Cooldown = 20f, Windup = 0.5f };
        [Tooltip("Exactly 4 s in the GDD.")]
        [Min(0.1f)] public float BulwarkDuration = 4f;
        [Min(1f)] public float BulwarkFp = 300f;
    }
}
