using System.Collections.Generic;
using CBuilding.Heroes;
using UnityEngine;

namespace CBuilding.Level
{
    /// <summary>
    /// Local-only visual: every hero sprite gets a twin drawn with CTIS/XRaySilhouette (ZTest Greater), so heroes
    /// behind walls show as a flat translucent silhouette. No layer or gameplay changes; sits on the main camera.
    /// </summary>
    public sealed class HeroXRaySilhouette : MonoBehaviour
    {
        [SerializeField] private Material silhouetteMaterial;
        [SerializeField] private float rescanInterval = 0.5f;

        private readonly List<(SpriteRenderer src, SpriteRenderer twin)> pairs = new();
        private float nextScan;

        private void LateUpdate()
        {
            if (!silhouetteMaterial) return;
            if (Time.unscaledTime >= nextScan)
            {
                nextScan = Time.unscaledTime + rescanInterval;
                Scan();
            }
            for (int i = pairs.Count - 1; i >= 0; i--)
            {
                var (src, twin) = pairs[i];
                if (!src || !twin) { if (twin) Destroy(twin.gameObject); pairs.RemoveAt(i); continue; }
                twin.enabled = src.enabled && src.gameObject.activeInHierarchy;
                twin.sprite = src.sprite;
                twin.flipX = src.flipX;
                twin.flipY = src.flipY;
            }
        }

        private void Scan()
        {
            foreach (var hero in FindObjectsByType<BaseHero>(FindObjectsSortMode.None))
            foreach (var sr in hero.GetComponentsInChildren<SpriteRenderer>())
            {
                if (sr.sharedMaterial == silhouetteMaterial || pairs.Exists(p => p.src == sr)) continue;
                var go = new GameObject("XRay_Siluet");
                go.transform.SetParent(sr.transform, false);
                var twin = go.AddComponent<SpriteRenderer>();
                twin.sharedMaterial = silhouetteMaterial;
                twin.sortingLayerID = sr.sortingLayerID;
                twin.sortingOrder = sr.sortingOrder + 1;
                pairs.Add((sr, twin));
            }
        }

        private void OnDestroy()
        {
            foreach (var (_, twin) in pairs) if (twin) Destroy(twin.gameObject);
            pairs.Clear();
        }
    }
}
