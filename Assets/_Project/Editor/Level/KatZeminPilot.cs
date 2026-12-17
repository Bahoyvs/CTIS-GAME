using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Unity.Netcode;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace CBuilding.EditorTools.Level
{
    /// <summary>
    /// Kat_Zemin pilot: measurements, overlap checks, global lighting, navmesh and door checks.
    /// Geometry/detail optimisation lives in <see cref="LevelFloorOptimizer"/> (reusable for every floor).
    /// Undo for the whole pilot: <see cref="Revert"/> (originals on, Optimize_Gorsel off).
    /// </summary>
    public static class KatZeminPilot
    {
        public const string FloorName = "Kat_Zemin";
        public const string OptimizeRootName = "Optimize_Gorsel";
        private static readonly string[] WallGroups = { "Dis_Duvarlar", "Ic_Bolmeler" };
        private const string SlabGroup = "Zemin_Doseme";
        private static readonly string[] OtherFloors = { "Kat_Bodrum", "Kat_1", "Kat_2" };
        private static readonly Vector3 IsoOffset = new(-10f, 14f, -10f); // CinemachineFollow.FollowOffset on MainIsoCam

        public static string ReportDir => Path.Combine(Path.GetDirectoryName(Application.dataPath)!, "Docs", "Level", "KatZemin_Pilot");

        private static Transform Floor => GameObject.Find(FloorName)?.transform
            ?? throw new InvalidOperationException(FloorName + " not found in the open scene.");

        // ------------------------------------------------------------------ points

        public static List<(string name, Vector3 pos)> MeasurePoints()
        {
            Transform f = Floor;
            Vector3 SlabCenter(string n) => f.Find(SlabGroup + "/" + n).GetComponent<Renderer>().bounds.center;
            var wc = f.Find("Ic_Bolmeler").Cast<Transform>()
                .Where(t => t.name.StartsWith("D_WC_") && !t.name.Contains("UstOfis"))
                .Select(t => t.GetComponent<Collider>().bounds.center).ToList();
            Vector3 wcCenter = wc.Aggregate(Vector3.zero, (a, b) => a + b) / wc.Count;
            var pts = new List<(string, Vector3)>
            {
                ("AnaGaleri", SlabCenter("Zemin_D_OrtaGaleri_Dolgu")),
                ("DarKoridor", SlabCenter("Zemin_D_SolKoridor_Gecis")),
                ("WC_Blogu", wcCenter),
                ("GuneyGirisTupu", SlabCenter("Zemin_Gecis_GuneyTupKoridor")),
            };
            return pts.Select(p => (p.Item1, new Vector3(p.Item2.x, 0.5f, p.Item2.z))).ToList();
        }

        // ------------------------------------------------------------------ measure

        public static string Measure(string tag)
        {
            Directory.CreateDirectory(Path.Combine(ReportDir, "screens"));
            Camera cam = Camera.main;
            var brain = cam.GetComponent<Unity.Cinemachine.CinemachineBrain>();
            bool brainWas = brain && brain.enabled;
            if (brain) brain.enabled = false;
            Vector3 oldPos = cam.transform.position;
            Quaternion oldRot = cam.transform.rotation;
            RenderTexture oldRt = cam.targetTexture;
            var rt = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32);
            var tex = new Texture2D(1600, 900, TextureFormat.RGB24, false);
            var sb = new StringBuilder();
            sb.AppendLine($"| Nokta ({tag}) | Batches | SetPass | Tris | Verts | ShadowCasters | Render CPU ms | Diğer kat görünür renderer |");
            sb.AppendLine("|---|---|---|---|---|---|---|---|");
            try
            {
                cam.targetTexture = rt;
                foreach (var (name, p) in MeasurePoints())
                {
                    cam.transform.position = p + IsoOffset;
                    cam.transform.rotation = Quaternion.LookRotation(-IsoOffset.normalized, Vector3.up);
                    cam.Render(); // warm-up
                    double best = double.MaxValue;
                    for (int i = 0; i < 5; i++)
                    {
                        var sw = System.Diagnostics.Stopwatch.StartNew();
                        cam.Render();
                        sw.Stop();
                        best = Math.Min(best, sw.Elapsed.TotalMilliseconds);
                    }
                    int batches = UnityStats.drawCalls, setPass = UnityStats.setPassCalls, tris = UnityStats.triangles, verts = UnityStats.vertices, sc = UnityStats.shadowCasters;
                    RenderTexture.active = rt;
                    tex.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0);
                    tex.Apply();
                    RenderTexture.active = null;
                    File.WriteAllBytes(Path.Combine(ReportDir, "screens", $"{tag}_{name}.png"), tex.EncodeToPNG());
                    int otherVisible = CountOtherFloorRenderersInFrustum(cam);
                    sb.AppendLine($"| {name} | {batches} | {setPass} | {tris:N0} | {verts:N0} | {sc} | {best:F2} | {otherVisible} |");
                }
            }
            finally
            {
                cam.targetTexture = oldRt;
                cam.transform.SetPositionAndRotation(oldPos, oldRot);
                if (brain) brain.enabled = brainWas;
                rt.Release();
                Object.DestroyImmediate(rt);
                Object.DestroyImmediate(tex);
            }
            sb.AppendLine();
            sb.AppendLine(Counts(tag));
            return sb.ToString();
        }

        /// <summary>
        /// Deterministic per-point render estimate from the iso camera frustum (no GPU readback): drawn submeshes,
        /// triangles, distinct materials, shadow casters in range and realtime point lights touching the view.
        /// Used because editor Stats only update for a visible Game View. Ignores occlusion culling and batching.
        /// </summary>
        public static string EstimateVisible(Transform root, string tag, float far, float shadowDistance)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"| Nokta ({tag}) | Çizilen submesh (draw) | Tris | Görünür materyal | Gölge atan (menzilde) | Görünür realtime nokta ışık |");
            sb.AppendLine("|---|---|---|---|---|---|");
            Matrix4x4 proj = Matrix4x4.Ortho(-8f * 16f / 9f, 8f * 16f / 9f, -8f, 8f, 0.3f, far);
            var rends = root.GetComponentsInChildren<Renderer>().Where(r => r.enabled && r.gameObject.activeInHierarchy).ToList();
            var lights = root.GetComponentsInChildren<Light>().Where(l => l.enabled && l.type != LightType.Directional && l.lightmapBakeType != LightmapBakeType.Baked).ToList();
            foreach (var (name, p) in MeasurePoints())
            {
                Vector3 camPos = p + IsoOffset;
                Matrix4x4 view = Matrix4x4.TRS(camPos, Quaternion.LookRotation(-IsoOffset.normalized, Vector3.up), new Vector3(1, 1, -1)).inverse;
                Plane[] planes = GeometryUtility.CalculateFrustumPlanes(proj * view);
                int draws = 0, casters = 0;
                long tris = 0;
                var mats = new HashSet<Material>();
                foreach (var r in rends)
                {
                    if (GeometryUtility.TestPlanesAABB(planes, r.bounds))
                    {
                        var mf = r.GetComponent<MeshFilter>();
                        int subs = mf && mf.sharedMesh ? mf.sharedMesh.subMeshCount : 1;
                        draws += subs;
                        if (mf && mf.sharedMesh) for (int s = 0; s < subs; s++) tris += mf.sharedMesh.GetIndexCount(s) / 3;
                        foreach (var m in r.sharedMaterials) if (m) mats.Add(m);
                    }
                    if (r.shadowCastingMode != ShadowCastingMode.Off && r.bounds.SqrDistance(camPos) < shadowDistance * shadowDistance) casters++;
                }
                int lit = lights.Count(l => GeometryUtility.TestPlanesAABB(planes, new Bounds(l.transform.position, Vector3.one * l.range * 2f)));
                sb.AppendLine($"| {name} | {draws} | {tris:N0} | {mats.Count} | {casters} | {lit} |");
            }
            return sb.ToString();
        }

        private static int CountOtherFloorRenderersInFrustum(Camera cam)
        {
            Plane[] planes = GeometryUtility.CalculateFrustumPlanes(cam);
            int n = 0;
            foreach (string f in OtherFloors)
            {
                GameObject go = GameObject.Find(f);
                if (!go) continue;
                foreach (Renderer r in go.GetComponentsInChildren<Renderer>())
                    if (r.enabled && GeometryUtility.TestPlanesAABB(planes, r.bounds)) n++;
            }
            return n;
        }

        public static string Counts(string tag)
        {
            Transform f = Floor;
            Renderer[] rends = f.GetComponentsInChildren<Renderer>(true);
            var enabled = rends.Where(r => r.enabled && r.gameObject.activeInHierarchy).ToArray();
            var mats = new HashSet<Material>(enabled.SelectMany(r => r.sharedMaterials).Where(m => m));
            var meshes = new HashSet<Mesh>(enabled.Select(r => r.GetComponent<MeshFilter>()).Where(m => m && m.sharedMesh).Select(m => m.sharedMesh));
            long meshBytes = meshes.Sum(m => UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(m));
            long tris = enabled.Select(r => r.GetComponent<MeshFilter>()).Where(m => m && m.sharedMesh).Sum(m => (long)m.sharedMesh.triangles.Length / 3);
            int casters = enabled.Count(r => r.shadowCastingMode != ShadowCastingMode.Off);
            int statics = enabled.Count(r => GameObjectUtility.GetStaticEditorFlags(r.gameObject) != 0);
            int rtLights = f.GetComponentsInChildren<Light>().Count(l => l.enabled && l.lightmapBakeType != LightmapBakeType.Baked);
            return $"| Sayım ({tag}) | Değer |\n|---|---|\n" +
                   $"| GameObject | {f.GetComponentsInChildren<Transform>(true).Length} |\n" +
                   $"| Renderer (toplam / çizilen) | {rends.Length} / {enabled.Length} |\n" +
                   $"| Collider | {f.GetComponentsInChildren<Collider>(true).Length} |\n" +
                   $"| Çizilen materyal | {mats.Count} |\n" +
                   $"| Shader | {string.Join(", ", mats.Select(m => m.shader.name).Distinct())} |\n" +
                   $"| Gölge atan renderer | {casters} |\n" +
                   $"| Static flag'li çizilen renderer | {statics} |\n" +
                   $"| Toplam tris (çizilen) | {tris:N0} |\n" +
                   $"| Benzersiz mesh / bellek | {meshes.Count} / {meshBytes / 1024f / 1024f:F2} MB |\n" +
                   $"| Realtime/Mixed ışık (kat içi) | {rtLights} |\n";
        }

        // ------------------------------------------------------------------ checks

        public struct CheckResult
        {
            public int slabOverlaps, parallelWallOverlaps, wallHits, trigOverlaps;
            public List<string> details;
            public bool AllZero => slabOverlaps == 0 && parallelWallOverlaps == 0 && wallHits == 0 && trigOverlaps == 0;
            public override string ToString() =>
                $"slabOverlaps={slabOverlaps} parallelWallOverlaps={parallelWallOverlaps} wallHits={wallHits} trigOverlaps={trigOverlaps}" +
                (details.Count > 0 ? "\n  " + string.Join("\n  ", details.Take(30)) : "");
        }

        /// <summary>
        /// The four overlap checks. Definitions (the original check code is not in the repo, see __SORU__):
        /// slabOverlaps: floor slab pairs whose boxes overlap with positive XZ area.
        /// parallelWallOverlaps: wall pairs with the same long axis whose boxes overlap with positive volume.
        /// wallHits: spawn points whose Test_Hero capsule (r 0.17, h 0.96) touches a wall, plus transition triggers that a wall pierces.
        /// trigOverlaps: transition trigger pairs that overlap, plus spawn points standing inside a transition trigger.
        /// </summary>
        public static CheckResult RunChecks()
        {
            const float eps = 1e-3f;
            Transform f = Floor;
            var res = new CheckResult { details = new List<string>() };
            var slabs = f.Find(SlabGroup).GetComponentsInChildren<BoxCollider>(true).Where(c => !c.isTrigger).ToList();
            var walls = WallGroups.SelectMany(g => f.Find(g).GetComponentsInChildren<BoxCollider>(true)).Where(c => !c.isTrigger).ToList();
            var gecis = f.Find("Kat_Gecis_Noktalari");
            var triggers = gecis.GetComponentsInChildren<BoxCollider>(true).Where(c => c.isTrigger).ToList();
            var spawns = gecis.GetComponentsInChildren<Transform>(true).Where(t => t.parent && t.parent.name.StartsWith("SpawnPoints_") ).ToList();

            for (int i = 0; i < slabs.Count; i++)
            for (int j = i + 1; j < slabs.Count; j++)
            {
                Bounds a = slabs[i].bounds, b = slabs[j].bounds;
                float ox = Mathf.Min(a.max.x, b.max.x) - Mathf.Max(a.min.x, b.min.x);
                float oz = Mathf.Min(a.max.z, b.max.z) - Mathf.Max(a.min.z, b.min.z);
                float oy = Mathf.Min(a.max.y, b.max.y) - Mathf.Max(a.min.y, b.min.y);
                if (ox > eps && oz > eps && oy > -eps) { res.slabOverlaps++; res.details.Add($"slab {slabs[i].name} x {slabs[j].name}"); }
            }

            for (int i = 0; i < walls.Count; i++)
            for (int j = i + 1; j < walls.Count; j++)
            {
                Bounds a = walls[i].bounds, b = walls[j].bounds;
                if ((a.size.x > a.size.z) != (b.size.x > b.size.z)) continue;
                Vector3 o = Vector3.Min(a.max, b.max) - Vector3.Max(a.min, b.min);
                // corner joint: collinear walls may overlap by up to half a wall thickness (D_Dis_KB_Giris_Esigi / D_Dis_SolKanat_Kose: 0.155 m)
                float along = a.size.x > a.size.z ? o.x : o.z;
                float halfThick = 0.5f * Mathf.Max(Mathf.Min(a.size.x, a.size.z), Mathf.Min(b.size.x, b.size.z));
                if (along <= halfThick + eps) continue;
                if (o.x > eps && o.y > eps && o.z > eps) { res.parallelWallOverlaps++; res.details.Add($"wall {walls[i].name} x {walls[j].name}"); }
            }

            foreach (Transform s in spawns)
            {
                var cap = new Bounds(s.position + Vector3.up * 0.48f, new Vector3(0.34f, 0.96f, 0.34f));
                cap.center = new Vector3(cap.center.x, Mathf.Max(cap.center.y, 0.5f), cap.center.z);
                foreach (var w in walls)
                    if (Intersects(w.bounds, cap, eps)) { res.wallHits++; res.details.Add($"spawn {s.parent.name}/{s.name} hits {w.name}"); }
            }
            foreach (var t in triggers)
            foreach (var w in walls)
            {
                // a wall merely touching the trigger edge is fine; flag only real penetration
                if (Intersects(w.bounds, t.bounds, 0.05f)) { res.wallHits++; res.details.Add($"trigger {t.name} pierced by {w.name}"); }
            }

            for (int i = 0; i < triggers.Count; i++)
            for (int j = i + 1; j < triggers.Count; j++)
                if (Intersects(triggers[i].bounds, triggers[j].bounds, eps)) { res.trigOverlaps++; res.details.Add($"trigger {triggers[i].name} x {triggers[j].name}"); }
            foreach (Transform s in spawns)
            foreach (var t in triggers)
                if (t.bounds.Contains(s.position) || t.bounds.Contains(s.position + Vector3.up * 0.5f)) { res.trigOverlaps++; res.details.Add($"spawn {s.parent.name}/{s.name} inside {t.name}"); }
            return res;
        }

        private static bool Intersects(Bounds a, Bounds b, float eps)
        {
            Vector3 o = Vector3.Min(a.max, b.max) - Vector3.Max(a.min, b.min);
            return o.x > eps && o.y > eps && o.z > eps;
        }

        // ------------------------------------------------------------------ v2: original look, chunks via LevelFloorOptimizer

        /// <summary>Whole-pilot undo: originals back on, generated geometry off.</summary>
        [MenuItem("CTIS/Kat_Zemin Pilot/Gorseli Geri Al (orijinal duvar+doseme)")]
        public static void RevertMenu() => Debug.Log(Revert());

        [MenuItem("CTIS/Kat_Zemin Pilot/Cakisma Kontrolleri")]
        public static void ChecksMenu() => Debug.Log(RunChecks().ToString());

        public static string Revert() => LevelFloorOptimizer.Revert(Floor);

        public static string ApplyCameraAndShadowBudget(float far, float shadowDistance, int cascades)
        {
            var sb = new StringBuilder();
            Camera cam = Camera.main;
            Undo.RecordObject(cam, "far clip");
            cam.farClipPlane = far;
            sb.Append($"MainCamera far={far} ");
            foreach (var cc in Object.FindObjectsByType<Unity.Cinemachine.CinemachineCamera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var lens = cc.Lens;
                lens.FarClipPlane = far;
                cc.Lens = lens;
                EditorUtility.SetDirty(cc);
                sb.Append($"{cc.name.Trim()} far={far} ");
            }
            var urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (urp)
            {
                urp.shadowDistance = shadowDistance;
                urp.shadowCascadeCount = cascades;
                EditorUtility.SetDirty(urp);
                sb.Append($"URP {urp.name} shadowDistance={shadowDistance} cascades={cascades}");
            }
            EditorSceneManager.MarkSceneDirty(cam.gameObject.scene);
            return sb.ToString();
        }

        public static string StartOcclusionBake()
        {
            StaticOcclusionCulling.smallestOccluder = 3f;
            StaticOcclusionCulling.smallestHole = 0.25f;
            StaticOcclusionCulling.backfaceThreshold = 100f;
            return StaticOcclusionCulling.GenerateInBackground() ? "occlusion bake started" : "occlusion bake failed to start";
        }

        // ------------------------------------------------------------------ lighting & atmosphere (v2)

        private const string RenderingDir = "Assets/_Project/Art/Rendering/Level";

        /// <summary>
        /// One realtime soft sun + trilight ambient, nothing baked, no fog, near-neutral grade.
        /// Scene-wide: RenderSettings and the Global Volume are shared by every floor in GameScene.
        /// </summary>
        public static string SetupGlobalLighting()
        {
            Transform f = Floor;
            var sb = new StringBuilder();

            // 1. floor point lights parked, not deleted
            Transform det = f.Find("Detaylandirma");
            Transform park = det.Find("_DevreDisi_Isiklar") ?? new GameObject("_DevreDisi_Isiklar").transform;
            park.SetParent(det, false);
            int parked = 0;
            foreach (Light l in f.GetComponentsInChildren<Light>(true).Where(l => l.type != LightType.Directional && !l.transform.IsChildOf(park)).ToList())
            {
                var go = l.gameObject;
                go.transform.SetParent(park, true);
                parked++;
            }
            park.gameObject.SetActive(false);
            Transform shafts = f.Find(OptimizeRootName + "/Isik_Huzmeleri");
            if (shafts) shafts.gameObject.SetActive(false);
            Transform probes = f.Find(OptimizeRootName + "/LightProbes");
            if (probes) Object.DestroyImmediate(probes.gameObject);
            sb.Append($"parkedLights={parked} (+{park.GetComponentsInChildren<Light>(true).Length - parked} already) shafts=off probes=removed | ");

            // 2. no baked data
            Lightmapping.Clear();
            Lightmapping.ClearLightingDataAsset();
            var ls = Lightmapping.lightingSettings;
            if (ls) { ls.bakedGI = false; ls.realtimeGI = false; EditorUtility.SetDirty(ls); }

            // 3. one sun
            foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(l => l.type == LightType.Directional))
            {
                l.lightmapBakeType = LightmapBakeType.Realtime;
                l.useColorTemperature = false;
                l.color = Hex("F5F7FA");
                l.intensity = 1.1f;
                l.shadows = LightShadows.Soft;
                l.shadowStrength = 0.5f;
                EditorUtility.SetDirty(l);
                sb.Append($"sun={l.name} ");
            }

            // 4. ambient + fog
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Hex("C8D4DC");
            RenderSettings.ambientEquatorColor = Hex("A0ABB2");
            RenderSettings.ambientGroundColor = Hex("6E757C");
            RenderSettings.ambientIntensity = 1f;
            RenderSettings.fog = false;

            // 5. grade
            var vol = Object.FindObjectsByType<Volume>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(v => v.isGlobal);
            if (vol && vol.sharedProfile)
            {
                var prof = vol.sharedProfile;
                T Get<T>() where T : VolumeComponent => prof.TryGet(out T t) ? t : (T)AddComp<T>(prof);
                var bloom = Get<Bloom>();
                bloom.active = true; bloom.threshold.Override(1.0f); bloom.intensity.Override(0.12f); bloom.scatter.Override(0.5f);
                var vig = Get<Vignette>();
                vig.active = true; vig.intensity.Override(0.10f); vig.smoothness.Override(0.4f); vig.color.Override(Color.black);
                var ca = Get<ColorAdjustments>();
                ca.active = true; ca.saturation.Override(0f); ca.contrast.Override(3f); ca.colorFilter.Override(Color.white); ca.postExposure.Override(-1f); // trilight + sun alone is ~60% brighter than the old point-lit look: pull back to ONCE level
                var tm = Get<Tonemapping>();
                tm.active = true; tm.mode.Override(TonemappingMode.Neutral);
                EditorUtility.SetDirty(prof);
                AssetDatabase.SaveAssets();
                sb.Append($"volume={AssetDatabase.GetAssetPath(prof)}");
            }
            EditorSceneManager.MarkSceneDirty(f.gameObject.scene);
            return sb.ToString();
        }

        private static Color Hex(string h) => ColorUtility.TryParseHtmlString("#" + h, out Color c) ? c : Color.magenta;

        private static VolumeComponent AddComp<T>(VolumeProfile prof) where T : VolumeComponent
        {
            var c = prof.Add<T>(true);
            c.name = typeof(T).Name;
            AssetDatabase.AddObjectToAsset(c, prof);
            return c;
        }

        // ------------------------------------------------------------------ navmesh (phase 6)

        /// <summary>
        /// Kat_Zemin's NavMeshSurface had no data and collected render meshes of the slabs only (walls ignored).
        /// Bake it from colliders inside a volume around this floor, so walls cut the mesh and other floors stay out.
        /// </summary>
        public static string BakeNavMesh()
        {
            Transform f = Floor;
            var surface = f.Find(SlabGroup).GetComponent<Unity.AI.Navigation.NavMeshSurface>();
            var all = f.GetComponentsInChildren<Collider>(true).Where(c => !c.isTrigger).Select(c => c.bounds).ToList();
            Bounds b = all[0];
            foreach (var x in all) b.Encapsulate(x);
            Transform st = surface.transform;
            surface.useGeometry = UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;
            surface.collectObjects = Unity.AI.Navigation.CollectObjects.Volume;
            surface.center = st.InverseTransformPoint(new Vector3(b.center.x, 1f, b.center.z));
            surface.size = new Vector3(b.size.x + 2f, 4f, b.size.z + 2f);
            EditorUtility.SetDirty(surface);
            Unity.AI.Navigation.Editor.NavMeshAssetManager.instance.StartBakingSurfaces(new Object[] { surface });
            EditorSceneManager.MarkSceneDirty(f.gameObject.scene);
            return $"navmesh bake started: volume center={surface.center} size={surface.size}";
        }

        /// <summary>Agent path through every 1.705 m door: from 1.2 m on one side to 1.2 m on the other.</summary>
        public static string VerifyNavMeshDoors()
        {
            Transform f = Floor;
            var walls = WallGroups.SelectMany(g => f.Find(g).GetComponentsInChildren<BoxCollider>(true)).Where(c => !c.isTrigger).ToList();
            int doors = 0, ok = 0;
            var fails = new List<string>();
            var path = new UnityEngine.AI.NavMeshPath();
            for (int i = 0; i < walls.Count; i++)
            for (int j = i + 1; j < walls.Count; j++)
            {
                Bounds a = walls[i].bounds, c = walls[j].bounds;
                bool ax = a.size.x > a.size.z;
                if (ax != (c.size.x > c.size.z)) continue;
                Vector3 center, normal;
                if (ax)
                {
                    if (Mathf.Abs(a.center.z - c.center.z) > 0.05f) continue;
                    Bounds l = a.max.x < c.min.x ? a : c, r = a.max.x < c.min.x ? c : a;
                    if (Mathf.Abs(r.min.x - l.max.x - 1.705f) > 0.01f) continue;
                    center = new Vector3((l.max.x + r.min.x) * 0.5f, f.position.y, a.center.z); normal = Vector3.forward;
                }
                else
                {
                    if (Mathf.Abs(a.center.x - c.center.x) > 0.05f) continue;
                    Bounds l = a.max.z < c.min.z ? a : c, r = a.max.z < c.min.z ? c : a;
                    if (Mathf.Abs(r.min.z - l.max.z - 1.705f) > 0.01f) continue;
                    center = new Vector3(a.center.x, f.position.y, (l.max.z + r.min.z) * 0.5f); normal = Vector3.right;
                }
                doors++;
                bool good = UnityEngine.AI.NavMesh.SamplePosition(center - normal * 1.2f, out var h0, 0.6f, UnityEngine.AI.NavMesh.AllAreas)
                            && UnityEngine.AI.NavMesh.SamplePosition(center + normal * 1.2f, out var h1, 0.6f, UnityEngine.AI.NavMesh.AllAreas)
                            && UnityEngine.AI.NavMesh.CalculatePath(h0.position, h1.position, UnityEngine.AI.NavMesh.AllAreas, path)
                            && path.status == UnityEngine.AI.NavMeshPathStatus.PathComplete
                            && PathLength(path) < 4f; // straight through, not around the building
                if (good) ok++; else fails.Add($"{walls[i].name}|{walls[j].name} @ {center}");
            }
            return $"navmesh doors passable {ok}/{doors}" + (fails.Count > 0 ? "\n  " + string.Join("\n  ", fails) : "");
        }

        private static float PathLength(UnityEngine.AI.NavMeshPath p)
        {
            float len = 0;
            for (int i = 1; i < p.corners.Length; i++) len += Vector3.Distance(p.corners[i - 1], p.corners[i]);
            return len;
        }

        public static string SaveScene()
        {
            var scene = Floor.gameObject.scene;
            return EditorSceneManager.SaveScene(scene) ? "saved " + scene.path : "SAVE FAILED";
        }
    }
}
