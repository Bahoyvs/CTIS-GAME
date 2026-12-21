using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Client-side look of the Ultimate blast (Proj_Gobluna_AllyBlast): the U-03 comet-orb points along its
    /// travel (read from the replicated position, so it works on every peer) and U-04 trail puffs are dropped
    /// behind it at a fixed spacing.
    /// </summary>
    public class GoblunaBlastVisual : MonoBehaviour
    {
        [SerializeField] private PixelFxSprite orb;
        [SerializeField] private PixelFxSprite trailPuffFx;
        [Min(0.05f)] [SerializeField] private float puffSpacing = 0.28f;

        private Vector3 _last, _lastPuff, _dir = Vector3.right;
        private bool _started;

        private void LateUpdate()
        {
            Vector3 p = transform.position;
            if (!_started) { _last = _lastPuff = p; _started = true; return; }

            Vector3 d = p - _last;
            d.y = 0f;
            if (d.sqrMagnitude > 1e-6f) _dir = d.normalized;
            _last = p;
            if (orb != null) orb.SetDirection(_dir);

            if (trailPuffFx == null) return;
            Vector3 gap = p - _lastPuff;
            if (gap.magnitude >= puffSpacing * 4f) { _lastPuff = p; return; } // snapped: no wall of puffs
            if (gap.magnitude >= puffSpacing)
            {
                var puff = PixelFxSprite.Spawn(trailPuffFx, p - _dir * 0.12f, Vector3.zero);
                VfxBodies.SetOrder(puff, 98);
                _lastPuff = p;
            }
        }
    }
}
