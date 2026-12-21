using System.Collections.Generic;
using CBuilding.Abilities.Delivery;
using CBuilding.Heroes.Gobluna;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Gobluna's Skill 1 dart visuals (GOB-S1-01 / 02 / 04); the pierce hit (S1-03) is the
    /// AbilityProjectileVfx `hit` slot on the same prefab. Sits on PF_Gobluna_Dart:
    ///   - two looping in-flight children: the normal dart and the Ultimate-boosted dart; the
    ///     server picks which one at spawn (caster in Ultimate mode) and replicates the choice;
    ///   - the throw puff at her hand is played ONCE per volley (a volley spawns several darts in
    ///     the same frame, so the first one claims the cast); GoblunaHealVfx on the hero does the RPC.
    /// Purely cosmetic.
    /// </summary>
    public class GoblunaDartVisual : NetworkBehaviour
    {
        [SerializeField] private PixelFxSprite normalFlight;
        [SerializeField] private PixelFxSprite boostedFlight;
        [Min(0f)] [SerializeField] private float volleyWindow = 0.08f;

        [Header("Fading green-black trace (client-side)")]
        [SerializeField] private PixelFxSprite traceFx;
        [Tooltip("World distance between two trace segments (a segment is ~0.35 units long).")]
        [Min(0.05f)] [SerializeField] private float traceSpacing = 0.3f;

        private Vector3 _lastTrace;
        private bool _traceStarted;

        private static readonly Dictionary<ulong, float> LastThrow = new();

        /// <summary>Server: the first dart of a volley spawned (caster, where, which way). GoblunaHealVfx plays the throw puff.</summary>
        public static event System.Action<GameObject, Vector3, Vector3> OnVolleyStarted;

        private readonly NetworkVariable<bool> _boosted = new(
            false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        public override void OnNetworkSpawn()
        {
            if (IsServer)
            {
                GameObject caster = TryGetComponent(out AbilityProjectile proj) ? proj.Caster : null;
                if (caster != null && caster.TryGetComponent(out GoblunaHeroController gob))
                    _boosted.Value = gob.IsUltModeActive;

                ulong id = caster != null && caster.TryGetComponent(out NetworkObject casterNo) ? casterNo.NetworkObjectId : 0UL;
                if (!LastThrow.TryGetValue(id, out float last) || Time.time - last > volleyWindow)
                {
                    LastThrow[id] = Time.time;
                    if (caster != null) OnVolleyStarted?.Invoke(caster, transform.position, transform.forward);
                }
            }

            _boosted.OnValueChanged += OnBoostedChanged;
            Apply(_boosted.Value);
        }

        public override void OnNetworkDespawn() => _boosted.OnValueChanged -= OnBoostedChanged;

        private void OnBoostedChanged(bool previous, bool current) => Apply(current);

        private void Apply(bool boosted)
        {
            if (normalFlight != null) normalFlight.gameObject.SetActive(!boosted);
            if (boostedFlight != null) boostedFlight.gameObject.SetActive(boosted);
        }

        private void LateUpdate()
        {
            // follows a retarget snap too (the rotation is replicated)
            if (normalFlight != null) normalFlight.SetDirection(transform.forward);
            if (boostedFlight != null) boostedFlight.SetDirection(transform.forward);
            DropTrace();
        }

        private void DropTrace()
        {
            if (traceFx == null || !IsSpawned) return;
            Vector3 p = transform.position;
            if (!_traceStarted) { _lastTrace = p; _traceStarted = true; return; }

            Vector3 d = p - _lastTrace;
            float len = d.magnitude;
            if (len < traceSpacing) return;
            Vector3 dir = d / len;
            int guard = 8; // a teleport/retarget snap shouldn't spawn a wall of segments
            while (len >= traceSpacing && guard-- > 0)
            {
                PixelFxSprite.Spawn(traceFx, _lastTrace + dir * (traceSpacing * 0.5f), dir);
                _lastTrace += dir * traceSpacing;
                len -= traceSpacing;
            }
            if (guard <= 0) _lastTrace = p;
        }
    }
}
