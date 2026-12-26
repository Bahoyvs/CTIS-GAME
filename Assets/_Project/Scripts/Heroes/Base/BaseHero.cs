using System;
using System.Collections;
using Unity.Netcode;
using UnityEngine;
using CBuilding.Core;
using CBuilding.Data;

namespace CBuilding.Heroes
{
    /// <summary>
    /// Abstract base for all heroes — now a NetworkBehaviour.
    ///
    /// AUTHORITY MODEL:
    ///   - Health and speed multiplier are NetworkVariables: server-write, everyone-read.
    ///     Clients (including the owner) can only read; the ONLY way to change them is
    ///     server-side code (RPC handlers, AoE ticks, enemy AI). This is the "API validates,
    ///     client renders" contract from backend land.
    ///   - Movement stays owner-authoritative (see ClientNetworkTransform) for responsiveness.
    ///
    /// PREFAB SETUP: NetworkObject + ClientNetworkTransform + HeroStatController + concrete
    /// controller. Register the prefab in the NetworkManager's Network Prefabs list.
    /// </summary>
    [RequireComponent(typeof(HeroStatController))]
    public abstract class BaseHero : NetworkBehaviour, IDamageable
    {
        [Header("Base Hero")]
        [Tooltip("Layers this hero's attacks can hit (set to the Enemy layer).")]
        [SerializeField] protected LayerMask attackableLayers;

