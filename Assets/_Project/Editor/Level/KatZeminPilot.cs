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
    /// Kat_Zemin pilot: audit, overlap checks, palette, chunk combine, lighting setup.
    /// Never moves or deletes level geometry: originals only get their MeshRenderer switched off.
    /// Undo for the whole pilot: <see cref="Revert"/> (originals on, Optimize_Gorsel off).
    /// </summary>
    public static class KatZeminPilot
    {
        public const string FloorName = "Kat_Zemin";
        public const string OptimizeRootName = "Optimize_Gorsel";
        private const string GeneratedDir = "Assets/_Project/Generated/Level/Kat_Zemin";
        private const string PaletteDir = "Assets/_Project/Art/Materials/Level/Palette";
        private const string ShaderName = "CTIS/LevelLowPoly";
        private const float CellSize = 28f;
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

        // ------------------------------------------------------------------ palette (phase 2)

        public enum Slot { DisDuvar, IcBolme, IcBolmeWC, ZeminKoridor, ZeminOda, ZeminWC, ZeminMerdiven, KapiCerceve, Aksan, Isik_Saft }

        // Desaturated, near-monochrome nightmare palette. Floors darker than walls; corridor/room/WC split by value.
        private static readonly Dictionary<Slot, (Color col, float top, float foot, bool cut, bool floor)> PaletteDef = new()
        {
            { Slot.DisDuvar,      (Hex("6B6F72"), 1.55f, 0.40f, true,  false) },
            { Slot.IcBolme,       (Hex("989A96"), 1.35f, 0.35f, true,  false) },
            { Slot.IcBolmeWC,     (Hex("A3ADAE"), 1.30f, 0.35f, true,  false) },
            { Slot.ZeminKoridor,  (Hex("45484A"), 1.00f, 0.00f, false, true) },
            { Slot.ZeminOda,      (Hex("5D5B56"), 1.00f, 0.00f, false, true) },
            { Slot.ZeminWC,       (Hex("6A7476"), 1.00f, 0.00f, false, true) },
            { Slot.ZeminMerdiven, (Hex("38393B"), 1.00f, 0.00f, false, true) },
            { Slot.KapiCerceve,   (Hex("4E2B2A"), 1.40f, 0.20f, false, false) },
            { Slot.Aksan,         (Hex("8A3B32"), 1.30f, 0.20f, false, false) },
        };

        private static Color Hex(string h) => ColorUtility.TryParseHtmlString("#" + h, out Color c) ? c : Color.magenta;

        public static Dictionary<Slot, Material> EnsurePalette()
        {
            Directory.CreateDirectory(PaletteDir);
            Shader sh = Shader.Find(ShaderName) ?? throw new InvalidOperationException(ShaderName + " missing or failed to compile.");
            var result = new Dictionary<Slot, Material>();
            foreach (var kv in PaletteDef)
            {
                string path = $"{PaletteDir}/M_Lvl_{kv.Key}.mat";
                var m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (!m) { m = new Material(sh); AssetDatabase.CreateAsset(m, path); }
                m.shader = sh;
                m.SetColor("_BaseColor", kv.Value.col);
                m.SetFloat("_TopLighten", kv.Value.top);
                m.SetFloat("_BaseDarkAmount", kv.Value.foot);
                m.SetFloat("_BaseDarkHeight", 0.45f);
                m.SetFloat("_FloorY", Floor.position.y);
                m.SetFloat("_Cutaway", kv.Value.cut ? 1f : 0f);
                m.SetFloat("_CutMinHeight", 0.12f);
                // floors pushed back in depth: anything coplanar lying on them (frames, mats) wins the depth test
                m.SetFloat("_OffsetFactor", kv.Value.floor ? 1f : 0f);
                m.SetFloat("_OffsetUnits", kv.Value.floor ? 1f : 0f);
                m.enableInstancing = false;
                EditorUtility.SetDirty(m);
                result[kv.Key] = m;
            }
            AssetDatabase.SaveAssets();
            return result;
        }

        public static Slot SlotForWall(Transform t, string group)
        {
            if (group == "Dis_Duvarlar") return Slot.DisDuvar;
            return t.name.Contains("_WC_") && !t.name.Contains("UstOfis") ? Slot.IcBolmeWC : Slot.IcBolme;
        }

        public static Slot SlotForSlab(string n)
        {
            if (n.Contains("WC")) return Slot.ZeminWC;
            if (n.Contains("Merdiven") || n.Contains("Merd0") || n.Contains("Sahanlik")) return Slot.ZeminMerdiven;
            if (n.Contains("Kafeterya") || n.Contains("SaglikMerkezi") || n.Contains("DoguKanat")) return Slot.ZeminOda;
            return Slot.ZeminKoridor;
        }

        // ------------------------------------------------------------------ combine (phase 4)

        public static string BuildChunks()
        {
            Transform f = Floor;
            var pal = EnsurePalette();
            Directory.CreateDirectory(GeneratedDir);

            Transform opt = f.Find(OptimizeRootName);
            if (opt) Object.DestroyImmediate(opt.gameObject);
            opt = new GameObject(OptimizeRootName).transform;
            opt.SetParent(f, false);

            // (cellKey, isFloor) -> material -> triangles
            var buckets = new Dictionary<(Vector2Int cell, bool floor), Dictionary<Material, MeshBuilder>>();
            var sources = new List<MeshRenderer>();

            void Add(MeshRenderer r, Material m, bool isFloor)
            {
                var mf = r.GetComponent<MeshFilter>();
                if (!mf || !mf.sharedMesh) return;
                Vector3 lc = f.InverseTransformPoint(r.bounds.center);
                var cell = new Vector2Int(Mathf.FloorToInt(lc.x / CellSize), Mathf.FloorToInt(-lc.z / CellSize));
                var key = (cell, isFloor);
                if (!buckets.TryGetValue(key, out var byMat)) buckets[key] = byMat = new Dictionary<Material, MeshBuilder>();
                if (!byMat.TryGetValue(m, out var mb)) byMat[m] = mb = new MeshBuilder();
                mb.Append(mf.sharedMesh, f.worldToLocalMatrix * r.localToWorldMatrix);
                sources.Add(r);
            }

            foreach (string g in WallGroups)
                foreach (MeshRenderer r in f.Find(g).GetComponentsInChildren<MeshRenderer>(true))
                    if (r.enabled || r.GetComponent<Collider>()) Add(r, pal[SlotForWall(r.transform, g)], false);
            foreach (MeshRenderer r in f.Find(SlabGroup).GetComponentsInChildren<MeshRenderer>(true))
                Add(r, pal[SlotForSlab(r.name)], true);

            // stale chunk meshes from a previous run
            foreach (string guid in AssetDatabase.FindAssets("t:Mesh", new[] { GeneratedDir }))
                AssetDatabase.DeleteAsset(AssetDatabase.GUIDToAssetPath(guid));

            int chunkCount = 0, rendererCount = 0;
            long tris = 0;
            foreach (var group in buckets.GroupBy(b => b.Key.cell).OrderBy(g => g.Key.x).ThenBy(g => g.Key.y))
            {
                string chunkName = $"Chunk_{group.Key.x:D2}_{group.Key.y:D2}";
                var chunk = new GameObject(chunkName).transform;
                chunk.SetParent(opt, false);
                chunkCount++;
                foreach (var part in group)
                {
                    string partName = part.Key.floor ? "Doseme" : "Duvarlar";
                    var mats = part.Value.Keys.ToArray();
                    var mesh = MeshBuilder.Combine(part.Value.Values.ToArray(), $"{FloorName}_{chunkName}_{partName}");
                    Unwrapping.GenerateSecondaryUVSet(mesh);
                    mesh.UploadMeshData(false);
                    AssetDatabase.CreateAsset(mesh, $"{GeneratedDir}/{chunkName}_{partName}.asset");
                    tris += mesh.triangles.Length / 3;

                    var go = new GameObject(partName);
                    go.transform.SetParent(chunk, false);
                    go.AddComponent<MeshFilter>().sharedMesh = mesh;
                    var mr = go.AddComponent<MeshRenderer>();
                    mr.sharedMaterials = mats;
                    mr.shadowCastingMode = part.Key.floor ? ShadowCastingMode.Off : ShadowCastingMode.On;
                    mr.receiveGI = ReceiveGI.Lightmaps;
                    GameObjectUtility.SetStaticEditorFlags(go,
                        StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic |
                        StaticEditorFlags.OccludeeStatic | StaticEditorFlags.ReflectionProbeStatic);
                    rendererCount++;
                }
            }

            foreach (var r in sources) r.enabled = false; // colliders untouched
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(f.gameObject.scene);
            return $"chunks={chunkCount} renderers={rendererCount} tris={tris:N0} sourcesDisabled={sources.Count}";
        }

        /// <summary>Whole-pilot undo: originals back on, generated geometry off.</summary>
        [MenuItem("CTIS/Kat_Zemin Pilot/Gorseli Geri Al (orijinal duvar+doseme)")]
        public static void RevertMenu() => Debug.Log(Revert());

        [MenuItem("CTIS/Kat_Zemin Pilot/Cakisma Kontrolleri")]
        public static void ChecksMenu() => Debug.Log(RunChecks().ToString());

        public static string Revert()
        {
            Transform f = Floor;
            int n = 0;
            foreach (string g in WallGroups.Append(SlabGroup))
                foreach (MeshRenderer r in f.Find(g).GetComponentsInChildren<MeshRenderer>(true)) { r.enabled = true; n++; }
            Transform opt = f.Find(OptimizeRootName);
            if (opt) opt.gameObject.SetActive(false);
            EditorSceneManager.MarkSceneDirty(f.gameObject.scene);
            return $"re-enabled {n} renderers, {OptimizeRootName} off";
        }

        private sealed class MeshBuilder
        {
            public readonly List<Vector3> V = new();
            public readonly List<Vector3> N = new();
            public readonly List<Vector2> UV = new();
            public readonly List<int> I = new();

            public void Append(Mesh src, Matrix4x4 m)
            {
                Vector3[] v = src.vertices, n = src.normals;
                Vector2[] uv = src.uv;
                int[] tri = src.triangles;
                Matrix4x4 nm = m.inverse.transpose;
                var map = new Dictionary<int, int>();
                for (int t = 0; t < tri.Length; t += 3)
                {
                    Vector3 fn = nm.MultiplyVector(n[tri[t]]).normalized;
                    if (fn.y < -0.9f) continue; // bottom faces are never seen from the iso camera
                    for (int k = 0; k < 3; k++)
                    {
                        int s = tri[t + k];
                        if (!map.TryGetValue(s, out int d))
                        {
                            d = V.Count;
                            map[s] = d;
                            V.Add(m.MultiplyPoint3x4(v[s]));
                            N.Add(nm.MultiplyVector(n[s]).normalized);
                            UV.Add(uv.Length > s ? uv[s] : Vector2.zero);
                        }
                        I.Add(d);
                    }
                }
            }

            public static Mesh Combine(MeshBuilder[] parts, string name)
            {
                var mesh = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>();
                var subs = new List<int[]>();
                foreach (var p in parts)
                {
                    int baseV = v.Count;
                    v.AddRange(p.V); n.AddRange(p.N); uv.AddRange(p.UV);
                    subs.Add(p.I.Select(i => i + baseV).ToArray());
                }
                mesh.SetVertices(v);
                mesh.SetNormals(n);
                mesh.SetUVs(0, uv);
                mesh.subMeshCount = subs.Count;
                for (int i = 0; i < subs.Count; i++) mesh.SetTriangles(subs[i], i, false);
                mesh.RecalculateBounds();
                return mesh;
            }
        }

        // ------------------------------------------------------------------ static flags / shadows (phase 4)

        public static string ApplyDressingFlagsAndShadows()
        {
            Transform f = Floor;
            Transform det = f.Find("Detaylandirma");
            int statics = 0, skipped = 0, shadowOff = 0;
            foreach (MeshRenderer r in det.GetComponentsInChildren<MeshRenderer>(true))
            {
                bool dynamic = r.GetComponentsInParent<Component>(true).Any(c =>
                    c is NetworkObject || c is Animator || c is Rigidbody || c is Light ||
                    (c is MonoBehaviour mb && mb.GetType().Namespace != null && mb.GetType().Namespace.StartsWith("CBuilding")));
                if (dynamic) { skipped++; continue; }
                GameObjectUtility.SetStaticEditorFlags(r.gameObject,
                    StaticEditorFlags.OccludeeStatic | StaticEditorFlags.BatchingStatic | StaticEditorFlags.ReflectionProbeStatic);
                r.receiveGI = ReceiveGI.LightProbes;
                statics++;
                Vector3 s = r.bounds.size;
                if (r.shadowCastingMode != ShadowCastingMode.Off && (Mathf.Max(s.x, s.y, s.z) < 0.6f || s.y < 0.15f || r.bounds.min.y > 2.05f))
                {
                    r.shadowCastingMode = ShadowCastingMode.Off;
                    shadowOff++;
                }
            }
            // stair visuals: static, untouched materials (colour code)
            foreach (MeshRenderer r in f.Find("Merdiven_Cekirdekleri").GetComponentsInChildren<MeshRenderer>(true))
                GameObjectUtility.SetStaticEditorFlags(r.gameObject, StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic | StaticEditorFlags.ReflectionProbeStatic);
            EditorSceneManager.MarkSceneDirty(f.gameObject.scene);
            return $"dressing static={statics} skippedDynamic={skipped} shadowOff={shadowOff}";
        }

        public static string ApplyDoorFramePalette()
        {
            var pal = EnsurePalette();
            Transform frames = Floor.Find("Detaylandirma/Kapi_Ve_Pencereler/Bordo_Kapi_Kasalari");
            int n = 0;
            foreach (MeshRenderer r in frames.GetComponentsInChildren<MeshRenderer>(true))
            {
                // only the frame itself (jambs + lintel); leaves, handles, vents and signs keep their materials
                if (!r.name.StartsWith("Sove_") && !r.name.StartsWith("Ust_Lento")) continue;
                r.sharedMaterials = Enumerable.Repeat(pal[Slot.KapiCerceve], r.sharedMaterials.Length).ToArray();
                n++;
            }
            EditorSceneManager.MarkSceneDirty(frames.gameObject.scene);
            return $"door frames recoloured={n}";
        }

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

        // ------------------------------------------------------------------ lighting & atmosphere (phase 5)

        private const string RenderingDir = "Assets/_Project/Art/Rendering/Level";

        /// <summary>One soft mixed sun, all floor point lights baked, GPU lightmapper settings. Call BakeLighting() after.</summary>
        public static string SetupLights()
        {
            Transform f = Floor;
            int baked = 0;
            foreach (Light l in f.GetComponentsInChildren<Light>(true))
            {
                if (l.type == LightType.Directional) continue;
                l.lightmapBakeType = LightmapBakeType.Baked;
                l.shadows = LightShadows.Soft; // baked shadows cost nothing at runtime
                l.shapeRadius = 0.15f;
                baked++;
            }
            int suns = 0;
            foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(l => l.type == LightType.Directional))
            {
                l.lightmapBakeType = LightmapBakeType.Mixed;
                l.shadows = LightShadows.Soft;
                suns++;
            }

            Directory.CreateDirectory(RenderingDir);
            string lsPath = RenderingDir + "/GameScene_Lighting.lighting";
            var ls = AssetDatabase.LoadAssetAtPath<LightingSettings>(lsPath);
            if (!ls) { ls = new LightingSettings { name = "GameScene_Lighting" }; AssetDatabase.CreateAsset(ls, lsPath); }
            ls.bakedGI = true;
            ls.realtimeGI = false;
            ls.lightmapper = LightingSettings.Lightmapper.ProgressiveGPU;
            ls.mixedBakeMode = MixedLightingMode.IndirectOnly;
            ls.lightmapResolution = 4f;   // texels per metre: low start, raise once the look is approved
            ls.lightmapPadding = 2;
            ls.lightmapMaxSize = 2048;
            ls.maxBounces = 2;
            ls.directSampleCount = 16;
            ls.indirectSampleCount = 128;
            ls.environmentSampleCount = 64;
            ls.ao = true;
            ls.aoMaxDistance = 1f;
            ls.directionalityMode = LightmapsMode.NonDirectional;
            ls.lightmapCompression = LightmapCompression.NormalQuality;
            EditorUtility.SetDirty(ls);
            Lightmapping.lightingSettings = ls;
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(f.gameObject.scene);
            return $"pointLightsBaked={baked} sunMixed={suns} lightingSettings={lsPath}";
        }

        /// <summary>Light probes for sprites/dynamic objects: 2.5 m grid over the floor slabs, two heights, none inside walls.</summary>
        public static string BuildLightProbes()
        {
            Transform f = Floor;
            Transform opt = f.Find(OptimizeRootName);
            Transform old = opt.Find("LightProbes");
            if (old) Object.DestroyImmediate(old.gameObject);
            var go = new GameObject("LightProbes");
            go.transform.SetParent(opt, false);
            var lpg = go.AddComponent<LightProbeGroup>();
            Physics.SyncTransforms();
            var slabs = f.Find(SlabGroup).GetComponentsInChildren<BoxCollider>(true);
            var wallCols = WallGroups.SelectMany(g => f.Find(g).GetComponentsInChildren<BoxCollider>(true)).ToList();
            var seen = new HashSet<Vector3Int>();
            var pts = new List<Vector3>();
            const float step = 2.5f;
            foreach (var s in slabs)
            {
                Bounds b = s.bounds;
                for (float x = b.min.x + step * 0.5f; x < b.max.x; x += step)
                for (float z = b.min.z + step * 0.5f; z < b.max.z; z += step)
                {
                    var key = new Vector3Int(Mathf.RoundToInt(x / step), 0, Mathf.RoundToInt(z / step));
                    if (!seen.Add(key)) continue;
                    var p = new Vector3(x, b.max.y, z);
                    if (wallCols.Any(w => w.bounds.SqrDistance(p + Vector3.up) < 0.04f)) continue;
                    pts.Add(f.InverseTransformPoint(p + Vector3.up * 0.4f) - go.transform.localPosition);
                    pts.Add(f.InverseTransformPoint(p + Vector3.up * 1.5f) - go.transform.localPosition);
                }
            }
            lpg.probePositions = pts.ToArray();
            EditorSceneManager.MarkSceneDirty(f.gameObject.scene);
            return $"lightProbes={pts.Count}";
        }

        public static string SetupAtmosphere()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.10f, 0.115f, 0.13f);
            RenderSettings.fogStartDistance = 22f; // iso camera sits ~20 m from the hero: fog only darkens the far screen edge
            RenderSettings.fogEndDistance = 55f;

            var vol = Object.FindObjectsByType<Volume>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(v => v.isGlobal);
            string msg = "";
            if (vol)
            {
                Directory.CreateDirectory(RenderingDir);
                string path = RenderingDir + "/GameScene_Atmosphere_Volume.asset";
                var prof = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
                if (!prof)
                {
                    prof = vol.sharedProfile ? Object.Instantiate(vol.sharedProfile) : ScriptableObject.CreateInstance<VolumeProfile>();
                    AssetDatabase.CreateAsset(prof, path);
                    foreach (var c in prof.components.ToList())
                    {
                        // Instantiate shares component sub-assets by reference: give the copy its own
                        var copy = Object.Instantiate(c);
                        copy.name = c.name;
                        prof.components[prof.components.IndexOf(c)] = copy;
                        AssetDatabase.AddObjectToAsset(copy, prof);
                    }
                }
                T Get<T>() where T : VolumeComponent => prof.TryGet(out T t) ? t : (T)AddComp<T>(prof);
                var bloom = Get<Bloom>();
                bloom.active = true; bloom.threshold.Override(1.0f); bloom.intensity.Override(0.3f); bloom.scatter.Override(0.6f);
                var vig = Get<Vignette>();
                vig.active = true; vig.intensity.Override(0.28f); vig.smoothness.Override(0.45f); vig.color.Override(Color.black);
                var ca = Get<ColorAdjustments>();
                ca.active = true; ca.saturation.Override(-25f); ca.contrast.Override(10f); ca.colorFilter.Override(new Color(0.93f, 0.97f, 1f));
                var tm = Get<Tonemapping>();
                tm.active = true; tm.mode.Override(TonemappingMode.Neutral);
                EditorUtility.SetDirty(prof);
                AssetDatabase.SaveAssets();
                vol.sharedProfile = prof;
                EditorUtility.SetDirty(vol);
                msg = $"volume={path}";
            }
            EditorSceneManager.MarkSceneDirty(SceneManagerActive());
            return $"fog linear 22-55 | {msg}";
        }

        private static VolumeComponent AddComp<T>(VolumeProfile prof) where T : VolumeComponent
        {
            var c = prof.Add<T>(true);
            c.name = typeof(T).Name;
            AssetDatabase.AddObjectToAsset(c, prof);
            return c;
        }

        private static UnityEngine.SceneManagement.Scene SceneManagerActive() => UnityEngine.SceneManagement.SceneManager.GetActiveScene();

        /// <summary>Additive, collider-less fake light shafts at the exterior exit doors.</summary>
        public static string BuildLightShafts()
        {
            Transform f = Floor;
            Transform opt = f.Find(OptimizeRootName);
            Transform old = opt.Find("Isik_Huzmeleri");
            if (old) Object.DestroyImmediate(old.gameObject);
            var root = new GameObject("Isik_Huzmeleri").transform;
            root.SetParent(opt, false);

            Directory.CreateDirectory(RenderingDir);
            string matPath = RenderingDir + "/M_Lvl_IsikHuzmesi.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (!mat)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
                AssetDatabase.CreateAsset(mat, matPath);
            }
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 2f); // additive
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.One);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetFloat("_Cull", 0f);
            mat.SetColor("_BaseColor", new Color(0.85f, 0.95f, 1f, 0.35f));
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(mat);

            string meshPath = GeneratedDir + "/Mesh_IsikHuzmesi.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if (!mesh)
            {
                // unit shaft: top edge at the door head, fanning out onto the floor 3 m inside, fading as it goes
                mesh = new Mesh { name = "Mesh_IsikHuzmesi" };
                mesh.SetVertices(new[] { new Vector3(-0.5f, 2.1f, 0f), new Vector3(0.5f, 2.1f, 0f), new Vector3(-0.75f, 0.02f, 3f), new Vector3(0.75f, 0.02f, 3f) });
                mesh.SetColors(new[] { new Color(1, 1, 1, 0.9f), new Color(1, 1, 1, 0.9f), new Color(1, 1, 1, 0f), new Color(1, 1, 1, 0f) });
                mesh.SetUVs(0, new[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 0), new Vector2(1, 0) });
                mesh.SetTriangles(new[] { 0, 2, 1, 1, 2, 3 }, 0);
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                AssetDatabase.CreateAsset(mesh, meshPath);
            }

            int n = 0;
            foreach (Transform door in f.Find("Detaylandirma/Kapi_Ve_Pencereler/Cikis_Kapilari_Ve_Exit"))
            {
                if (!door.name.StartsWith("CikisKapisi_")) continue;
                var b = new Bounds(door.position, Vector3.zero);
                foreach (var r in door.GetComponentsInChildren<Renderer>()) b.Encapsulate(r.bounds);
                float width = Mathf.Max(b.size.x, b.size.z);
                var go = new GameObject("Huzme_" + door.name);
                go.transform.SetParent(root, true);
                go.transform.SetPositionAndRotation(new Vector3(b.center.x, f.position.y, b.center.z), Quaternion.LookRotation(door.forward, Vector3.up));
                go.transform.localScale = new Vector3(width, 1f, 1f);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
                mr.lightProbeUsage = LightProbeUsage.Off;
                n++;
            }
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(f.gameObject.scene);
            return $"lightShafts={n}";
        }

        public static string BakeLighting() => Lightmapping.BakeAsync() ? "lightmap bake started" : "lightmap bake failed to start";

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
