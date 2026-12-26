using System.Collections.Generic;
using CBuilding.StatusEffects;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.Heroes.Ironworks
{
    /// <summary>
    /// Skill 2 — Magnetic Pylon (GDD). Tethers to Ironworks and every teammate within
    /// <see cref="tetherRange"/> (re-checked continuously; leaving range breaks the tether).
    /// Connected heroes get a small Shield every 2 s; enemies crossing a tether line are
    /// heavily Slowed. Pickup: connected heroes get a speed boost and a large Shield.
    /// Visual: an optional LineRenderer drawn on every client from the synced tether list.
    /// </summary>
    public class IronworksMagneticPylon : IronworksDeployment
    {
        private static readonly Collider[] Buffer = new Collider[32];

        [Min(1f)] public float tetherRange = 12f;
        [Min(0.1f)] public float tetherWidth = 0.6f;

        [Header("While connected")]
        [Min(0.1f)] public float shieldInterval = 2f;
        [Min(0f)] public float shieldAmount = 15f;
        [Min(0f)] public float shieldDuration = 2.5f;
        [Tooltip("Effect_Ironworks_TetherSlow — heavy Slow, short duration, Refresh.")]
        public EffectDataSO tetherSlow;

        [Header("Pickup")]
        [Tooltip("Effect_Ironworks_PylonSpeed — moveSpeedMultiplier > 1, not a debuff.")]
        public EffectDataSO pickupSpeedBoost;
        [Min(0f)] public float pickupShieldAmount = 80f;
        [Min(0f)] public float pickupShieldDuration = 5f;

        [Header("Visual (optional)")]
        public LineRenderer tetherLine;

        private readonly NetworkList<ulong> _connected = new(); // hero NetworkObjectIds

        /// <summary>Hero NetworkObjectIds currently tethered (synced to every client; for the tether visuals).</summary>
        public int ConnectedCount => _connected.Count;
        public ulong ConnectedAt(int index) => _connected[index];
        /// <summary>Server-only: the heroes tethered right now (still valid while the pickup bonus is applied).</summary>
        public IReadOnlyList<BaseHero> ServerConnectedHeroes => _connectedHeroes;
        /// <summary>Server-only, cosmetic: the periodic tether Shield went out to these heroes.</summary>
        public event System.Action<IReadOnlyList<BaseHero>> ServerShieldPulsed;
        /// <summary>Server-only, cosmetic: an enemy was just Slowed by crossing a tether.</summary>
        public event System.Action<GameObject> ServerSlowed;
        private readonly List<BaseHero> _connectedHeroes = new();
        private float _nextShield;
        private float _nextSlow;
        private readonly List<Vector3> _linePoints = new();

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            _nextShield = Time.time + shieldInterval;
        }

        private void Update()
        {
            if (IsServer) ServerTick();
            DrawTethers();
        }

        private void ServerTick()
        {
            // Refresh connections.
            _connectedHeroes.Clear();
            float rSqr = tetherRange * tetherRange;
            foreach (BaseHero hero in BaseHero.ActiveHeroes)
            {
                if (hero != null && hero.IsAlive && (hero.transform.position - transform.position).sqrMagnitude <= rSqr)
                    _connectedHeroes.Add(hero);
            }
            SyncConnected();

            if (Time.time >= _nextShield)
            {
                _nextShield = Time.time + shieldInterval;
                foreach (BaseHero hero in _connectedHeroes) hero.ServerAddShield(shieldAmount, shieldDuration);
                ServerShieldPulsed?.Invoke(_connectedHeroes);
            }

            if (tetherSlow != null && Kit != null && Time.time >= _nextSlow)
            {
                _nextSlow = Time.time + 0.2f;
                Vector3 a = transform.position + Vector3.up;
                foreach (BaseHero hero in _connectedHeroes)
                {
                    int n = Physics.OverlapCapsuleNonAlloc(a, hero.transform.position + Vector3.up, tetherWidth,
                        Buffer, Kit.enemyLayers, QueryTriggerInteraction.Collide);
                    for (int i = 0; i < n; i++)
                    {
                        var status = Buffer[i].GetComponentInParent<StatusEffectController>();
                        if (status != null && status.GetComponent<BaseHero>() == null)
                        {
                            status.ApplyEffect(tetherSlow, Kit.gameObject);
                            ServerSlowed?.Invoke(status.gameObject);
                        }
                    }
                }
            }
        }

        private void SyncConnected()
        {
            bool same = _connected.Count == _connectedHeroes.Count;
            for (int i = 0; same && i < _connectedHeroes.Count; i++)
                same = _connected[i] == _connectedHeroes[i].NetworkObjectId;
            if (same) return;

            _connected.Clear();
            foreach (BaseHero hero in _connectedHeroes) _connected.Add(hero.NetworkObjectId);
        }

        // Star shape in one LineRenderer: pylon → hero → pylon → hero …
        private void DrawTethers()
        {
            if (tetherLine == null || NetworkManager == null) return;
            _linePoints.Clear();
            foreach (ulong id in _connected)
            {
                if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(id, out var obj)) continue;
                _linePoints.Add(transform.position + Vector3.up);
                _linePoints.Add(obj.transform.position + Vector3.up);
            }
            tetherLine.positionCount = _linePoints.Count;
            for (int i = 0; i < _linePoints.Count; i++) tetherLine.SetPosition(i, _linePoints[i]);
        }

        protected override void OnPickedUp()
        {
            foreach (BaseHero hero in _connectedHeroes)
            {
                if (hero == null || !hero.IsAlive) continue;
                hero.ServerAddShield(pickupShieldAmount, pickupShieldDuration);
                if (pickupSpeedBoost != null && hero.TryGetComponent(out StatusEffectController status))
                    status.ApplyEffect(pickupSpeedBoost, Kit != null ? Kit.gameObject : null);
            }
        }
    }
}
