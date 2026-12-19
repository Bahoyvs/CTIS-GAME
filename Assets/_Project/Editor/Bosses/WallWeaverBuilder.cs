using System.Linq;
using CBuilding.Bosses;
using CBuilding.Data;
using CBuilding.Enemies;
using CBuilding.StatusEffects;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

namespace CBuilding.EditorTools.Bosses
{
    /// <summary>
    /// One-click (re)build of Wall Weaver's data assets and placeholder prefab:
    /// Tools > C-Building > Bosses > Build Wall Weaver. Existing assets are kept (tuning
    /// survives a rebuild); the prefab is regenerated. Art can later replace the primitives.
    /// </summary>
    public static class WallWeaverBuilder
    {
        private const string DataDir = "Assets/_Project/Data/Bosses/WallWeaver";
        private const string FxDir = DataDir + "/Effects";
        private const string PrefabDir = "Assets/_Project/Prefabs/Enemies/Bosses";
        private const string PrefabPath = PrefabDir + "/WallWeaver.prefab";

        [MenuItem("Tools/C-Building/Bosses/Build Wall Weaver")]
        public static void Build()
        {
            EnsureFolder(DataDir);
            EnsureFolder(FxDir);
            EnsureFolder(PrefabDir);

            var ww = LoadOrCreate<WallWeaverDataSO>(DataDir + "/WallWeaverData.asset", _ => { });
            ww.SlamMicroStun = Effect("Stun_TectonicSlam", 0.25f, ControlFlags.Stun, 1f);
            ww.SeismicStun = Effect("Stun_SeismicExpanse", 1.5f, ControlFlags.Stun, 1f);
            ww.SpikeStun = Effect("Stun_ConcentricSpike", 1f, ControlFlags.Stun, 1f);
            ww.FocalStun = Effect("Stun_FocalFire", 6f, ControlFlags.Stun, 1f);
            float[] slows = { 0.3f, 0.4f, 0.5f, 0.6f, 0.7f };
            ww.SpikeLingerSlow = slows.Select((m, i) => Effect($"Slow_Spikes_{i}", 1f, ControlFlags.None, m)).ToArray();
            EditorUtility.SetDirty(ww);

            var data = LoadOrCreate<EnemyData>(DataDir + "/WallWeaver_EnemyData.asset", d =>
            {
                d.EnemyName = "Wall Weaver";
                d.Tier = EnemyTier.Boss;
                d.MaxHealth = 4000f;
                d.MoveSpeed = 2.5f;
                d.AggroRange = 80f;
                d.AttackRange = 3f;
                d.AttackDamage = 25f;
                d.AttackCooldown = 2f;
                d.HitStunDuration = 0f;               // no hitstun lock on bosses
                d.KnockbackResistanceMultiplier = 0f; // immune to pulls/pushes
            });

            GameObject prefab = BuildPrefab(data, ww);
            RegisterNetworkPrefab(prefab);
            AssetDatabase.SaveAssets();
            Debug.Log($"[WallWeaverBuilder] Built {PrefabPath}", prefab);
        }

