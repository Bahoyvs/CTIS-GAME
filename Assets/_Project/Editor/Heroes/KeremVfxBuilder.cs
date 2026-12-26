using System.IO;
using System.Linq;
using CBuilding.VFX;
using UnityEditor;
using UnityEngine;

namespace CBuilding.EditorTools
{
    /// <summary>
    /// Turns Kerem's effect strips (written by Tools/KeremArt/kerem_fx.py) into VFX prefabs and plugs them into
    /// KeremVfx on Hero_Kerem. Safe to re-run: existing prefabs keep their GUIDs and only get the new frames.
    /// </summary>
    public static class KeremVfxBuilder
    {
        private const string Art = "Assets/_Project/Art/Sprites/VFX/Kerem/";
        private const string Prefabs = "Assets/_Project/Prefabs/VFX/Kerem";
        private const string HeroPath = "Assets/_Project/Data/Heroes/Gladiators/Kerem/Hero_Kerem.prefab";
        private const string TemplatePrefab = "Assets/_Project/Prefabs/VFX/Bahadir/VFX_Bahadir_PierceMuzzle.prefab";

        // strip, prefab name, KeremVfx field, fps, loop
        private static readonly (string strip, string prefab, string field, float fps, bool loop)[] Effects =
        {
            ("Primary/cast-flick", "VFX_Kerem_CastFlick", "castFlickFx", 30f, false), // K01
        };

        [MenuItem("CBuilding/Heroes/Apply Kerem VFX")]
        public static void ApplyToPrefab()
        {
            GameObject go = PrefabUtility.LoadPrefabContents(HeroPath);
            try
            {
                Apply(go);
                PrefabUtility.SaveAsPrefabAsset(go, HeroPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(go);
            }
        }

        /// <summary>Builds the effect prefabs and wires them onto a loaded Hero_Kerem.</summary>
        public static void Apply(GameObject hero)
        {
            if (!hero.TryGetComponent(out KeremVfx vfx)) vfx = hero.AddComponent<KeremVfx>();
            var so = new SerializedObject(vfx);
            foreach (var e in Effects)
                so.FindProperty(e.field).objectReferenceValue = BuildEffect(e.strip, e.prefab, e.fps, e.loop);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static PixelFxSprite BuildEffect(string strip, string name, float fps, bool loop)
        {
            string png = Art + strip + ".png";
            Sprite[] frames = AssetDatabase.LoadAllAssetsAtPath(png).OfType<Sprite>()
                .OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1))).ToArray();
            if (frames.Length == 0) throw new FileNotFoundException(png);

            if (!AssetDatabase.IsValidFolder(Prefabs)) AssetDatabase.CreateFolder(Path.GetDirectoryName(Prefabs), "Kerem");
            string path = Prefabs + "/" + name + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null) AssetDatabase.CopyAsset(TemplatePrefab, path);

            GameObject go = PrefabUtility.LoadPrefabContents(path);
            try
            {
                go.name = name;
                go.GetComponent<SpriteRenderer>().sprite = frames[0];
                var so = new SerializedObject(go.GetComponent<PixelFxSprite>());
                SerializedProperty list = so.FindProperty("frames");
                list.arraySize = frames.Length;
                for (int i = 0; i < frames.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
                so.FindProperty("fps").floatValue = fps;
                so.FindProperty("loop").boolValue = loop;
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(go, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(go);
            }
            return AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<PixelFxSprite>();
        }
    }
}
