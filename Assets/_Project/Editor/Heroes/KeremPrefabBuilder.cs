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
        private const string SheetPath = "Assets/_Project/Art/Sprites/Hero/Kerem/Kerem_rotations_4dir.png";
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
                ApplyLook(go);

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
                KeremVfxBuilder.Apply(go);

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

        /// <summary>
        /// Kerem's own 4-facing sheet (_0 S, _1 E, _2 N, _3 W; diagonals share the side view) and no
        /// borrowed gun: he's an enchanter, so the weapon rig stays but draws nothing.
        /// </summary>
        [MenuItem("CBuilding/Heroes/Apply Kerem Sprite")]
        public static void ApplySpriteToPrefab()
        {
            GameObject go = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                ApplyLook(go);
                PrefabUtility.SaveAsPrefabAsset(go, PrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(go);
            }
        }

        private static void ApplyLook(GameObject go)
        {
            var cells = new Sprite[4];
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(SheetPath))
                if (asset is Sprite sprite)
                    cells[sprite.name[sprite.name.Length - 1] - '0'] = sprite;
            if (System.Array.IndexOf(cells, null) >= 0)
                throw new System.IO.FileNotFoundException("Kerem sprite sheet is missing a facing: " + SheetPath);

            // N, NE, E, SE, S, SW, W, NW
            var facings = new[] { cells[2], cells[1], cells[1], cells[1], cells[0], cells[3], cells[3], cells[3] };
            var rig = go.GetComponentInChildren<CBuilding.Utilities.IsometricSprite8Dir>(true);
            var so = new SerializedObject(rig);
            var list = so.FindProperty("directionSprites");
            list.arraySize = facings.Length;
            for (int i = 0; i < facings.Length; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = facings[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            ((SpriteRenderer)so.FindProperty("spriteRenderer").objectReferenceValue).sprite = cells[0];

            var weapon = go.GetComponentInChildren<WeaponVisualController>(true);
            if (weapon != null) weapon.GetComponent<SpriteRenderer>().enabled = false;
        }

        private static void RemoveKit(GameObject go)
        {
            // Dependents first, so RequireComponent never blocks a removal.
            foreach (var type in new[]
                     {
                         typeof(CBuilding.Heroes.Gobluna.GoblunaHeroController),
                         typeof(CBuilding.Heroes.Gobluna.GoblunaSkill2Controller),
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
