using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace CBuilding.EditorTools.Level
{
    /// <summary>
    /// Reusable per-floor draw call optimizer (Kat_Zemin pilot, then Kat_Bodrum / Kat_1 / Kat_2).
    /// Never moves or deletes level objects: originals only get their MeshRenderer (or part Collider) switched off,
    /// and <see cref="Revert"/> turns everything back on.
    /// - Structure: walls + slabs merged per 28 m cell and per ORIGINAL material (world-space shaders, so no UV work).
    /// - Detail: every solid-colour URP/Lit material collapses into one palette material (colour + metal/gloss in
    ///   two tiny textures, UVs point at the swatch); textured, transparent and wall materials stay as they are.
    ///   Merged per 28 m cell and material into Optimize_Gorsel/Detay_Chunks/Chunk_XX_YY_&lt;Mat&gt;.
    /// - Colliders: furniture groups with several part colliders get one plain BoxCollider (child "_SadeCollider").
    /// - Shadows: detail never casts, except the large landmark sets (banko, otomat).
    /// </summary>
    public static class LevelFloorOptimizer
    {
        public const string OptimizeRootName = "Optimize_Gorsel";
        public const string DetailRootName = "Detay_Chunks";
        public const string SimpleColliderName = "_SadeCollider";
        public const float CellSize = 28f;
        private static readonly string[] WallGroups = { "Dis_Duvarlar", "Ic_Bolmeler" };
        private const string SlabGroup = "Zemin_Doseme";
        private const string DetailGroup = "Detaylandirma";
        private const string FurnitureGroup = "Sinif_Mobilyalari";
        // only these sets are big enough to deserve a shadow
        private static readonly string[] ShadowLandmarks = { "Banko", "Otomat" };
        // wall-mounted / ceiling things must never block
        private static readonly string[] NoColliderWords = { "Pano", "Tablo", "Tabela", "Lamba", "Floresan", "Isik", "Armatur", "Portre", "Afis" };

        public static string GeneratedDir(Transform floor) => "Assets/_Project/Generated/Level/" + floor.name;

        // ------------------------------------------------------------------ menu (works on the floor of the selection)

        private static Transform SelectedFloor()
        {
            Transform t = Selection.activeTransform;
            while (t && t.parent) t = t.parent;
            if (t && t.name.StartsWith("Kat_")) return t;
            EditorUtility.DisplayDialog("Level Optimizer", "Hierarchy'de bir katın (Kat_*) içinden bir obje seç.", "Tamam");
            return null;
        }

        [MenuItem("CTIS/Level Optimizer/Secili Kati Optimize Et (yapi+detay+collider+golge)")]
        private static void OptimizeMenu()
        {
            Transform f = SelectedFloor();
            if (f) Debug.Log(OptimizeAll(f));
        }

        [MenuItem("CTIS/Level Optimizer/Secili Katta Geri Al")]
        private static void RevertMenu()
        {
            Transform f = SelectedFloor();
            if (f) Debug.Log(Revert(f));
        }

        public static string OptimizeAll(Transform floor)
        {
            var sb = new StringBuilder();
            sb.AppendLine(BuildStructureChunks(floor));
            sb.AppendLine(BuildDetailChunks(floor));
            sb.AppendLine(SimplifyColliders(floor));
            sb.AppendLine(VerifyNoColliderOnWallMounted(floor));
            sb.Append("Not: collider değiştiyse NavMesh'i yeniden bake et ve kapı testini çalıştır.");
            return sb.ToString();
        }

        // ------------------------------------------------------------------ structure

        public static string BuildStructureChunks(Transform floor)
        {
            Transform opt = EnsureRoot(floor);
            foreach (Transform c in opt.Cast<Transform>().ToList())
                if (c.name.StartsWith("Chunk_")) Object.DestroyImmediate(c.gameObject);
            string dir = GeneratedDir(floor);
            DeleteMeshes(dir, "Chunk_");

            var walls = WallGroups.Select(g => floor.Find(g)).Where(t => t)
                .SelectMany(t => t.GetComponentsInChildren<MeshRenderer>(true)).Where(Visible).ToList();
            Transform slabRoot = floor.Find(SlabGroup);
            var slabs = slabRoot ? slabRoot.GetComponentsInChildren<MeshRenderer>(true).Where(Visible).ToList() : new List<MeshRenderer>();

            int chunks = 0, objs = 0;
            long tris = 0;
            var cells = new SortedDictionary<(int, int), Transform>();
            Transform Cell(Vector2Int c)
            {
                if (cells.TryGetValue((c.x, c.y), out var t)) return t;
                t = new GameObject($"Chunk_{c.x:D2}_{c.y:D2}").transform;
                t.SetParent(opt, false);
                chunks++;
                return cells[(c.x, c.y)] = t;
            }
            foreach (var (list, partName, shadows) in new[] { (walls, "Duvarlar", ShadowCastingMode.On), (slabs, "Doseme", ShadowCastingMode.Off) })
            {
                var buckets = new Dictionary<Vector2Int, Dictionary<Material, MeshBuilder>>();
                foreach (var r in list) Add(floor, r, buckets, m => (m, null));
                foreach (var (cell, byMat) in buckets.OrderBy(b => b.Key.x).ThenBy(b => b.Key.y).Select(b => (b.Key, b.Value)))
                {
                    Transform parent = Cell(cell);
                    var mesh = MeshBuilder.Combine(byMat.Values.ToArray(), $"{floor.name}_{parent.name}_{partName}");
                    tris += Save(mesh, $"{dir}/{parent.name}_{partName}.asset");
                    var go = MakeRenderer(partName, parent, mesh, byMat.Keys.ToArray(), shadows);
                    GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic);
                    objs++;
                }
            }
            foreach (var r in walls.Concat(slabs)) r.enabled = false; // colliders untouched
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(floor.gameObject.scene);
            return $"[{floor.name}] yapı chunk={chunks} renderer={objs} tris={tris:N0} kapatilanOrijinal={walls.Count + slabs.Count}";
        }

        // ------------------------------------------------------------------ detail

        public static string BuildDetailChunks(Transform floor)
        {
            Transform det = floor.Find(DetailGroup);
            if (!det) return $"[{floor.name}] {DetailGroup} yok";
            Transform opt = EnsureRoot(floor);
            Transform old = opt.Find(DetailRootName);
            if (old) Object.DestroyImmediate(old.gameObject);
            Transform root = new GameObject(DetailRootName).transform;
            root.SetParent(opt, false);
            string dir = GeneratedDir(floor);
            DeleteMeshes(dir, "Detay_");

            var sources = det.GetComponentsInChildren<MeshRenderer>(true)
                .Where(r => Visible(r) && !IsText(r) && !IsDynamic(r)).ToList();
            var srcMats = sources.SelectMany(r => r.sharedMaterials).Where(m => m).Distinct().ToList();
            var palette = BuildPalette(dir, srcMats, out var swatchUv);

            // (cell, casts shadow) -> material -> mesh
            var buckets = new Dictionary<(Vector2Int, bool), Dictionary<Material, MeshBuilder>>();
            foreach (var r in sources)
            {
                bool caster = ShadowLandmarks.Any(w => r.GetComponentsInParent<Transform>(true).Any(t => t.name.Contains(w)));
                var byCell = new Dictionary<Vector2Int, Dictionary<Material, MeshBuilder>>();
                Add(floor, r, byCell, m => swatchUv.TryGetValue(m, out var uv) ? (palette, uv) : (m, null));
                foreach (var kv in byCell)
                {
                    if (!buckets.TryGetValue((kv.Key, caster), out var dst)) buckets[(kv.Key, caster)] = dst = new Dictionary<Material, MeshBuilder>();
                    foreach (var mb in kv.Value)
                    {
                        if (!dst.TryGetValue(mb.Key, out var d)) dst[mb.Key] = d = new MeshBuilder();
                        d.AppendBuilder(mb.Value);
                    }
                }
            }

            int objs = 0;
            long tris = 0;
            foreach (var ((cell, caster), byMat) in buckets.OrderBy(b => b.Key.Item1.x).ThenBy(b => b.Key.Item1.y).Select(b => (b.Key, b.Value)))
            foreach (var (mat, mb) in byMat.Select(kv => (kv.Key, kv.Value)))
            {
                string name = $"Chunk_{cell.x:D2}_{cell.y:D2}_{mat.name}{(caster ? "_Golge" : "")}";
                var mesh = MeshBuilder.Combine(new[] { mb }, $"{floor.name}_{name}");
                tris += Save(mesh, $"{dir}/Detay_{name}.asset");
                var go = MakeRenderer(name, root, mesh, new[] { mat }, caster ? ShadowCastingMode.On : ShadowCastingMode.Off);
                GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.OccludeeStatic);
                objs++;
            }
            foreach (var r in sources) r.enabled = false;
            // what stays as separate renderers (room numbers, anything scripted) casts no shadow either
            foreach (var r in det.GetComponentsInChildren<MeshRenderer>(true).Where(r => r.enabled)) r.shadowCastingMode = ShadowCastingMode.Off;
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(floor.gameObject.scene);
            var finalMats = buckets.Values.SelectMany(b => b.Keys).Distinct().ToList();
            return $"[{floor.name}] detay kaynak renderer={sources.Count} kaynak materyal={srcMats.Count} -> chunk renderer={objs} " +
                   $"materyal={finalMats.Count} ({string.Join(", ", finalMats.Select(m => m.name))}) tris={tris:N0} paletRenk={swatchUv.Count}";
        }

        /// <summary>
        /// Solid opaque URP/Lit materials (no texture, emission off) become swatches of one palette material.
        /// Base colour goes to an sRGB texture, metallic (R) and smoothness (A) to a linear one, point-sampled.
        /// </summary>
        private static Material BuildPalette(string dir, List<Material> mats, out Dictionary<Material, Vector2> swatchUv)
        {
            const int sw = 4, grid = 8; // 4 px swatches, 8x8 grid: up to 64 colours in 32x32
            swatchUv = new Dictionary<Material, Vector2>();
            var solid = mats.Where(IsSolid).OrderBy(m => m.name).Take(grid * grid).ToList();
            var baseTex = new Texture2D(sw * grid, sw * grid, TextureFormat.RGBA32, false, false) { name = "Tex_DetayPalet_Renk", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            var metTex = new Texture2D(sw * grid, sw * grid, TextureFormat.RGBA32, false, true) { name = "Tex_DetayPalet_MetalGloss", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            var white = Enumerable.Repeat(Color.white, sw * grid * sw * grid).ToArray();
            baseTex.SetPixels(white);
            metTex.SetPixels(Enumerable.Repeat(new Color(0, 0, 0, 0.5f), white.Length).ToArray());
            for (int i = 0; i < solid.Count; i++)
            {
                Material m = solid[i];
                int x = i % grid * sw, y = i / grid * sw;
                Color c = m.GetColor("_BaseColor");
                c.a = 1f;
                var met = new Color(m.GetFloat("_Metallic"), 0, 0, m.GetFloat("_Smoothness"));
                baseTex.SetPixels(x, y, sw, sw, Enumerable.Repeat(c, sw * sw).ToArray());
                metTex.SetPixels(x, y, sw, sw, Enumerable.Repeat(met, sw * sw).ToArray());
                swatchUv[m] = new Vector2((x + sw * 0.5f) / (sw * grid), (y + sw * 0.5f) / (sw * grid));
            }
            baseTex.Apply();
            metTex.Apply();
            Directory.CreateDirectory(dir);
            baseTex = ReplaceAsset(baseTex, $"{dir}/{baseTex.name}.asset");
            metTex = ReplaceAsset(metTex, $"{dir}/{metTex.name}.asset");

            string matPath = $"{dir}/M_DetayPalet.mat";
            var pal = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (!pal) { pal = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(pal, matPath); }
            pal.name = "M_DetayPalet";
            pal.SetTexture("_BaseMap", baseTex);
            pal.SetColor("_BaseColor", Color.white);
            pal.SetTexture("_MetallicGlossMap", metTex);
            pal.EnableKeyword("_METALLICSPECGLOSSMAP");
            pal.SetFloat("_Smoothness", 1f);
            pal.SetFloat("_SmoothnessTextureChannel", 0f);
            pal.enableInstancing = false;
            EditorUtility.SetDirty(pal);
            return pal;
        }

        private static bool IsSolid(Material m) =>
            m.shader.name == "Universal Render Pipeline/Lit" && m.GetFloat("_Surface") == 0f &&
            !m.IsKeywordEnabled("_EMISSION") && !m.IsKeywordEnabled("_NORMALMAP") &&
            m.GetTexturePropertyNames().All(p => !m.GetTexture(p));

        private static T ReplaceAsset<T>(T obj, string path) where T : Object
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing) { EditorUtility.CopySerialized(obj, existing); Object.DestroyImmediate(obj); return existing; }
            AssetDatabase.CreateAsset(obj, path);
            return obj;
        }

        // ------------------------------------------------------------------ colliders

        /// <summary>
        /// Furniture group = direct parent of collider parts under Sinif_Mobilyalari. Groups with 2+ part colliders get
        /// one BoxCollider fitted to those parts (not to the meshes, so the walkable footprint barely changes).
        /// </summary>
        public static string SimplifyColliders(Transform floor)
        {
            Transform furn = floor.Find(DetailGroup + "/" + FurnitureGroup);
            if (!furn) return $"[{floor.name}] {FurnitureGroup} yok";
            int groups = 0, disabled = 0;
            foreach (var g in furn.GetComponentsInChildren<Collider>(true)
                         .Where(c => c.enabled && !c.isTrigger && c.name != SimpleColliderName)
                         .GroupBy(c => c.transform.parent).Where(g => g.Count() > 1).ToList())
            {
                Transform group = g.Key;
                Bounds local = default;
                bool first = true;
                foreach (var c in g)
                foreach (Vector3 corner in Corners(c.bounds))
                {
                    Vector3 p = group.InverseTransformPoint(corner);
                    if (first) { local = new Bounds(p, Vector3.zero); first = false; }
                    else local.Encapsulate(p);
                    c.enabled = false;
                }
                disabled += g.Count();
                var go = new GameObject(SimpleColliderName);
                go.transform.SetParent(group, false);
                go.isStatic = true;
                var box = go.AddComponent<BoxCollider>();
                box.center = local.center;
                box.size = local.size;
                groups++;
            }
            EditorSceneManager.MarkSceneDirty(floor.gameObject.scene);
            return $"[{floor.name}] collider: {groups} grup tek BoxCollider'a indi, {disabled} parça collider kapandı";
        }

        public static string VerifyNoColliderOnWallMounted(Transform floor)
        {
            Transform det = floor.Find(DetailGroup);
            if (!det) return "";
            int off = 0;
            foreach (var c in det.GetComponentsInChildren<Collider>(true).Where(c => c.enabled))
            {
                string path = string.Join("/", c.GetComponentsInParent<Transform>(true).Select(t => t.name));
                if (!NoColliderWords.Any(w => path.Contains(w))) continue;
                c.enabled = false;
                off++;
            }
            int active = det.GetComponentsInChildren<Collider>(true).Count(c => c.enabled);
            return $"[{floor.name}] pano/tablo/tabela/lamba collider kapatılan={off}, Detaylandirma aktif collider={active}";
        }

        private static IEnumerable<Vector3> Corners(Bounds b)
        {
            for (int i = 0; i < 8; i++)
                yield return new Vector3(i % 2 == 0 ? b.min.x : b.max.x, i / 2 % 2 == 0 ? b.min.y : b.max.y, i / 4 == 0 ? b.min.z : b.max.z);
        }

        // ------------------------------------------------------------------ revert

        public static string Revert(Transform floor)
        {
            int r = 0, c = 0;
            foreach (string g in WallGroups.Append(SlabGroup).Append(DetailGroup))
            {
                Transform t = floor.Find(g);
                if (!t) continue;
                foreach (var mr in t.GetComponentsInChildren<MeshRenderer>(true).Where(m => !m.enabled)) { mr.enabled = true; r++; }
            }
            Transform det = floor.Find(DetailGroup);
            if (det)
                foreach (Transform box in det.GetComponentsInChildren<Transform>(true).Where(t => t.name == SimpleColliderName).ToList())
                {
                    foreach (var col in box.parent.GetComponentsInChildren<Collider>(true).Where(x => !x.enabled)) { col.enabled = true; c++; }
                    Object.DestroyImmediate(box.gameObject);
                }
            Transform opt = floor.Find(OptimizeRootName);
            if (opt) opt.gameObject.SetActive(false);
            EditorSceneManager.MarkSceneDirty(floor.gameObject.scene);
            return $"[{floor.name}] {r} renderer açıldı, {c} parça collider geri açıldı, {OptimizeRootName} kapandı (gölge ayarları geri alınmaz)";
        }

        // ------------------------------------------------------------------ helpers

        private static bool Visible(MeshRenderer r) => r.enabled && r.gameObject.activeInHierarchy;

        // TMP text and its sub-meshes are regenerated at runtime and need vertex colours/uv1: never merged
        private static bool IsText(MeshRenderer r) => r.GetComponent<TMP_Text>() || r.GetComponent<TMP_SubMesh>() ||
                                                       r.sharedMaterials.Any(m => m && m.shader.name.Contains("TextMeshPro"));

        private static bool IsDynamic(Component r) => r.GetComponentsInParent<Component>(true).Any(c =>
            c is Unity.Netcode.NetworkObject || c is Animator || c is Rigidbody || c is Light ||
            (c is MonoBehaviour mb && !(mb is TMP_Text) && mb.GetType().Namespace != null && mb.GetType().Namespace.StartsWith("CBuilding")));

        private static Transform EnsureRoot(Transform floor)
        {
            Transform opt = floor.Find(OptimizeRootName);
            if (!opt) { opt = new GameObject(OptimizeRootName).transform; opt.SetParent(floor, false); }
            opt.gameObject.SetActive(true);
            return opt;
        }

        private static void DeleteMeshes(string dir, string prefix)
        {
            if (!AssetDatabase.IsValidFolder(dir)) { Directory.CreateDirectory(dir); AssetDatabase.Refresh(); return; }
            foreach (string guid in AssetDatabase.FindAssets("t:Mesh", new[] { dir }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                if (Path.GetFileName(p).StartsWith(prefix)) AssetDatabase.DeleteAsset(p);
            }
        }

        private static long Save(Mesh mesh, string path)
        {
            mesh.UploadMeshData(false);
            AssetDatabase.CreateAsset(mesh, path);
            long t = 0;
            for (int i = 0; i < mesh.subMeshCount; i++) t += mesh.GetIndexCount(i) / 3;
            return t;
        }

        private static GameObject MakeRenderer(string name, Transform parent, Mesh mesh, Material[] mats, ShadowCastingMode shadows)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterials = mats;
            mr.shadowCastingMode = shadows;
            mr.receiveGI = ReceiveGI.LightProbes;
            mr.lightProbeUsage = LightProbeUsage.Off; // realtime-only lighting: ambient comes from the scene's trilight
            mr.reflectionProbeUsage = ReflectionProbeUsage.BlendProbes;
            return go;
        }

        /// <summary>Adds every submesh of r to the bucket of its 28 m cell (floor-local), mapped through matMap.</summary>
        private static void Add(Transform floor, MeshRenderer r, Dictionary<Vector2Int, Dictionary<Material, MeshBuilder>> buckets,
                                System.Func<Material, (Material mat, Vector2? uv)> matMap)
        {
            var mf = r.GetComponent<MeshFilter>();
            if (!mf || !mf.sharedMesh) return;
            Vector3 lc = floor.InverseTransformPoint(r.bounds.center);
            var cell = new Vector2Int(Mathf.FloorToInt(lc.x / CellSize), Mathf.FloorToInt(-lc.z / CellSize));
            if (!buckets.TryGetValue(cell, out var byMat)) buckets[cell] = byMat = new Dictionary<Material, MeshBuilder>();
            Matrix4x4 m = floor.worldToLocalMatrix * r.localToWorldMatrix;
            var mats = r.sharedMaterials;
            for (int s = 0; s < mf.sharedMesh.subMeshCount; s++)
            {
                Material src = mats.Length == 0 ? null : mats[Mathf.Min(s, mats.Length - 1)];
                if (!src) continue;
                var (dst, uv) = matMap(src);
                if (!byMat.TryGetValue(dst, out var mb)) byMat[dst] = mb = new MeshBuilder();
                mb.Append(mf.sharedMesh, s, m, uv);
            }
        }

        private sealed class MeshBuilder
        {
            private readonly List<Vector3> v = new();
            private readonly List<Vector3> n = new();
            private readonly List<Vector2> uv = new();
            private readonly List<int> idx = new();

            public void Append(Mesh src, int subMesh, Matrix4x4 m, Vector2? uvOverride)
            {
                Vector3[] sv = src.vertices, sn = src.normals;
                Vector2[] suv = src.uv;
                int[] tri = src.GetTriangles(subMesh);
                Matrix4x4 nm = m.inverse.transpose;
                bool flip = m.determinant < 0f;
                var map = new Dictionary<int, int>();
                for (int t = 0; t < tri.Length; t += 3)
                {
                    Vector3 fn = Vector3.Cross(m.MultiplyPoint3x4(sv[tri[t + 1]]) - m.MultiplyPoint3x4(sv[tri[t]]),
                                               m.MultiplyPoint3x4(sv[tri[t + 2]]) - m.MultiplyPoint3x4(sv[tri[t]])).normalized;
                    if ((flip ? -fn.y : fn.y) < -0.9f) continue; // bottom faces are never seen from the iso camera
                    for (int k = 0; k < 3; k++)
                    {
                        int s = tri[t + (flip ? 2 - k : k)];
                        if (!map.TryGetValue(s, out int d))
                        {
                            d = v.Count;
                            map[s] = d;
                            v.Add(m.MultiplyPoint3x4(sv[s]));
                            n.Add(sn.Length > s ? nm.MultiplyVector(sn[s]).normalized : Vector3.up);
                            uv.Add(uvOverride ?? (suv.Length > s ? suv[s] : Vector2.zero));
                        }
                        idx.Add(d);
                    }
                }
            }

            public void AppendBuilder(MeshBuilder o)
            {
                int b = v.Count;
                v.AddRange(o.v); n.AddRange(o.n); uv.AddRange(o.uv);
                idx.AddRange(o.idx.Select(i => i + b));
            }

            public static Mesh Combine(MeshBuilder[] parts, string name)
            {
                var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32 };
                var vv = new List<Vector3>(); var nn = new List<Vector3>(); var uu = new List<Vector2>();
                var subs = new List<int[]>();
                foreach (var p in parts)
                {
                    int b = vv.Count;
                    vv.AddRange(p.v); nn.AddRange(p.n); uu.AddRange(p.uv);
                    subs.Add(p.idx.Select(i => i + b).ToArray());
                }
                mesh.SetVertices(vv);
                mesh.SetNormals(nn);
                mesh.SetUVs(0, uu);
                mesh.subMeshCount = subs.Count;
                for (int i = 0; i < subs.Count; i++) mesh.SetTriangles(subs[i], i, false);
                mesh.RecalculateBounds();
                return mesh;
            }
        }
    }
}