        // ------------------------------------------------------------ Replicated state
        // NetworkVariable = replicated column with an access policy. Delta-synced only when
        // the value actually changes — cheaper than any per-frame RPC for persistent state.
        private readonly NetworkVariable<float> _netHealth = new(
            0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        // Multiplier so buffs stack cleanly on top of the locally-computed MoveSpeed stat.
        private readonly NetworkVariable<float> _netSpeedMultiplier = new(
            1f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        // GDD Shield: temporary extra HP that absorbs damage before HP. Total replicated
        // for HUD; the individual grants (each with its own expiry) stay server-side.
        private readonly NetworkVariable<float> _netShield = new(
            0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        private readonly System.Collections.Generic.List<Vector2> _shieldGrants = new(); // x = amount, y = expiry time (∞ = no expiry)
        private Coroutine _shieldExpiryRoutine;

        // Ally revives taken this Stage (GDD 08 Death & Revive). Replicated so the reviver's owner knows the price.
        // shortcut: resets only on spawn; MVP has one Stage, reset it on Stage change once Stages 2+ exist.
        private readonly NetworkVariable<int> _netReviveCount = new(
            0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        // ------------------------------------------------------------ Events (fire on ALL peers)
        public event Action<float, float> OnHealthChanged; // (current, max) — drives HP bars.
        public event Action<BaseHero> OnDied;
        public event Action<DamageInfo> OnDamaged;         // Server-only (DamageInfo isn't replicated).
        public event Action<float> OnShieldChanged;        // All peers: current shield total.
        public event Action<float> OnShieldAbsorbed;       // Server-only: damage the shield just ate (Ironworks passive).

        /// <summary>Server-only: asked when a hit would kill this hero; true = survive it at 1 HP (Ironworks' Overdrive).</summary>
        public Func<bool> ServerCheatDeath { get; set; }

        // GS-16: spawn registry so HUD panels (local HUD, teammate panel) can discover
        // heroes event-driven on every peer — no scene scans, no polling.
        public static readonly System.Collections.Generic.List<BaseHero> ActiveHeroes = new();
        public static event Action<BaseHero> OnHeroSpawned;
        public static event Action<BaseHero> OnHeroDespawned;

        public HeroStatController Stats { get; private set; }
        public float CurrentHealth => _netHealth.Value;
        public float SpeedMultiplier => _netSpeedMultiplier.Value;
        public bool IsAlive => _netHealth.Value > 0f;
        public float CurrentShield => _netShield.Value;

        /// <summary>Pixel Points an ally pays to revive this hero from Glitch Form (doubles per revive).</summary>
        public int NextReviveCost
        {
            get
            {
                MvpTuningSO t = MvpTuningSO.Current;
                return Mathf.RoundToInt(t.ReviveBaseCost * Mathf.Pow(t.ReviveCostMultiplier, _netReviveCount.Value));
            }
        }

        /// <summary>"Player_2 (Kerem)" — used everywhere by CombatLogManager.</summary>
        public string DisplayName =>
            $"Player_{OwnerClientId} ({(Stats != null && Stats.BaseStats != null ? Stats.BaseStats.HeroName : name)})";

        private Coroutine _speedBuffRoutine;
        private DamageModifierPipeline _damagePipeline; // Optional (GS-5.4); auto-added by StatusEffectController.

        protected virtual void Awake()
        {
            Stats = GetComponent<HeroStatController>();
            _damagePipeline = GetComponent<DamageModifierPipeline>();
        }

        public override void OnNetworkSpawn()
        {
            // OnValueChanged fires on every peer whenever the server writes — this replaces
            // the old direct event invocation and keeps remote HP bars in sync for free.
            _netHealth.OnValueChanged += HandleNetHealthChanged;
            _netShield.OnValueChanged += HandleNetShieldChanged;

            if (IsServer)
            {
                _netHealth.Value = Stats.GetStat(StatType.MaxHealth);
                Stats.OnStatChanged += HandleStatChanged;
            }

            // Push initial value to freshly-spawned UI (late joiners get current, not max).
            OnHealthChanged?.Invoke(CurrentHealth, Stats.GetStat(StatType.MaxHealth));

            ActiveHeroes.Add(this);
            OnHeroSpawned?.Invoke(this);
        }

        public override void OnNetworkDespawn()
        {
            ActiveHeroes.Remove(this);
            OnHeroDespawned?.Invoke(this);

            _netHealth.OnValueChanged -= HandleNetHealthChanged;
            _netShield.OnValueChanged -= HandleNetShieldChanged;
            if (IsServer && Stats != null) Stats.OnStatChanged -= HandleStatChanged;
        }

        private void HandleNetHealthChanged(float previous, float current)
        {
            OnHealthChanged?.Invoke(current, Stats.GetStat(StatType.MaxHealth));
        }

        private void HandleNetShieldChanged(float previous, float current) => OnShieldChanged?.Invoke(current);

        private void HandleStatChanged(StatType stat)
        {
            if (!IsServer || stat != StatType.MaxHealth || !IsAlive) return;
            _netHealth.Value = Mathf.Min(_netHealth.Value, Stats.GetStat(StatType.MaxHealth));
        }

        // ---------------------------------------------------------------- IDamageable (SERVER ONLY)

        public virtual void TakeDamage(in DamageInfo info)
        {
            // Hard authority gate: a client calling this locally is a no-op. Damage only
            // exists if the server says so.
            if (!IsServer || !IsAlive) return;

            // GDD Global Combat Rules: no friendly fire. Heroes (incl. self) never damage heroes.
            // shortcut: blocks every hero-sourced hit; when a skill that may hurt allies/self lands (e.g. Catalyst), let it opt in.
            bool fromHero = info.Instigator != null && info.Instigator.GetComponentInParent<BaseHero>() != null;
            if (fromHero && !info.IsHealing) return;

            // GS-5.4: ALL incoming damage runs through the modifier chain (SpywareMark,
            // Mark of Guilt, Sunburn...) before armor. Never special-case at call sites.
            float incoming = _damagePipeline != null ? _damagePipeline.Process(in info) : info.Amount;
            // MVP player-count scaling: damage from the enemy side (anything with a non-hero instigator) is reduced.
            if (info.Instigator != null && !info.IsHealing) incoming *= MvpTuningSO.Current.EnemyDamageMultiplier;
            float mitigated = Mathf.Max(0f, incoming - Stats.GetStat(StatType.Armor));
            mitigated = AbsorbWithShield(mitigated);
            float left = Mathf.Max(0f, _netHealth.Value - mitigated);
            // Cheat death: only asked about a hit that really kills (after modifiers, armor and Shield).
            if (left <= 0f && (info.Flags & DamageFlags.BypassModifiers) == 0 &&
                ServerCheatDeath != null && ServerCheatDeath())
                left = 1f;
            _netHealth.Value = left;
            OnDamaged?.Invoke(info);

            CombatLogManager.LogAction(DisplayName, "took", $"{mitigated:F0} damage", transform.position);

            if (_netHealth.Value <= 0f) Die();
        }

        public virtual void Die()
        {
            if (!IsServer) return;
            _shieldGrants.Clear();
            SyncShield();
            CombatLogManager.LogAction(DisplayName, "was", "defeated", transform.position);
            DiedClientRpc();

            // GDD 08: a dead hero is in Glitch Form (HP 0 = IsAlive false, so enemies already ignore it).
            RunFlowEvents.RaiseHeroGlitched(gameObject);
            if (TeamRoster.GetAllHeroes().Count == 0) RunFlowEvents.RaiseTeamWiped();
        }

        /// <summary>Death presentation runs everywhere: local events, disable visuals, etc.</summary>
        [ClientRpc]
        private void DiedClientRpc()
        {
            OnDied?.Invoke(this);
            // Glitch Form: the body stays and keeps moving (HeroController); allies revive via ServerReviveByAlly.
        }

        /// <summary>Fired on EVERY peer after a section-transition revival (GS-2 GDD rule:
        /// "boss dies → all dead players revive at full HP"). Spectate-exit / re-enable
        /// visuals hook — the presentation mirror of OnDied.</summary>
        public event Action<BaseHero> OnRevived;

        /// <summary>
        /// SERVER-ONLY. Section transition revival: restore to full HP and announce to all
        /// peers. No-op if already alive. NOT for mid-combat healing — use ServerHeal (which
        /// deliberately refuses dead targets and runs the anti-heal pipeline).
        /// </summary>
        public void ServerReviveFullHealth()
        {
            if (!IsServer || IsAlive) return;
            _netHealth.Value = Stats.GetStat(StatType.MaxHealth);
            CombatLogManager.LogAction(DisplayName, "was", "revived", transform.position);
            RevivedClientRpc();
        }

        /// <summary>SERVER-ONLY. Ally revive out of Glitch Form (payment already validated by the caller).</summary>
        public void ServerReviveByAlly(BaseHero reviver)
        {
            if (!IsServer || IsAlive || reviver == null) return;
            _netReviveCount.Value++;
            ServerReviveFullHealth();
            RunFlowEvents.RaiseHeroRevived(gameObject, reviver.gameObject);
        }

        [ClientRpc]
        private void RevivedClientRpc()
        {
            OnRevived?.Invoke(this);
        }

        // ---------------------------------------------------------------- Server-side mutators
        // These are the ONLY entry points for other systems (AoE, items, enemy AI) to touch
        // replicated hero state. Public but self-guarding — safe to call from anywhere.

        /// <summary>
        /// Returns the HP actually restored (post anti-heal, post overheal-clamp) so callers
        /// like HealEffectSO can report REAL healing to TeamEventBus.OnAllyHealedAlly —
        /// Gobluna's Skill2 resource must not fill from overheal spam on full-HP allies.
        /// </summary>
        public float ServerHeal(float amount)
        {
            if (!IsServer || !IsAlive || amount <= 0f) return 0f;

            // GS-5.4: healing runs through the same modifier chain (anti-heal keys off
            // DamageFlags.Healing — e.g. Troll's stacking anti-heal).
            if (_damagePipeline != null)
            {
                var healInfo = new DamageInfo(amount, transform.position, Vector3.zero, 0f,
                    gameObject, DamageFlags.Healing);
                amount = _damagePipeline.Process(in healInfo);
                if (amount <= 0f) return 0f;
            }

            float before = _netHealth.Value;
            _netHealth.Value = Mathf.Min(_netHealth.Value + amount, Stats.GetStat(StatType.MaxHealth));
            return _netHealth.Value - before;
        }

        /// <summary>
        /// SERVER-ONLY. Grants a Shield. <paramref name="duration"/> &lt;= 0 = lasts until
        /// broken. Grants stack (GDD: no shield cap for now).
        /// </summary>
        public void ServerAddShield(float amount, float duration = 0f)
        {
            if (!IsServer || !IsAlive || amount <= 0f) return;
            _shieldGrants.Add(new Vector2(amount, duration > 0f ? Time.time + duration : float.PositiveInfinity));
            SyncShield();
            if (duration > 0f && _shieldExpiryRoutine == null)
                _shieldExpiryRoutine = StartCoroutine(ShieldExpiryRoutine());
        }

        // Oldest grant is consumed first. Returns the damage left over for HP.
        private float AbsorbWithShield(float damage)
        {
            if (_shieldGrants.Count == 0 || damage <= 0f) return damage;

            float absorbed = 0f;
            while (damage > 0f && _shieldGrants.Count > 0)
            {
                Vector2 g = _shieldGrants[0];
                float take = Mathf.Min(g.x, damage);
                damage -= take;
                absorbed += take;
                g.x -= take;
                if (g.x <= 0f) _shieldGrants.RemoveAt(0); else _shieldGrants[0] = g;
            }
            SyncShield();
            OnShieldAbsorbed?.Invoke(absorbed);
            return damage;
        }

        private IEnumerator ShieldExpiryRoutine()
        {
            var wait = new WaitForSeconds(0.25f);
            while (true)
            {
                yield return wait;
                int removed = _shieldGrants.RemoveAll(g => g.y <= Time.time);
                if (removed > 0) SyncShield();
                bool anyTimed = _shieldGrants.Exists(g => !float.IsPositiveInfinity(g.y));
                if (!anyTimed) break;
            }
            _shieldExpiryRoutine = null;
        }

        private void SyncShield()
        {
            float total = 0f;
            for (int i = 0; i < _shieldGrants.Count; i++) total += _shieldGrants[i].x;
            _netShield.Value = total;
        }

        public void ServerApplySpeedBuff(float multiplier, float duration)
        {
            if (!IsServer || !IsAlive) return;
            // Restart semantics: a fresh buff replaces the running one (no multiplicative stacking).
            if (_speedBuffRoutine != null) StopCoroutine(_speedBuffRoutine);
            _speedBuffRoutine = StartCoroutine(SpeedBuffRoutine(multiplier, duration));
        }

        private IEnumerator SpeedBuffRoutine(float multiplier, float duration)
        {
            _netSpeedMultiplier.Value = multiplier;
            yield return new WaitForSeconds(duration);
            _netSpeedMultiplier.Value = 1f;
            _speedBuffRoutine = null;
        }

        // ---------------------------------------------------------------- Hero Kit (GDD §3)

        /// <summary>Executed ON THE SERVER (called from the attack ServerRpc handler).</summary>
        public abstract void PerformBasicAttack(Vector3 aimPoint);

        /// <summary>Owner-local (movement is owner-authoritative).</summary>
        public virtual void PerformRoll(Vector3 direction) { }

        public virtual void PerformSkill1() { }
        public virtual void PerformSkill2() { }
        public virtual void PerformUltimate() { }
    }
}
