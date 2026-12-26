using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using CBuilding.Core;
using CBuilding.Data;
using CBuilding.Enemies;
using CBuilding.Heroes;
using CBuilding.Heroes.Ironworks;
using CBuilding.StatusEffects;

namespace CBuilding.Bosses
{
    /// <summary>
    /// Stage Boss base (00-overview.md Global Combat Rules, 08-mvp-scope.md). Extends BaseEnemy
    /// so every hero kit, the damage pipeline, threat and HP sync work on bosses unchanged. Adds:
    ///   - (player-count HP scaling is BaseEnemy's, via MvpTuningSO);
    ///   - Stagger: Stuns fill a bar (seconds of Stun, StatusEffectController.OnStunApplied);
    ///     when full, GrantStunImmunity(MvpTuningSO.BossStaggerImmunity);
    ///   - forced-movement immunity via EnemyData (KnockbackResistanceMultiplier = 0,
    ///     HitStunDuration = 0) — pulls/pushes ride the knockback path;
    ///   - RunFlowEvents.BossFightStarted / BossDefeated;
    ///   - helpers for subclasses: stun-aware waits, hero queries, owner-side hero knockback,
    ///     client-side telegraph/VFX shapes.
    /// Executes, % HP effects and Taunt don't exist in hero code yet; their implementers check
    /// `target is BossBase`.
    /// PREFAB: as BaseEnemy + StatusEffectController + EnemyShield.
    /// </summary>
    [RequireComponent(typeof(StatusEffectController))]
    public abstract class BossBase : BaseEnemy
    {
        public enum FxShape : byte { Disc, Box, Ball }

        /// <summary>The live Stage Boss (all peers), null when none.</summary>
        public static BossBase Active { get; private set; }

        [Header("Boss")]
        [Tooltip("Seconds of Stun that fill the Stagger bar (GDD: TBD).")]
        [Min(0.1f)] [SerializeField] private float staggerCapacity = 4f;
        [Tooltip("Optional visual prefabs per FxShape (Disc, Box, Ball). Empty = Unity primitive.")]
        [SerializeField] private GameObject[] fxPrefabs = new GameObject[3];

