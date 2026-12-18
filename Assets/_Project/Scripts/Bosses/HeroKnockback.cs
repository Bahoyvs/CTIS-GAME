using UnityEngine;

namespace CBuilding.Bosses
{
    /// <summary>
    /// Owner-side push for heroes. Hero movement is owner-authoritative (CharacterController +
    /// ClientNetworkTransform), so the server can't move a hero; BossBase sends a ClientRpc and
    /// the owning peer adds this (plain MonoBehaviour, added on demand) and slides the hero.
    /// </summary>
    public class HeroKnockback : MonoBehaviour
    {
        private CharacterController _cc;
        private Vector3 _velocity;
        private float _remaining;

        private void Awake() => _cc = GetComponent<CharacterController>();

        public void Push(Vector3 velocity, float duration)
        {
            _velocity = velocity;
            _remaining = duration;
        }

        private void Update()
        {
            if (_remaining <= 0f || _cc == null || !_cc.enabled) return;
            _remaining -= Time.deltaTime;
            _cc.Move(_velocity * Time.deltaTime);
        }
    }
}
