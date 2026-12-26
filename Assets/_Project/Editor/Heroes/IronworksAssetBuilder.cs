using System.IO;
using CBuilding.Abilities;
using CBuilding.Abilities.Delivery;
using CBuilding.Data;
using CBuilding.Heroes;
using CBuilding.Heroes.Ironworks;
using CBuilding.StatusEffects;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

namespace CBuilding.EditorTools.Heroes
{
    /// <summary>
    /// One-click setup for Ironworks: creates (or refreshes) every data asset, the three
    /// networked deployment prefabs and Hero_Ironworks, registers them as Network Prefabs
    /// and adds Ironworks to HeroCatalog. Safe to re-run: existing assets are reused and
    /// their numbers are NOT overwritten (tune them in the Inspector).
    /// Hero_Ironworks starts as a copy of Hero_Gobluna with Gobluna's scripts swapped out
    /// (placeholder art, tinted).
    /// </summary>
    public static class IronworksAssetBuilder
    {
        private const string Root = "Assets/_Project/Data/Heroes/Barriers/Ironworks";
        private const string GoblunaPrefab = "Assets/_Project/Data/Heroes/Guardians/Gobluna/Hero_Gobluna.prefab";
        private const string GoblunaStats = "Assets/_Project/Data/Heroes/Guardians/Gobluna/HeroStats_Gobluna.asset";
        private const string Catalog = "Assets/_Project/Data/Heroes/HeroCatalog.asset";
        private const string Icons = "Assets/_Project/Art/Sprites/UI/Icons/Ironworks/ironworks-ability-icons.png";
        private const string EffectCatalog = "Assets/_Project/Data/UI/EffectIconCatalog.asset";
        private const string NetworkPrefabs = "Assets/DefaultNetworkPrefabs.asset";

