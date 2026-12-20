using System;
using Unity.Netcode;
using UnityEngine;
using CBuilding.Bosses;
using CBuilding.Enemies;
using CBuilding.Network;

namespace CBuilding.Audio
{
    /// <summary>
    /// Client-local game-flow input for MusicDirector (lives on the same GameObject).
    /// Threat is HIGH while a living enemy is within <see cref="engageRadius"/> of THIS
    /// client's hero, or while a Stage Boss is alive; it drops back to LOW only after
    /// <see cref="calmDelay"/> seconds without either (hysteresis, so music doesn't flap).
    /// Run end (Demo Complete / Game Over) stops the music.
    /// Uses only replicated state (enemy health, BossBase.Active, session state), so every
    /// peer evaluates it on its own — see IThreatStateProvider's per-client note.
    /// </summary>
    [RequireComponent(typeof(MusicDirector))]
    public class LocalThreatProvider : MonoBehaviour, IThreatStateProvider
    {
        [Tooltip("Enemies closer than this to the local hero count as combat (EnemyData.AggroRange default is 8).")]
        [Min(1f)] [SerializeField] private float engageRadius = 12f;
        [Tooltip("Seconds without nearby enemies before music returns to Explore.")]
        [Min(0f)] [SerializeField] private float calmDelay = 4f;
        [Tooltip("Scan interval (scene scan, MVP enemy counts are small).")]
        [Min(0.1f)] [SerializeField] private float scanInterval = 0.5f;

        public bool IsHighThreat { get; private set; }
        public event Action<bool> OnThreatStateChanged;

        private MusicDirector _director;
        private float _nextScan;
        private float _lastThreatTime = float.NegativeInfinity;
        private bool _runEnded;

        private void Awake()
        {
            _director = GetComponent<MusicDirector>();
            _director.SetThreatProvider(this);
        }

        private void Update()
        {
            if (_runEnded || Time.unscaledTime < _nextScan) return;
            _nextScan = Time.unscaledTime + scanInterval;

            var gm = NetworkGameManager.Instance;
            if (gm != null && gm.State == NetworkGameManager.SessionState.RunComplete)
            {
                _runEnded = true;
                _director.StopMusic();
                return;
            }

            if (BossBase.Active != null || EnemyNearLocalHero()) _lastThreatTime = Time.unscaledTime;

            bool high = Time.unscaledTime - _lastThreatTime <= calmDelay;
            if (high == IsHighThreat) return;
            IsHighThreat = high;
            OnThreatStateChanged?.Invoke(high);
        }

        private bool EnemyNearLocalHero()
        {
            var nm = NetworkManager.Singleton;
            var hero = nm != null && nm.LocalClient != null ? nm.LocalClient.PlayerObject : null;
            if (hero == null) return false;

            Vector3 p = hero.transform.position;
            float r2 = engageRadius * engageRadius;
            foreach (BaseEnemy e in FindObjectsByType<BaseEnemy>())
                if (e.IsAlive && (e.transform.position - p).sqrMagnitude <= r2) return true;
            return false;
        }
    }
}
