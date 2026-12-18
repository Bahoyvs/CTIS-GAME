using CBuilding.Abilities;
using CBuilding.Data;
using CBuilding.Heroes;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;

namespace CBuilding.EditorTools
{
    /// <summary>
    /// One-shot builder for Hero_Kerem: clones Hero_Gobluna's rig (sprite, weapon, NGO
    /// components), swaps Gobluna's kit components for Kerem's, wires the Kerem data assets,
    /// creates HeroStats_Kerem and appends Kerem to HeroCatalog + DefaultNetworkPrefabs.
    /// Built through Unity (not hand-written YAML) so NetworkObject gets its own
    /// GlobalObjectIdHash. Safe to re-run: it rebuilds the prefab and skips existing entries.
    /// </summary>
    public static class KeremPrefabBuilder
    {
        private const string Root = "Assets/_Project/Data/Heroes/Gladiators/Kerem/";
        private const string SourcePrefab = "Assets/_Project/Data/Heroes/Guardians/Gobluna/Hero_Gobluna.prefab";
        private const string PrefabPath = Root + "Hero_Kerem.prefab";
        private const string StatsPath = Root + "HeroStats_Kerem.asset";
        private const string CatalogPath = "Assets/_Project/Data/Heroes/HeroCatalog.asset";
        private const string NetPrefabsPath = "Assets/DefaultNetworkPrefabs.asset";

        [MenuItem("CBuilding/Heroes/Build Kerem Prefab")]
        public static void Build()
        {
            var stats = AssetDatabase.LoadAssetAtPath<HeroStatsData>(StatsPath);
            if (stats == null)
            {
                stats = ScriptableObject.CreateInstance<HeroStatsData>();
                stats.HeroName = "Kerem";
                stats.Description = "Gladiator - Ranged/Melee - Fate, CTIS (Enchanter)";
                stats.Role = HeroRole.Gladiator;
                stats.MaxHealth = 800f;
                stats.AttackCooldown = 0.45f;
                stats.AttackRange = 12f;
                stats.KnockbackForce = 0f;
                AssetDatabase.CreateAsset(stats, StatsPath);
            }

            GameObject go = PrefabUtility.LoadPrefabContents(SourcePrefab);
            try
            {
                go.name = "Hero_Kerem";
                RemoveKit(go);

                Wire(go.GetComponent<AbilityController>(),
                    ("feature", null), ("passive", null), ("finalPassive", null),
                    ("skill1", Load("Abilities/Ability_Kerem_Skill1")),
                    ("skill2", Load("Abilities/Ability_Kerem_Skill2")),
                    ("ultimate", Load("Abilities/Ability_Kerem_Ultimate")));
                Wire(go.GetComponent<HeroStatController>(), ("baseStats", stats));
                SetFloat(go.GetComponent<HeroController>(), "holdThreshold", 0.3f); // GDD: hold > 0.3 s = Seize

                Wire(go.AddComponent<KeremBasicAttackController>(),
                    ("spreadAbility", Load("CA/CA_Kerem_Primary")),
                    ("grabbedEffect", Load("Effects/Fx_Kerem_Seized")),
                    ("stackingMarkEffect", Load("Effects/Fx_Kerem_Mark")));
                Wire(go.AddComponent<KeremPassiveController>(),
                    ("explosionAbility", Load("CA/CA_Kerem_Passive_Explosion")),
                    ("spiritAbility", Load("CA/CA_Kerem_Passive_Spirit")));
                go.AddComponent<KeremUltimateController>();

                PrefabUtility.SaveAsPrefabAsset(go, PrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(go);
            }

            // Re-save from its own path so NetworkObject.OnValidate hashes the NEW asset GUID.
            GameObject saved = PrefabUtility.LoadPrefabContents(PrefabPath);
            PrefabUtility.SaveAsPrefabAsset(saved, PrefabPath);
            PrefabUtility.UnloadPrefabContents(saved);

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            stats.GameplayPrefab = prefab;
            stats.LobbyAvatarPrefab = prefab;
            EditorUtility.SetDirty(stats);

            var catalog = AssetDatabase.LoadAssetAtPath<HeroCatalogSO>(CatalogPath);
            if (catalog != null && !catalog.Heroes.Contains(stats))
            {
                catalog.Heroes.Add(stats); // append only: index == network HeroId
                EditorUtility.SetDirty(catalog);
            }

            var netPrefabs = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(NetPrefabsPath);
            if (netPrefabs != null && !netPrefabs.Contains(prefab))
            {
                netPrefabs.Add(new NetworkPrefab { Prefab = prefab });
                EditorUtility.SetDirty(netPrefabs);
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[KeremPrefabBuilder] Built {PrefabPath}, HeroId {catalog?.GetHeroId(stats)}.", prefab);
        }

        private static void RemoveKit(GameObject go)
        {
            // Dependents first, so RequireComponent never blocks a removal.
            foreach (var type in new[]
                     {
                         typeof(CBuilding.Heroes.Gobluna.GoblunaHeroController),
                         typeof(CBuilding.Heroes.Gobluna.GoblunaSkill2Controller),
                         typeof(CBuilding.Heroes.Gobluna.GoblunaRollController),
                         typeof(ComposedBasicAttackBehaviour),
                         typeof(BasicAttackComboTracker),
                     })
            {
                var c = go.GetComponent(type);
                if (c != null) Object.DestroyImmediate(c, true);
            }
        }

        private static Object Load(string relative) =>
            AssetDatabase.LoadAssetAtPath<Object>(Root + relative + ".asset")
            ?? throw new System.IO.FileNotFoundException(Root + relative + ".asset");

        private static void Wire(Component c, params (string field, Object value)[] refs)
        {
            var so = new SerializedObject(c);
            foreach (var (field, value) in refs)
            {
                var p = so.FindProperty(field) ?? throw new System.ArgumentException($"{c.GetType().Name}.{field} not found");
                p.objectReferenceValue = value;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetFloat(Component c, string field, float value)
        {
            var so = new SerializedObject(c);
            so.FindProperty(field).floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