        [MenuItem("CBuilding/Heroes/Build Ironworks Assets")]
        public static void Build()
        {
            Directory.CreateDirectory(Root + "/Abilities");
            Directory.CreateDirectory(Root + "/Effects");
            Directory.CreateDirectory(Root + "/Prefabs");
            AssetDatabase.Refresh();

            int enemy = LayerMask.GetMask("Enemy");
            if (enemy == 0) enemy = ~0;

            // ---- Status effects
            var hexDr = Asset<EffectDataSO>("Effects/Effect_Ironworks_HexDR", e =>
            {
                e.displayName = "Hex Barrier Protection"; e.isDebuff = false;
                e.duration = 3f; e.incomingDamageMultiplier = 0.7f;
            });
            var tetherSlow = Asset<EffectDataSO>("Effects/Effect_Ironworks_TetherSlow", e =>
            {
                e.displayName = "Magnetic Tether"; e.duration = 0.5f; e.moveSpeedMultiplier = 0.3f;
            });
            var pylonSpeed = Asset<EffectDataSO>("Effects/Effect_Ironworks_PylonSpeed", e =>
            {
                e.displayName = "Pylon Surge"; e.isDebuff = false; e.duration = 3f; e.moveSpeedMultiplier = 1.3f;
            });

            // Marker only: shows the Royal Reboot icon while Overdrive's cheat death is still available.
            var cheatDeathReady = Asset<EffectDataSO>("Effects/Effect_Ironworks_CheatDeathReady", e =>
            {
                e.displayName = "Royal Reboot ready"; e.isDebuff = false; e.duration = 8f;
            });
            var slamStun = Asset<EffectDataSO>("Effects/Effect_Ironworks_SlamStun", e =>
            {
                e.displayName = "Stunned"; e.duration = 0.8f; e.controlFlags = ControlFlags.Stun; // < attack interval (1.2)
            });
            var splashSlow = Asset<EffectDataSO>("Effects/Effect_Ironworks_SplashSlow", e =>
            {
                e.displayName = "Slowed"; e.duration = 1.5f; e.moveSpeedMultiplier = 0.7f;
            });
            var crushSlow = Asset<EffectDataSO>("Effects/Effect_Ironworks_CrushSlow", e =>
            {
                e.displayName = "Crush (Slow)"; e.duration = 1.5f; e.moveSpeedMultiplier = 0.6f;
            });
            var crush = Asset<CrushEffectSO>("Effects/Effect_Ironworks_Crush", e =>
            {
                e.displayName = "Crushed"; e.duration = 0.8f; e.controlFlags = ControlFlags.Stun; e.slowOnEnd = crushSlow;
            });

            // Status icons, and the catalog that lets the HUD / enemy bars find them.
            SetIcon(hexDr, "i8-hex-dr"); SetIcon(tetherSlow, "i6-pylon"); SetIcon(pylonSpeed, "i6-pylon");
            SetIcon(cheatDeathReady, "i9-royal-reboot");
            foreach (var e in new[] { slamStun, splashSlow, crushSlow, crush }) SetIcon(e, "i1-slam");
            RegisterEffects(hexDr, tetherSlow, pylonSpeed, cheatDeathReady, slamStun, splashSlow, crushSlow, crush);

            // ---- Primary Attack
            var slamHitDmg = Asset<DamageEffectSO>("Effects/Fx_Ironworks_SlamHit", e => { e.damage = 45f; e.knockbackForce = 2f; });
            var slamSplashDmg = Asset<DamageEffectSO>("Effects/Fx_Ironworks_SlamSplash", e => e.damage = 18f); // 40%
            var beamDmg = Asset<DamageEffectSO>("Effects/Fx_Ironworks_BeamDamage", e => e.damage = 30f);
            var beamPush = Asset<DisplacementEffectSO>("Effects/Fx_Ironworks_BeamPush", e => { e.mode = DisplacementEffectSO.Mode.Push; e.force = 6f; });
            var beamLine = Asset<LineDeliverySO>("Abilities/Del_Ironworks_Beam", d => { d.length = 10f; d.width = 1.2f; d.hitLayers = enemy; });

            var slamHit = Asset<ComposedAbilitySO>("Abilities/CA_Ironworks_SlamHit", a => { a.displayName = "Impact Slam"; a.effects = new AbilityEffectSO[] { slamHitDmg }; });
            var slamSplash = Asset<ComposedAbilitySO>("Abilities/CA_Ironworks_SlamSplash", a => { a.displayName = "Impact Slam (splash)"; a.effects = new AbilityEffectSO[] { slamSplashDmg }; });
            var beam = Asset<ComposedAbilitySO>("Abilities/CA_Ironworks_Beam", a => { a.displayName = "Pylon Beam"; a.delivery = beamLine; a.effects = new AbilityEffectSO[] { beamDmg, beamPush }; });

            var stunFx = Asset<PrimaryAttackStunEffectSO>("Effects/Fx_Ironworks_Stage2Stun", e => e.stunEffect = slamStun);
            var crushFx = Asset<PrimaryAttackStunEffectSO>("Effects/Fx_Ironworks_Stage3Crush", e => e.stunEffect = crush);
            var slowFx = Asset<ApplyStatusEffectSO>("Effects/Fx_Ironworks_Stage3SplashSlow", e => e.statusEffect = splashSlow);
            foreach (var a in new[] { slamHit, slamSplash }) SetIcon(a, "i1-slam");
            SetIcon(beam, "i2-beam");

            // ---- Deployment prefabs
            var hexPrefab = DeploymentPrefab<IronworksHexBarrier>("Deploy_Ironworks_HexBarrier", PrimitiveType.Cylinder,
                new Vector3(6f, 0.05f, 6f), new Color(1f, 0.85f, 0.2f, 1f), 3f, b =>
                {
                    b.radius = 3f; b.pickupDamageReduction = hexDr;
                });
            var pylonPrefab = DeploymentPrefab<IronworksMagneticPylon>("Deploy_Ironworks_Pylon", PrimitiveType.Capsule,
                new Vector3(0.5f, 1f, 0.5f), new Color(0.3f, 0.8f, 1f, 1f), 0f, p =>
                {
                    p.tetherSlow = tetherSlow; p.pickupSpeedBoost = pylonSpeed;
                    p.tetherLine = GetOrAdd<LineRenderer>(p.gameObject);
                    p.tetherLine.widthMultiplier = 0.08f;
                    p.tetherLine.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Line.mat");
                    p.tetherLine.startColor = p.tetherLine.endColor = new Color(0.3f, 0.8f, 1f, 1f);
                    p.tetherLine.positionCount = 0;
                });
            var miniPrefab = DeploymentPrefab<IronworksMiniBarrier>("Ironworks_MiniBarrier", PrimitiveType.Cube,
                new Vector3(1.2f, 1f, 0.3f), new Color(1f, 0.6f, 0.1f, 1f), 0.8f, null);

            // ---- Slot abilities
            var block = Asset<BarrierBlockDataSO>("Abilities/Ability_Ironworks_Block", a =>
            {
                a.displayName = "Aegis Feedback"; a.cooldown = 1.5f;
                a.description = "Right Click: instant Block. Successful Blocks grant a small Shield.";
            });
            var hex = Asset<IronworksDeployDataSO>("Abilities/Ability_Ironworks_HexBarrier", a =>
            {
                a.displayName = "Hex Barrier"; a.cooldown = 14f;
            });
            var pylon = Asset<IronworksDeployDataSO>("Abilities/Ability_Ironworks_Pylon", a =>
            {
                a.displayName = "Magnetic Pylon"; a.cooldown = 16f;
            });
            var ult = Asset<IronworksUltimateDataSO>("Abilities/Ability_Ironworks_Ult", a =>
            {
                a.displayName = "Overdrive Overlord"; a.cooldown = 70f;
            });
            // References are always (re)wired, values above only on first creation.
            hex.prefab = hexPrefab; pylon.prefab = pylonPrefab; ult.miniBarrierPrefab = miniPrefab;
            ult.cheatDeathReadyEffect = cheatDeathReady;
            EditorUtility.SetDirty(hex); EditorUtility.SetDirty(pylon); EditorUtility.SetDirty(ult);

            // ---- Stats + hero prefab
            var stats = Asset<HeroStatsData>("HeroStats_Ironworks", s =>
            {
                s.HeroName = "Ironworks"; s.Description = "Barrier - Melee - Techno, Royal (Engineer)";
                s.Role = HeroRole.Barrier; s.MaxHealth = 1300f; s.MoveSpeed = 6f;
                s.AttackCooldown = 0.9f; s.AttackRange = 1.6f; s.KnockbackForce = 0f;
                var gob = AssetDatabase.LoadAssetAtPath<HeroStatsData>(GoblunaStats);
                if (gob != null) s.Icon = gob.Icon;
            });

            GameObject hero = BuildHeroPrefab(stats, block, hex, pylon, ult, slamHit, slamSplash, beam, enemy,
                stunFx, crushFx, slowFx);
            stats.GameplayPrefab = hero;
            stats.LobbyAvatarPrefab = hero; // same pattern as Gobluna until Ironworks has lobby art
            EditorUtility.SetDirty(stats);

            // ---- Registration
            var list = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(NetworkPrefabs);
            foreach (var go in new[] { hero, hexPrefab.gameObject, pylonPrefab.gameObject, miniPrefab.gameObject })
                if (list != null && !list.Contains(go)) list.Add(new NetworkPrefab { Prefab = go });
            if (list != null) EditorUtility.SetDirty(list);

            var catalog = AssetDatabase.LoadAssetAtPath<HeroCatalogSO>(Catalog);
            if (catalog != null && !catalog.Heroes.Contains(stats))
            {
                catalog.Heroes.Add(stats);
                EditorUtility.SetDirty(catalog);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[IronworksAssetBuilder] Ironworks assets ready in " + Root);
        }

        // No `??`: it skips Unity's fake-null check.
        private static T GetOrAdd<T>(GameObject go) where T : Component
        {
            var c = go.GetComponent<T>();
            return c != null ? c : go.AddComponent<T>();
        }

        private static Sprite Icon(string name)
        {
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(Icons))
                if (o is Sprite s && s.name.EndsWith(name)) return s;
            Debug.LogError($"[IronworksAssetBuilder] No icon '{name}' in {Icons}");
            return null;
        }

