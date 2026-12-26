using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// On Kerem's bolt prefab, next to AbilityProjectileVfx. The projectile itself starts in front of his body; this
    /// makes the visible bolt leave his casting hand and join the real path a moment later. Cosmetic only.
    /// </summary>
    public class KeremShardVisual : MonoBehaviour
    {
        [SerializeField] private Transform visual;
        [Min(0.01f)] [SerializeField] private float joinSeconds = 0.14f;
        [Tooltip("Casters further away than this are not who fired it.")]
        [SerializeField] private float searchRadius = 3f;

        private Vector3 _offset;
        private float _age;

        private void Start()
        {
            float best = searchRadius * searchRadius;
            foreach (KeremVfx kerem in FindObjectsByType<KeremVfx>())
            {
                Vector3 d = kerem.transform.position - transform.position;
                if (d.sqrMagnitude >= best) continue;
                best = d.sqrMagnitude;
                _offset = kerem.HandPoint() - transform.position;
            }
        }

        private void LateUpdate()
        {
            if (visual == null) return;
            float u = Mathf.Clamp01(_age / joinSeconds);
            visual.position = transform.position + _offset * ((1f - u) * (1f - u));
            _age += Time.deltaTime;
        }
    }
}