        // 0..1 fill; stays at 1 while Stagger immunity runs.
        private readonly NetworkVariable<float> _netStagger = new(
            0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        public float StaggerFill => _netStagger.Value;

        // ---- Hacked (Bahadır's Rootkit) ----
        /// <summary>Server: (boss, cancels left) a cast was cancelled by Hacked. VFX hook (R-09).</summary>
        public static event System.Action<BossBase, int> OnHackedCastCancelled;

        private readonly NetworkVariable<byte> _netHackedCancelsLeft = new(
            0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        /// <summary>All peers: how many of its next ability casts Hacked will still cancel (0 = not Hacked). Drives the overlay.</summary>
        public int HackedCancelsLeft => _netHackedCancelsLeft.Value;
        public NetworkVariable<byte> NetHackedCancelsLeft => _netHackedCancelsLeft;

        private float _hackedUntil;
        private float _hackedDamagePerCancel;
        private GameObject _hacker;
        private EffectDataSO _hackedStatus;
        public EnemyShield Shield { get; private set; }

        protected StatusEffectController Status { get; private set; }
        protected EnemyData Data => data;
        protected bool IsBossStunned => Status.IsStunned;

        private float _stagger;
        private float _staggerImmuneUntil;

        protected override void Awake()
        {
            base.Awake();
            Status = GetComponent<StatusEffectController>();
            Shield = GetComponent<EnemyShield>();
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            Active = this;
            if (!IsServer) return;

            _stagger = 0f;
            _staggerImmuneUntil = 0f;
            _netStagger.Value = 0f;
            Status.OnStunApplied += HandleStunApplied;
            RunFlowEvents.RaiseBossFightStarted();
        }

        public override void OnNetworkDespawn()
        {
            base.OnNetworkDespawn();
            if (Active == this) Active = null;
            if (IsServer) Status.OnStunApplied -= HandleStunApplied;
        }

        /// <summary>Server: true while an ability owns the body (BaseEnemy's chase/attack brain is skipped).</summary>
        protected virtual bool BrainPaused => false;

        protected override void Update()
        {
            if (IsServer && _netHackedCancelsLeft.Value > 0 && Time.time >= _hackedUntil) EndHack();
            if (IsServer && _staggerImmuneUntil > 0f && Time.time >= _staggerImmuneUntil)
            {
                _staggerImmuneUntil = 0f;
                _netStagger.Value = 0f;
            }
            if (IsServer && BrainPaused && IsAlive)
            {
                HaltAgent();
                return;
            }
            base.Update();
        }

        protected void HaltAgent()
        {
            if (!Agent.enabled || !Agent.isOnNavMesh) return;
            Agent.isStopped = true;
            Agent.velocity = Vector3.zero;
        }

        // ---------------------------------------------------------------- Hacked (SERVER)

        /// <summary>
        /// Server: Bahadır's Rootkit finished on this boss. For <paramref name="duration"/> s its
        /// next <paramref name="cancels"/> ability casts are cancelled, each dealing
        /// <paramref name="damagePerCancel"/> to it. <paramref name="hackedStatus"/> (optional)
        /// shows it as a status while it lasts.
        /// </summary>
        public void ServerHack(GameObject hacker, int cancels, float duration, float damagePerCancel, EffectDataSO hackedStatus)
        {
            if (!IsServer || !IsAlive || cancels <= 0 || duration <= 0f) return;
            _hacker = hacker;
            _hackedUntil = Time.time + duration;
            _hackedDamagePerCancel = damagePerCancel;
            _hackedStatus = hackedStatus;
            _netHackedCancelsLeft.Value = (byte)Mathf.Min(cancels, 255);
            if (hackedStatus != null) Status.ApplyEffect(hackedStatus, hacker);
        }

        /// <summary>
        /// Server: every boss calls this right before starting an ability cast. True = Hacked
        /// cancelled it: skip the cast (its cooldown is still spent) — the boss took the damage.
        /// </summary>
        protected bool ServerTryCancelCastByHack(string abilityName)
        {
            if (_netHackedCancelsLeft.Value == 0) return false;
            if (Time.time >= _hackedUntil) { EndHack(); return false; }

            int left = _netHackedCancelsLeft.Value - 1;
            _netHackedCancelsLeft.Value = (byte)left;
            CombatLogManager.LogAction(DisplayName, "had", $"{abilityName} cancelled (Hacked, {left} left)", transform.position);
            OnHackedCastCancelled?.Invoke(this, left);
            if (_hackedDamagePerCancel > 0f)
                TakeDamage(new DamageInfo(_hackedDamagePerCancel, transform.position, Vector3.zero, 0f, _hacker, DamageFlags.DoT));
            if (left == 0) EndHack();
            return true;
        }

        private void EndHack()
        {
            _netHackedCancelsLeft.Value = 0;
            if (_hackedStatus != null) Status.RemoveEffect(_hackedStatus);
            _hackedStatus = null;
        }

        // ---------------------------------------------------------------- Stagger (SERVER)

        private void HandleStunApplied(EffectDataSO effect, GameObject source)
        {
            _stagger += effect.duration;
            if (_stagger >= staggerCapacity)
            {
                _stagger = 0f;
                float immunity = MvpTuningSO.Current.BossStaggerImmunity;
                _staggerImmuneUntil = Time.time + immunity;
                _netStagger.Value = 1f;
                Status.GrantStunImmunity(immunity); // Also ends the Stun that filled the bar.
                CombatLogManager.LogAction(DisplayName, "is", "Staggered (Stun immune)", transform.position);
            }
            else _netStagger.Value = _stagger / staggerCapacity;
        }

        public override void Die()
        {
            if (!IsServer || State == EnemyState.Dead) return;
            StopAllCoroutines(); // Abort any ability mid-cast before the despawn coroutine starts.
            OnBossDied();
            base.Die();
            RunFlowEvents.RaiseBossDefeated();
        }

        /// <summary>Server cleanup hook (walls, barriers) before death.</summary>
        protected virtual void OnBossDied() { }

        // ---------------------------------------------------------------- Helpers (SERVER)

        /// <summary>Waits t seconds of un-stunned time: a Stun freezes the boss mid-cast.</summary>
        protected IEnumerator Wait(float t)
        {
            while (t > 0f)
            {
                if (!IsBossStunned) t -= Time.deltaTime;
                yield return null;
            }
        }

        /// <summary>Snapshot of living heroes (AoE hits land on stealthed heroes too).</summary>
        protected static List<BaseHero> LivingHeroes()
        {
            var list = new List<BaseHero>();
            foreach (BaseHero hero in BaseHero.ActiveHeroes)
                if (hero != null && hero.IsAlive) list.Add(hero);
            return list;
        }

        /// <summary>Living heroes enemies can see (Stealth hides from boss targeting).</summary>
        protected static List<BaseHero> TargetableHeroes()
        {
            var list = new List<BaseHero>();
            foreach (BaseHero hero in BaseHero.ActiveHeroes)
            {
                if (hero == null || !hero.IsAlive) continue;
                if (hero.TryGetComponent(out StatusEffectController s) && s.IsStealthed) continue;
                list.Add(hero);
            }
            return list;
        }

        protected static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }

        /// <summary>Damage + optional status on one hero (server).</summary>
        /// <returns>False when the hit didn't land (dead, or a Block / Hex Barrier negated it: no Stun/knockback then).</returns>
        protected bool HitHero(BaseHero hero, float damage, EffectDataSO effect, DamageFlags flags = DamageFlags.Ability)
        {
            if (hero == null || !hero.IsAlive) return false;
            // Block negates every non-DoT/Hazard hit inside BaseHero.TakeDamage; mirror that for the rider effects.
            bool blocked = (flags & (DamageFlags.DoT | DamageFlags.Hazard)) == 0 && BarrierBlockDataSO.IsBlocking(hero.gameObject);
            // Same for a Hex Barrier between the boss and the hero (its FP pays for the damage).
            bool ignoresBarriers = (flags & (DamageFlags.DoT | DamageFlags.IgnoresBarriers)) != 0;
            blocked |= !ignoresBarriers && IronworksHexBarrier.Blocks(hero.transform.position, transform.position);
            if (damage > 0f)
                hero.TakeDamage(new DamageInfo(damage, hero.transform.position,
                    Flat(hero.transform.position - transform.position), 0f, gameObject, flags));
            if (blocked || !hero.IsAlive) return false;
            if (effect != null && hero.TryGetComponent(out StatusEffectController s))
                s.ApplyEffect(effect, gameObject, ignoresBarriers);
            return true;
        }

        /// <summary>Stage Bosses are immune to Taunt (Global Combat Rules).</summary>
        public override void ServerTaunt(BaseHero hero, float duration) { }

        /// <summary>Pushes a hero (owner-authoritative movement, so the owner applies it).</summary>
        protected void KnockbackHero(BaseHero hero, Vector3 direction, float distance, float duration = 0.25f)
        {
            if (hero == null || distance <= 0f) return;
            KnockbackClientRpc(hero.NetworkObject, Flat(direction).normalized * (distance / duration), duration);
        }

        [ClientRpc]
        private void KnockbackClientRpc(NetworkObjectReference heroRef, Vector3 velocity, float duration)
        {
            if (!heroRef.TryGet(out NetworkObject obj) || !obj.IsOwner) return;
            if (!obj.TryGetComponent(out HeroKnockback kb)) kb = obj.gameObject.AddComponent<HeroKnockback>();
            kb.Push(velocity, duration);
        }

        /// <summary>Spawns a local, self-destroying shape on every peer (telegraphs, spikes, rocks).</summary>
        protected void Fx(FxShape shape, Vector3 pos, Vector3 forward, Vector3 size, Color color,
                          float life, Vector3 velocity = default)
        {
            float yaw = forward.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(Flat(forward)).eulerAngles.y : 0f;
            FxClientRpc((byte)shape, pos, yaw, size, velocity, life, color);
        }

        [ClientRpc]
        private void FxClientRpc(byte shape, Vector3 pos, float yaw, Vector3 size, Vector3 velocity, float life, Color color)
        {
            GameObject prefab = shape < fxPrefabs.Length ? fxPrefabs[shape] : null;
            GameObject go;
            if (prefab != null) go = Instantiate(prefab);
            else
            {
                go = GameObject.CreatePrimitive((FxShape)shape switch
                {
                    FxShape.Disc => PrimitiveType.Cylinder,
                    FxShape.Box => PrimitiveType.Cube,
                    _ => PrimitiveType.Sphere
                });
                Destroy(go.GetComponent<Collider>());
                go.GetComponent<Renderer>().material.color = color;
            }
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
            // Cylinder primitive is 2 units tall: halve Y so size.y is the real height.
            go.transform.localScale = (FxShape)shape == FxShape.Disc ? new Vector3(size.x, size.y * 0.5f, size.z) : size;
            if (velocity != Vector3.zero) go.AddComponent<FxMover>().Velocity = velocity;
            Destroy(go, life);
        }

        private class FxMover : MonoBehaviour
        {
            public Vector3 Velocity;
            private void Update() => transform.position += Velocity * Time.deltaTime;
        }
    }
}