        // Only fills empty slots, like every other value here.
        private static void SetIcon(EffectDataSO e, string icon)
        {
            if (e.icon != null) return;
            e.icon = Icon(icon);
            EditorUtility.SetDirty(e);
        }

        private static void SetIcon(AbilityDataSO a, string icon)
        {
            if (a.icon != null) return;
            a.icon = Icon(icon);
            EditorUtility.SetDirty(a);
        }

        private static void RegisterEffects(params EffectDataSO[] effects)
        {
            var catalog = AssetDatabase.LoadAssetAtPath<CBuilding.UI.EffectIconCatalog>(EffectCatalog);
            if (catalog == null) { Debug.LogError("[IronworksAssetBuilder] Missing " + EffectCatalog); return; }
            var so = new SerializedObject(catalog);
            var list = so.FindProperty("effects");
            foreach (var e in effects)
            {
                bool known = false;
                for (int i = 0; i < list.arraySize && !known; i++)
                    known = list.GetArrayElementAtIndex(i).objectReferenceValue == e;
                if (known) continue;
                list.arraySize++;
                list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = e;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static T Asset<T>(string relPath, System.Action<T> init) where T : ScriptableObject
        {
            string path = $"{Root}/{relPath}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;

            var so = ScriptableObject.CreateInstance<T>();
            init?.Invoke(so);
            AssetDatabase.CreateAsset(so, path);
            return so;
        }

        private static T DeploymentPrefab<T>(string name, PrimitiveType shape, Vector3 visualScale, Color color,
            float obstacleRadius, System.Action<T> init) where T : NetworkBehaviour
        {
            string path = $"{Root}/Prefabs/{name}.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;

            var go = new GameObject(name);
            go.AddComponent<NetworkObject>();
            var comp = go.AddComponent<T>();

            var visual = GameObject.CreatePrimitive(shape);
            visual.name = "Visual";
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            visual.transform.SetParent(go.transform, false);
            visual.transform.localScale = visualScale;
            visual.transform.localPosition = new Vector3(0f, visualScale.y, 0f);
            var r = visual.GetComponent<Renderer>();
            r.sharedMaterial = new Material(r.sharedMaterial) { color = color, name = name + "_Mat" };

            if (obstacleRadius > 0f)
            {
                var obstacle = go.AddComponent<NavMeshObstacle>();
                obstacle.carving = true;
                obstacle.carveOnlyStationary = false; // never moves: block enemies at once, not after 0.5 s
                if (shape == PrimitiveType.Cube)
                {
                    obstacle.shape = NavMeshObstacleShape.Box;
                    obstacle.size = new Vector3(visualScale.x, 2f, Mathf.Max(visualScale.z, 0.5f));
                }
                else
                {
                    obstacle.shape = NavMeshObstacleShape.Capsule;
                    obstacle.radius = obstacleRadius;
                    obstacle.height = 2f;
                }
                obstacle.center = Vector3.up;
            }

            init?.Invoke(comp);

            // Material must be an asset or the prefab loses it.
            AssetDatabase.CreateAsset(r.sharedMaterial, $"{Root}/Prefabs/{name}_Mat.mat");
            var saved = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return saved.GetComponent<T>();
        }

        private static GameObject BuildHeroPrefab(HeroStatsData stats, AbilityDataSO block, AbilityDataSO hex,
            AbilityDataSO pylon, AbilityDataSO ult, ComposedAbilitySO slamHit, ComposedAbilitySO slamSplash,
            ComposedAbilitySO beam, int enemyMask, AbilityEffectSO stage2Primary, AbilityEffectSO stage3Primary,
            AbilityEffectSO stage3Splash)
        {
            string path = $"{Root}/Hero_Ironworks.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null && !AssetDatabase.CopyAsset(GoblunaPrefab, path))
            {
                Debug.LogError("[IronworksAssetBuilder] Could not copy " + GoblunaPrefab);
                return null;
            }

            GameObject root = PrefabUtility.LoadPrefabContents(path);
            root.name = "Hero_Ironworks";

            // Drop Gobluna's own scripts and the generic basic attack (several passes:
            // RequireComponent links block a component's removal until its dependent is gone).
            for (int pass = 0; pass < 4; pass++)
            {
                foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (mb == null) continue;
                    string ns = mb.GetType().Namespace ?? "";
                    if (ns.StartsWith("CBuilding.Heroes.Gobluna") || mb is ComposedBasicAttackBehaviour)
                        Object.DestroyImmediate(mb, true);
                }
            }

            var kit = GetOrAdd<IronworksKit>(root);
            kit.enemyLayers = enemyMask;

            var attack = GetOrAdd<IronworksBasicAttack>(root);
            attack.slamHit = slamHit; attack.slamSplash = slamSplash; attack.beam = beam; attack.hitLayers = enemyMask;
            attack.stage2PrimaryEffect = stage2Primary; attack.stage3PrimaryEffect = stage3Primary; attack.stage3SplashEffect = stage3Splash;

            var ac = new SerializedObject(root.GetComponent<AbilityController>());
            ac.FindProperty("feature").objectReferenceValue = block;
            ac.FindProperty("passive").objectReferenceValue = null;
            ac.FindProperty("finalPassive").objectReferenceValue = null; // MVP: no Final Passive
            ac.FindProperty("skill1").objectReferenceValue = hex;
            ac.FindProperty("skill2").objectReferenceValue = pylon;
            ac.FindProperty("ultimate").objectReferenceValue = ult;
            ac.ApplyModifiedPropertiesWithoutUndo();

            var st = new SerializedObject(root.GetComponent<HeroStatController>());
            st.FindProperty("baseStats").objectReferenceValue = stats;
            st.ApplyModifiedPropertiesWithoutUndo();

            foreach (var sr in root.GetComponentsInChildren<SpriteRenderer>(true))
                sr.color = new Color(0.75f, 0.8f, 0.95f, 1f); // placeholder tint: not Gobluna

            var saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
            return saved;
        }
    }
}
