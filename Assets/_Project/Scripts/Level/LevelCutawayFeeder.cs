using System.Collections.Generic;
using CBuilding.Heroes;
using UnityEngine;

namespace CBuilding.Level
{
    /// <summary>
    /// Feeds up to 4 hero positions to the CTIS/LevelLowPoly shader as globals so walls between the
    /// camera and a hero are dithered away. Purely local and visual: reads already-synced transforms,
    /// sends nothing over the network. Put it on the rendering camera.
    /// </summary>
    [DisallowMultipleComponent]
    public class LevelCutawayFeeder : MonoBehaviour
    {
        private const int MaxPlayers = 4;

        private static readonly int PlayerPosId = Shader.PropertyToID("_CTIS_PlayerPos");
        private static readonly int PlayerCountId = Shader.PropertyToID("_CTIS_PlayerCount");
        private static readonly int CutRadiusId = Shader.PropertyToID("_CTIS_CutRadius");
        private static readonly int CutSoftnessId = Shader.PropertyToID("_CTIS_CutSoftness");
        private static readonly int CutStrengthId = Shader.PropertyToID("_CTIS_CutStrength");
        private static readonly int CutDepthBiasId = Shader.PropertyToID("_CTIS_CutDepthBias");

        [Tooltip("Screen-space hole radius around each hero, in metres (ortho view units).")]
        [SerializeField] private float cutRadius = 2.2f;
        [SerializeField] private float cutSoftness = 0.8f;
        [Tooltip("1 = fully removed, lower keeps a faint dithered ghost of the wall.")]
        [Range(0f, 1f)] [SerializeField] private float cutStrength = 0.9f;
        [Tooltip("Walls must be at least this much closer to the camera than the hero to be cut.")]
        [SerializeField] private float depthBias = 0.5f;
        [Tooltip("Hero pivot is at the feet; aim the cut at the body centre.")]
        [SerializeField] private float heightOffset = 0.6f;
        [SerializeField] private float refreshInterval = 0.5f;

        private readonly Vector4[] positions = new Vector4[MaxPlayers];
        private readonly List<BaseHero> heroes = new();
        private float nextRefresh;

        private void OnEnable()
        {
            Shader.SetGlobalFloat(CutSoftnessId, cutSoftness);
            Shader.SetGlobalFloat(CutStrengthId, cutStrength);
            Shader.SetGlobalFloat(CutDepthBiasId, depthBias);
        }

        private void OnDisable()
        {
            Shader.SetGlobalFloat(CutRadiusId, 0f);
            Shader.SetGlobalFloat(PlayerCountId, 0f);
        }

        private void LateUpdate()
        {
            if (Time.unscaledTime >= nextRefresh)
            {
                nextRefresh = Time.unscaledTime + refreshInterval;
                heroes.Clear();
                heroes.AddRange(FindObjectsByType<BaseHero>(FindObjectsSortMode.None));
                // Local hero first so it always gets a slot when more than 4 exist.
                heroes.Sort((a, b) => b.IsOwner.CompareTo(a.IsOwner));
            }

            int count = 0;
            foreach (BaseHero hero in heroes)
            {
                if (count == MaxPlayers) break;
                if (hero == null || !hero.isActiveAndEnabled) continue;
                Vector3 p = hero.transform.position + Vector3.up * heightOffset;
                positions[count++] = new Vector4(p.x, p.y, p.z, 1f);
            }
            for (int i = count; i < MaxPlayers; i++) positions[i] = Vector4.zero;

            Shader.SetGlobalVectorArray(PlayerPosId, positions);
            Shader.SetGlobalFloat(PlayerCountId, count);
            Shader.SetGlobalFloat(CutRadiusId, count > 0 ? cutRadius : 0f);
            Shader.SetGlobalFloat(CutSoftnessId, cutSoftness);
            Shader.SetGlobalFloat(CutStrengthId, cutStrength);
            Shader.SetGlobalFloat(CutDepthBiasId, depthBias);
        }
    }
}
