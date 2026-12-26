using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// On Kerem's bolt and orb prefabs, next to AbilityProjectileVfx. The projectile itself starts in front of his body;
    /// this makes the visible one leave his casting hand and join the real path a moment later. The orb is also held back
    /// while it swells in his hands (K22 plays there). Cosmetic only.
    /// </summary>
    public class KeremShardVisual : MonoBehaviour
    {
        [SerializeField] private Transform visual;
        [Min(0.01f)] [SerializeField] private float joinSeconds = 0.14f;
        [Tooltip("Casters further away than this are not who fired it.")]
        [SerializeField] private float searchRadius = 3f;
        [Tooltip("Hidden this long first, while his cast effect plays.")]
        [Min(0f)] [SerializeField] private float holdSeconds;
        [Tooltip("The orb: Kerem plays his Arcane cast at his hands.")]
        [SerializeField] private bool playsArcaneCast;

        private Vector3 _offset;
        private float _age;
        private KeremVfx _caster;
        private Renderer[] _renderers;
        private bool _released;

        private void Start()
        {
            float best = searchRadius * searchRadius;
            foreach (KeremVfx kerem in FindObjectsByType<KeremVfx>())
            {
                Vector3 d = kerem.transform.position - transform.position;
                if (d.sqrMagnitude >= best) continue;
                best = d.sqrMagnitude;
                _caster = kerem;
            }
            if (playsArcaneCast && _caster != null) _caster.PlayArcaneCast(transform.forward);
            _renderers = visual != null ? visual.GetComponentsInChildren<Renderer>() : System.Array.Empty<Renderer>();
            if (_caster == null) holdSeconds = 0f;
            if (holdSeconds > 0f) Show(false);
        }

        private void Show(bool on)
        {
            foreach (Renderer r in _renderers) r.enabled = on;
        }

        private void LateUpdate()
        {
            if (visual == null || _renderers == null) return;
            if (!_released && _age + 1e-4f >= holdSeconds)
            {
                _released = true;
                if (holdSeconds > 0f) Show(true);
                if (_caster != null) _offset = _caster.HandPoint() - transform.position;
            }
            float u = Mathf.Clamp01((_age - holdSeconds) / joinSeconds);
            visual.position = transform.position + _offset * ((1f - u) * (1f - u));
            _age += Time.deltaTime;
        }
    }
}
