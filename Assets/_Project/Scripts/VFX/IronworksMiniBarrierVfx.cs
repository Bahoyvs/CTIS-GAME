using System.Collections;
using CBuilding.Heroes.Ironworks;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Ultimate mini-barrier visuals (G6, art in Art/Sprites/VFX/Ironworks/Ultimate). On the mini-barrier
    /// prefab: slams down from a beam of light, idles as a hex panel, folds flat when its time is up.
    /// The old placeholder mesh is hidden while the art is in use.
    /// </summary>
    [RequireComponent(typeof(IronworksMiniBarrier))]
    public class IronworksMiniBarrierVfx : NetworkBehaviour
    {
        [SerializeField] private PixelFxSprite spawnFx;
        [Tooltip("Looping; child of the mini-barrier.")]
        [SerializeField] private PixelFxSprite idleFx;
        [SerializeField] private PixelFxSprite despawnFx;
        [Tooltip("Spawn animation length (frames / fps) before the idle loop takes over.")]
        [Min(0.05f)] [SerializeField] private float spawnDuration = 0.5f;
        [SerializeField] private bool hidePlaceholder = true;
        [Tooltip("Pulled this far towards the camera (invisible on screen: orthographic) so the floor doesn't cut the lower half of the art.")]
        [SerializeField] private float lift = 0.3f;
        [SerializeField] private int order = 52;

        private IronworksMiniBarrier _mini;
        private PixelFxSprite _idle;
        private Coroutine _routine;

        private void Awake() => _mini = GetComponent<IronworksMiniBarrier>();

        public override void OnNetworkSpawn()
        {
            if (hidePlaceholder)
                foreach (var r in GetComponentsInChildren<MeshRenderer>(true)) r.enabled = false;
            if (IsServer) _mini.ServerEnding += HandleEnding;
            _routine = StartCoroutine(Intro());
        }

        public override void OnNetworkDespawn()
        {
            if (_mini != null) _mini.ServerEnding -= HandleEnding;
            if (_routine != null) StopCoroutine(_routine);
            if (_idle != null) Destroy(_idle.gameObject);
        }

        private Vector3 Ground() => VfxBodies.Lift(transform.position, lift);

        private IEnumerator Intro()
        {
            VfxBodies.SetOrder(PixelFxSprite.Spawn(spawnFx, Ground(), Vector3.zero), order);
            yield return new WaitForSeconds(spawnDuration);
            if (idleFx != null)
            {
                _idle = Instantiate(idleFx, Ground(), Quaternion.identity);
                VfxBodies.SetOrder(_idle, order);
                _idle.transform.SetParent(transform, true);
            }
            _routine = null;
        }

        private void HandleEnding() => EndRpc();

        [Rpc(SendTo.Everyone)]
        private void EndRpc()
        {
            if (_idle != null) { Destroy(_idle.gameObject); _idle = null; }
            VfxBodies.SetOrder(PixelFxSprite.Spawn(despawnFx, Ground(), Vector3.zero), order);
        }
    }
}