        private static GameObject BuildPrefab(EnemyData data, WallWeaverDataSO ww)
        {
            int enemyLayer = LayerMask.NameToLayer("Enemy");
            var root = new GameObject("WallWeaver") { layer = enemyLayer };
            root.AddComponent<NetworkObject>();
            root.AddComponent<NetworkTransform>();
            var agent = root.AddComponent<NavMeshAgent>();
            agent.radius = 1.2f;
            agent.height = 3f;
            var col = root.AddComponent<CapsuleCollider>();
            col.radius = 1.2f;
            col.height = 3f;
            col.center = new Vector3(0f, 1.5f, 0f);
            root.AddComponent<StatusEffectController>();
            root.AddComponent<EnemyShield>();
            var boss = root.AddComponent<WallWeaver>();

            Primitive(PrimitiveType.Capsule, "Body", root.transform, new Vector3(0f, 1.5f, 0f),
                                 new Vector3(2.4f, 1.5f, 2.4f), new Color(0.4f, 0.3f, 0.2f));

            var bulwarkGo = new GameObject("SiphonBulwark") { layer = enemyLayer };
            bulwarkGo.transform.SetParent(root.transform, false);
            bulwarkGo.transform.localPosition = new Vector3(0f, 1.5f, 2.2f);
            var box = bulwarkGo.AddComponent<BoxCollider>();
            box.size = new Vector3(5f, 3f, 0.6f);
            box.isTrigger = true; // hero projectiles query triggers; heroes must walk through it when lowered
            var bulwark = bulwarkGo.AddComponent<SiphonBulwark>();
            var bulwarkVisual = Primitive(PrimitiveType.Cube, "Visual", bulwarkGo.transform, Vector3.zero,
                                          new Vector3(5f, 3f, 0.4f), new Color(0.3f, 0.6f, 0.9f));
            bulwarkVisual.SetActive(false);
            Set(bulwark, "visual", bulwarkVisual);

            BuildBossBar(root.transform);

            Set(boss, "data", data);
            Set(boss, "ww", ww);
            Set(boss, "bulwark", bulwark);

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            return saved;
        }

        private static GameObject BuildBossBar(Transform parent)
        {
            var canvasGo = new GameObject("BossBar", typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(parent, false);
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            Sprite sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            Bar(canvasGo.transform, "HealthBG", sprite, new Vector2(0f, -60f), new Vector2(900f, 28f), new Color(0f, 0f, 0f, 0.7f), false);
            var hp = Bar(canvasGo.transform, "HealthFill", sprite, new Vector2(0f, -60f), new Vector2(900f, 28f), Color.red, true);
            var shield = Bar(canvasGo.transform, "ShieldFill", sprite, new Vector2(0f, -52f), new Vector2(900f, 8f), Color.cyan, true);
            var stagger = Bar(canvasGo.transform, "StaggerFill", sprite, new Vector2(0f, -82f), new Vector2(900f, 8f), Color.yellow, true);

            var ui = canvasGo.AddComponent<BossHealthBarUI>();
            Set(ui, "healthFill", hp);
            Set(ui, "shieldFill", shield);
            Set(ui, "staggerFill", stagger);
            return canvasGo;
        }

        private static Image Bar(Transform parent, string name, Sprite sprite, Vector2 pos, Vector2 size, Color color, bool filled)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            if (filled)
            {
                img.type = Image.Type.Filled;
                img.fillMethod = Image.FillMethod.Horizontal;
                img.fillOrigin = (int)Image.OriginHorizontal.Left;
            }
            return img;
        }

        private static GameObject Primitive(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var mat = new Material(go.GetComponent<Renderer>().sharedMaterial) { color = color };
            string matPath = $"{DataDir}/M_{parent.name}_{name}.mat";
            AssetDatabase.DeleteAsset(matPath);
            AssetDatabase.CreateAsset(mat, matPath);
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static EffectDataSO Effect(string name, float duration, ControlFlags flags, float moveMult)
        {
            return LoadOrCreate<EffectDataSO>($"{FxDir}/{name}.asset", e =>
            {
                e.effectId = "WW_" + name;
                e.displayName = name.Replace('_', ' ');
                e.duration = duration;
                e.controlFlags = flags;
                e.moveSpeedMultiplier = moveMult;
                e.stackingPolicy = StackingPolicy.Refresh;
                e.isDebuff = true;
            });
        }

        private static T LoadOrCreate<T>(string path, System.Action<T> init) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            init(asset);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void Set(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(field);
            if (prop == null) { Debug.LogError($"[WallWeaverBuilder] No field '{field}' on {target.GetType().Name}"); return; }
            prop.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void RegisterNetworkPrefab(GameObject prefab)
        {
            var list = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>("Assets/DefaultNetworkPrefabs.asset");
            if (list == null || list.PrefabList.Any(p => p.Prefab == prefab)) return;
            list.Add(new NetworkPrefab { Prefab = prefab });
            EditorUtility.SetDirty(list);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = System.IO.Path.GetDirectoryName(path)!.Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
        }
    }
}
