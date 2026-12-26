using CBuilding.Heroes;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// The look of a burning zone of Kerem's ultimate, next to AbilityZone on its prefab: the pyre where he took off (K33,
    /// with a ring of burn patches out to where it really burns) or one patch where he hit somebody in Ultimate Mode (K39).
    /// The zones along his leap show nothing themselves: the streak and its trace on the floor cover them. Cosmetic only.
    /// </summary>
    public class KeremBurnZone : NetworkBehaviour
    {
        public enum Look { Pyre, Patch, None }

        [SerializeField] private Look look;
        [SerializeField] private PixelFxSprite pyreFx;
        [SerializeField] private PixelFxSprite pyreOutFx;
        [Tooltip("The pyre only: patches this far from its middle, so the whole burning area shows.")]
        [SerializeField] private float ring = 1.85f;
        [SerializeField] private int ringPatches = 8;

        private readonly System.Collections.Generic.List<KeremStamps.Dab> _dabs = new();
        private PixelFxSprite _pyre;
        private bool _started;

        public override void OnNetworkSpawn()
        {
            if (look == Look.None) return;
            KeremVfx kerem = Nearest();
            if (kerem == null) return;
            _started = true;
            Vector3 floor = kerem.OnFloor(transform.position);
            KeremStamps stamps = kerem.Stamps;
            if (look == Look.Patch) { if (stamps != null) _dabs.Add(stamps.Drop(KeremStamps.Kind.Patch, floor, float.PositiveInfinity)); return; }

            _pyre = PixelFxSprite.Spawn(pyreFx, floor, Vector3.zero);
            VfxBodies.SetOrder(_pyre, -1);
            VfxBodies.LiftClear(_pyre);
            for (int i = 0; i < ringPatches && stamps != null; i++)
            {
                float a = (i + Random.Range(0.2f, 0.8f)) / ringPatches * Mathf.PI * 2f, r = ring * Random.Range(0.88f, 1.08f);
                _dabs.Add(stamps.Drop(KeremStamps.Kind.Medium, floor + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * r, float.PositiveInfinity));
            }
        }

        public override void OnNetworkDespawn() => PutOut();

        public override void OnDestroy()
        {
            PutOut();
            base.OnDestroy();
        }

        private void PutOut()
        {
            if (!_started) return;
            _started = false;
            foreach (KeremStamps.Dab d in _dabs) d?.Release();
            if (_pyre == null) return;
            PixelFxSprite end = PixelFxSprite.Spawn(pyreOutFx, _pyre.transform.position, Vector3.zero);
            VfxBodies.SetOrder(end, -1);
            Destroy(_pyre.gameObject);
        }

        /// <summary>Any Kerem can draw it; the nearest one is most likely whose it is.</summary>
        private KeremVfx Nearest()
        {
            KeremVfx best = null;
            foreach (KeremVfx k in FindObjectsByType<KeremVfx>())
                if (best == null || (k.transform.position - transform.position).sqrMagnitude < (best.transform.position - transform.position).sqrMagnitude) best = k;
            return best;
        }
    }
}
