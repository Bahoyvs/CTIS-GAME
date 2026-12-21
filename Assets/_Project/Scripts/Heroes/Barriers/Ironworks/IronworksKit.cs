using System.Collections.Generic;
using CBuilding.Abilities;
using CBuilding.Core;
using CBuilding.Data;
using CBuilding.Enemies;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.Heroes.Ironworks
{
    /// <summary>
    /// Ironworks' server-side hub (GDD 03-3 Ironworks). Owns everything that is not a
    /// button press:
    ///  - Feature (Aegis Feedback): successful Blocks grant a small Shield.
    ///  - Passive (Adaptive Shield Systems): Shield every 6 s (3 s in Overdrive); damage a
    ///    Shield absorbs emits a heal wave of 10% (25%) of it to him and nearby allies.
    ///    Tracks active deployments (Skill 1/2) for pickups and the beam Primary Attack.
    ///  - Ultimate (Overdrive Overlord) state: speed, Taunt pulses, mini-barriers, cheat death.
    /// Slot assets: Feature = BarrierBlockDataSO, Skill1/2 = IronworksDeployDataSO,
    /// Ultimate = IronworksUltimateDataSO.
    /// </summary>
    [RequireComponent(typeof(AbilityController))]
    public class IronworksKit : NetworkBehaviour, IDamageModifier
    {
        [Header("Feature — Aegis Feedback")]
        [Min(0f)] public float blockShieldAmount = 30f;
        [Tooltip("0 = until broken.")]
        [Min(0f)] public float blockShieldDuration = 4f;

        [Header("Passive — Adaptive Shield Systems")]
        [Min(0.1f)] public float passiveShieldInterval = 6f;
        [Min(0f)] public float passiveShieldAmount = 40f;
        [Tooltip("0 = until broken. Default = interval, so idle shields don't pile up forever.")]
        [Min(0f)] public float passiveShieldDuration = 6f;
        [Range(0f, 1f)] public float absorbHealFraction = 0.10f;
        [Min(0f)] public float healWaveRadius = 5f;

        [Header("Targeting")]
        [Tooltip("Enemy layer — Taunt pulses and the pylon's tether slow look here.")]
        public LayerMask enemyLayers;

        /// <summary>Server-only, cosmetic: (caster, healed amount) when an absorbed hit sends out the heal wave.</summary>
        public static event System.Action<GameObject, float> OnHealWave;
        /// <summary>Server-only, cosmetic: (caster, ally) for every other hero the wave healed.</summary>
        public static event System.Action<GameObject, BaseHero> OnAllyHealed;

        /// <summary>Server-only, cosmetic: the hero entered Overdrive.</summary>
        public static event System.Action<GameObject> OnOverdriveBegan;
        /// <summary>Server-only, cosmetic: Overdrive ended (time ran out or he died).</summary>
        public static event System.Action<GameObject> OnOverdriveEnded;
        /// <summary>Server-only, cosmetic: (caster, taunted enemies, taunt duration, radius) for each Taunt pulse.</summary>
        public static event System.Action<GameObject, IReadOnlyList<GameObject>, float, float> OnTaunt;
        /// <summary>Server-only, cosmetic: Overdrive's cheat death fired.</summary>
        public static event System.Action<GameObject> OnCheatDeath;

        private static readonly Collider[] Buffer = new Collider[64];
        private readonly List<GameObject> _tauntedBuffer = new();

        private BaseHero _hero;
        private readonly Dictionary<AbilitySlot, IronworksDeployment> _deployments = new();
        private float _shieldTimer;

        // Overdrive
        private IronworksUltimateDataSO _overdrive;
        private float _overdriveEnd;
        private float _nextTaunt;
        private Vector3 _lastMiniBarrierPos;
        private bool _cheatDeathUsed;

        public bool InOverdrive => _overdrive != null;
        public bool SkillsDisabled => InOverdrive && _overdrive.disableSkillsDuringOverdrive;
        public bool HasActiveDeployment => _deployments.Count > 0;
        public BaseHero Hero => _hero;

        private void Awake() => _hero = GetComponent<BaseHero>();

        public override void OnNetworkSpawn()
        {
            if (!IsServer) { enabled = false; return; }

            _shieldTimer = passiveShieldInterval;
            _hero.OnShieldAbsorbed += HandleShieldAbsorbed;
            BarrierBlockDataSO.OnBlocked += HandleBlocked;
            GetComponent<DamageModifierPipeline>()?.Register(this);
        }

        public override void OnNetworkDespawn()
        {
            if (!IsServer) return;
            _hero.OnShieldAbsorbed -= HandleShieldAbsorbed;
            BarrierBlockDataSO.OnBlocked -= HandleBlocked;
            GetComponent<DamageModifierPipeline>()?.Unregister(this);
            foreach (var d in new List<IronworksDeployment>(_deployments.Values)) d.ServerDestroy();
        }

        private void Update()
        {
            if (!_hero.IsAlive) { if (InOverdrive) EndOverdrive(); return; }

            _shieldTimer -= Time.deltaTime;
            if (_shieldTimer <= 0f)
            {
                _shieldTimer = InOverdrive ? _overdrive.passiveShieldInterval : passiveShieldInterval;
                _hero.ServerAddShield(passiveShieldAmount, passiveShieldDuration);
            }

            if (InOverdrive) TickOverdrive();
        }

        // ---------------------------------------------------------------- Feature / Passive

        private void HandleBlocked(BaseHero blocker, DamageInfo info, float amount)
        {
            if (blocker == _hero) _hero.ServerAddShield(blockShieldAmount, blockShieldDuration);
        }

        private void HandleShieldAbsorbed(float absorbed)
        {
            float fraction = InOverdrive ? _overdrive.absorbHealFraction : absorbHealFraction;
            float heal = absorbed * fraction;
            if (heal <= 0f) return;

            OnHealWave?.Invoke(gameObject, heal);
            float rSqr = healWaveRadius * healWaveRadius;
            foreach (BaseHero ally in TeamRoster.GetAllHeroes())
            {
                if ((ally.transform.position - transform.position).sqrMagnitude > rSqr) continue;
                ally.ServerHeal(heal);
                if (ally != _hero) OnAllyHealed?.Invoke(gameObject, ally);
            }
        }

        // ---------------------------------------------------------------- Deployments

        public IronworksDeployment GetDeployment(AbilitySlot slot) =>
            _deployments.TryGetValue(slot, out var d) && d != null ? d : null;

        /// <summary>One deployment per skill: a fresh cast replaces the old one.</summary>
        public void ServerRegisterDeployment(AbilitySlot slot, IronworksDeployment deployment)
        {
            var old = GetDeployment(slot);
            _deployments[slot] = deployment;
            if (old != null && old != deployment) old.ServerDestroy();
        }

        public void ServerUnregisterDeployment(IronworksDeployment deployment)
        {
            if (_deployments.TryGetValue(deployment.Slot, out var d) && d == deployment)
                _deployments.Remove(deployment.Slot);
        }

        // ---------------------------------------------------------------- Ultimate — Overdrive Overlord

        public void ServerBeginOverdrive(IronworksUltimateDataSO data)
        {
            _overdrive = data;
            _overdriveEnd = Time.time + data.duration;
            _nextTaunt = Time.time; // first Taunt on activation
            _lastMiniBarrierPos = transform.position;
            _cheatDeathUsed = false;
            _shieldTimer = Mathf.Min(_shieldTimer, data.passiveShieldInterval);
            _hero.ServerApplySpeedBuff(data.moveSpeedMultiplier, data.duration);
            CombatLogManager.LogAction(_hero.DisplayName, "entered", "Overdrive", transform.position);
            OnOverdriveBegan?.Invoke(gameObject);
        }

        private void TickOverdrive()
        {
            if (Time.time >= _overdriveEnd) { EndOverdrive(); return; }

            if (Time.time >= _nextTaunt)
            {
                _nextTaunt = Time.time + _overdrive.tauntInterval;
                int n = Physics.OverlapSphereNonAlloc(transform.position, _overdrive.tauntRadius, Buffer,
                    enemyLayers, QueryTriggerInteraction.Collide);
                _tauntedBuffer.Clear();
                for (int i = 0; i < n; i++)
                {
                    var enemy = Buffer[i].GetComponentInParent<BaseEnemy>();
                    if (enemy == null) continue;
                    enemy.ServerTaunt(_hero, _overdrive.tauntDuration);
                    if (!_tauntedBuffer.Contains(enemy.gameObject)) _tauntedBuffer.Add(enemy.gameObject);
                }
                OnTaunt?.Invoke(gameObject, _tauntedBuffer, _overdrive.tauntDuration, _overdrive.tauntRadius);
            }

            // Mini-barriers left behind while he runs (movement is owner-side; the server
            // sees it through the replicated transform).
            if (_overdrive.miniBarrierPrefab != null &&
                (transform.position - _lastMiniBarrierPos).sqrMagnitude >= _overdrive.miniBarrierSpacing * _overdrive.miniBarrierSpacing)
            {
                var mini = Instantiate(_overdrive.miniBarrierPrefab, _lastMiniBarrierPos, Quaternion.identity);
                mini.ServerSetLifetime(_overdrive.miniBarrierLifetime);
                mini.NetworkObject.Spawn(true);
                _lastMiniBarrierPos = transform.position;
            }
        }

        private void EndOverdrive()
        {
            bool wasOn = _overdrive != null;
            _overdrive = null;
            if (wasOn) OnOverdriveEnded?.Invoke(gameObject);
            _shieldTimer = Mathf.Min(_shieldTimer, passiveShieldInterval);
        }

        // Cheat death: runs last (after Block), before armor and Shield in BaseHero.TakeDamage.
        public int Priority => 400;

        public float Modify(in DamageInfo info, float currentAmount)
        {
            if (!InOverdrive || _cheatDeathUsed || info.IsHealing) return currentAmount;

            // Damage that would reach HP after armor + Shield.
            float armor = _hero.Stats.GetStat(StatType.Armor);
            float toHp = currentAmount - armor - _hero.CurrentShield;
            if (toHp < _hero.CurrentHealth) return currentAmount;

            _cheatDeathUsed = true;
            OnCheatDeath?.Invoke(gameObject);
            float maxHp = _hero.Stats.GetStat(StatType.MaxHealth);
            // Leave exactly 1 HP, then grant the big Shield (after this hit lands).
            float allowed = Mathf.Max(0f, _hero.CurrentHealth - 1f + armor + _hero.CurrentShield);
            StartCoroutine(GrantCheatDeathShieldNextFrame(maxHp * _overdrive.cheatDeathShieldFraction));
            CombatLogManager.LogAction(_hero.DisplayName, "cheated", "death (Overdrive)", transform.position);
            return allowed;
        }

        // Granted after the lethal hit resolved, so that hit can't eat the new Shield.
        private System.Collections.IEnumerator GrantCheatDeathShieldNextFrame(float amount)
        {
            yield return null;
            _hero.ServerAddShield(amount);
        }
    }
}
