using System.Collections.Generic;
using System.IO;
using System.Linq;
using CBuilding.VFX;
using Unity.Netcode;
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

        private const string OrbDeliveryPath = "Assets/_Project/Data/Heroes/Gladiators/Kerem/Delivers/Del_Kerem_S1_Orb.asset";
        private const string OrbPath = "Assets/_Project/Data/Heroes/Gladiators/Kerem/Prefabs/PF_Kerem_Orb.prefab";
        private const string DeliveryPath = "Assets/_Project/Data/Heroes/Gladiators/Kerem/Delivers/Del_Kerem_Primary.asset";
        private const string BoltTemplate = "Assets/_Project/Data/BasicAttacks/RapidNeedle/PF_RapidNeedle.prefab";
        private const string BoltPath = "Assets/_Project/Data/Heroes/Gladiators/Kerem/Prefabs/PF_Kerem_Shard.prefab";
        private const string NetworkPrefabsPath = "Assets/DefaultNetworkPrefabs.asset";

        private class Fx
        {
            public string Strip, Prefab, Field;
            public System.Type On = typeof(KeremVfx); // the component on the hero; null = only build the prefab
            public bool Loop, Tiled;
            public int Angles = 1;
            public float Fps = 30f;
        }

        private static readonly Fx[] Effects =
        {
            new() { Strip = "Primary/cast-flick", Prefab = "CastFlick", Field = "castFlickFx" },                             // K01
            new() { Strip = "Primary/shard-bolt", Prefab = "ShardBolt", On = null, Loop = true, Angles = 16 },               // K02
            new() { Strip = "Primary/shard-pierce", Prefab = "ShardPierce", On = null, Angles = 16 },                        // K03
            new() { Strip = "Primary/shard-shatter", Prefab = "ShardShatter", On = null },                                   // K04
            new() { Strip = "Sigil/sigil-1", Prefab = "Sigil1", On = typeof(KeremSigilVfx), Field = "loops.Array.data[0]", Loop = true }, // K05
            new() { Strip = "Sigil/sigil-2", Prefab = "Sigil2", On = typeof(KeremSigilVfx), Field = "loops.Array.data[1]", Loop = true },
            new() { Strip = "Sigil/sigil-3", Prefab = "Sigil3", On = typeof(KeremSigilVfx), Field = "loops.Array.data[2]", Loop = true },
            new() { Strip = "Sigil/sigil-full", Prefab = "SigilFull", On = typeof(KeremSigilVfx), Field = "loops.Array.data[3]", Loop = true },
            new() { Strip = "Sigil/sigil-tick-1", Prefab = "SigilTick1", On = typeof(KeremSigilVfx), Field = "ticks.Array.data[0]" },
            new() { Strip = "Sigil/sigil-tick-2", Prefab = "SigilTick2", On = typeof(KeremSigilVfx), Field = "ticks.Array.data[1]" },
            new() { Strip = "Sigil/sigil-tick-3", Prefab = "SigilTick3", On = typeof(KeremSigilVfx), Field = "ticks.Array.data[2]" },
            new() { Strip = "Sigil/sigil-tick-4", Prefab = "SigilTick4", On = typeof(KeremSigilVfx), Field = "ticks.Array.data[3]" },
            new() { Strip = "Sigil/sigil-complete", Prefab = "SigilComplete", On = typeof(KeremSigilVfx), Field = "completeFx" },
            new() { Strip = "Seize/seize-charge", Prefab = "SeizeCharge", Field = "seizeChargeFx" },                         // K06
            new() { Strip = "Seize/tether", Prefab = "Tether", On = typeof(KeremSeizeVfx), Field = "tetherFx", Loop = true, Tiled = true }, // K08
            new() { Strip = "Seize/seize-grip-back", Prefab = "SeizeGripBack", On = typeof(KeremSeizeVfx), Field = "gripBackFx", Loop = true }, // K09
            new() { Strip = "Seize/seize-grip-front", Prefab = "SeizeGripFront", On = typeof(KeremSeizeVfx), Field = "gripFrontFx", Loop = true },
            new() { Strip = "Seize/seize-grip-shadow", Prefab = "SeizeGripShadow", On = typeof(KeremSeizeVfx), Field = "gripShadowFx", Loop = true },
            new() { Strip = "Seize/seize-drag", Prefab = "SeizeDrag", On = typeof(KeremSeizeVfx), Field = "dragFx" },
            new() { Strip = "Seize/seize-slam-ground", Prefab = "SeizeSlamGround", On = typeof(KeremSeizeVfx), Field = "slamGroundFx" }, // K10
            new() { Strip = "Seize/seize-slam-front", Prefab = "SeizeSlamFront", On = typeof(KeremSeizeVfx), Field = "slamFrontFx" },
            new() { Strip = "Seize/seize-break", Prefab = "SeizeBreak", On = typeof(KeremSeizeVfx), Field = "breakFx" },      // K11
            new() { Strip = "Passive/malfunction-burst-1", Prefab = "MalfunctionBurst1", On = typeof(KeremPassiveVfx), Field = "burstFx.Array.data[0]" },               // K16
            new() { Strip = "Passive/malfunction-burst-2", Prefab = "MalfunctionBurst2", On = typeof(KeremPassiveVfx), Field = "burstFx.Array.data[1]" },
            new() { Strip = "Passive/malfunction-burst-3", Prefab = "MalfunctionBurst3", On = typeof(KeremPassiveVfx), Field = "burstFx.Array.data[2]" },
            new() { Strip = "Passive/recharge-tick", Prefab = "RechargeTick", On = typeof(KeremPassiveVfx), Field = "rechargeFx" },                              // K17
            new() { Strip = "Passive/spirit-birth", Prefab = "SpiritBirth", On = typeof(KeremPassiveVfx), Field = "birthFx" },                                  // K18
            new() { Strip = "Passive/spirit-fade", Prefab = "SpiritFade", On = typeof(KeremPassiveVfx), Field = "fadeFx" },
            new() { Strip = "Passive/spirit-idle", Prefab = "SpiritIdle", On = typeof(KeremPassiveVfx), Field = "idleFx", Loop = true },                        // K19
            new() { Strip = "Passive/spirit-dash", Prefab = "SpiritDash", On = typeof(KeremPassiveVfx), Field = "dashFx", Loop = true, Angles = 16 },           // K20
            new() { Strip = "Passive/spirit-hit", Prefab = "SpiritHit", On = typeof(KeremPassiveVfx), Field = "hitFx" },
            new() { Strip = "Passive/spirit-renew", Prefab = "SpiritRenew", On = typeof(KeremPassiveVfx), Field = "renewFx" },                                  // K21
            new() { Strip = "Arcane/arcane-cast", Prefab = "ArcaneCast", Field = "arcaneCastFx", Angles = 16 }, // K22
            new() { Strip = "Arcane/arcane-orb", Prefab = "ArcaneOrb", On = null, Loop = true }, // K23
            new() { Strip = "Arcane/arcane-wake", Prefab = "ArcaneWake", On = null, Loop = true, Angles = 16 },
            new() { Strip = "Arcane/arcane-micro-1", Prefab = "ArcaneMicro1", On = null }, // K24
            new() { Strip = "Arcane/arcane-micro-2", Prefab = "ArcaneMicro2", On = null },
            new() { Strip = "Arcane/arcane-micro-3", Prefab = "ArcaneMicro3", On = null },
            new() { Strip = "Arcane/arcane-collapse", Prefab = "ArcaneCollapse", On = null }, // K25
            new() { Strip = "Converge/pull-streak", Prefab = "PullStreak", On = typeof(KeremConvergeVfx), Field = "streakFx", Loop = true, Angles = 16 }, // K27
            new() { Strip = "Converge/converge-land", Prefab = "ConvergeLand", On = typeof(KeremConvergeVfx), Field = "landFx" }, // K30
            new() { Strip = "Converge/converge-wall", Prefab = "ConvergeWall", On = typeof(KeremConvergeVfx), Field = "wallFx" },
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

        /// <summary>Builds the effect prefabs and the bolt, and wires them onto a loaded Hero_Kerem.</summary>
        public static void Apply(GameObject hero)
        {
            var built = new Dictionary<string, PixelFxSprite>();
            foreach (Fx e in Effects)
            {
                PixelFxSprite fx = BuildEffect(e);
                built[e.Prefab] = fx;
                if (e.On == null) continue;
                var so = new SerializedObject(hero.TryGetComponent(e.On, out Component c) ? c : hero.AddComponent(e.On));
                so.FindProperty(e.Field).objectReferenceValue = fx;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            var vfx = new SerializedObject(hero.GetComponent<KeremVfx>());
            vfx.FindProperty("seizeAreaFx").objectReferenceValue = BuildArea(); // K07
            vfx.ApplyModifiedPropertiesWithoutUndo();

            var converge = new SerializedObject(hero.GetComponent<KeremConvergeVfx>());
            converge.FindProperty("previewFx").objectReferenceValue = BuildGround("ConvergePreview", KeremGroundFx.Shape.Preview, -1); // K26
            converge.FindProperty("pullFx").objectReferenceValue = BuildGround("ConvergePull", KeremGroundFx.Shape.Pull, -1);          // K27
            converge.FindProperty("lineFx").objectReferenceValue = BuildGround("ConvergeLine", KeremGroundFx.Shape.Line, 103);         // K28
            converge.FindProperty("pushFx").objectReferenceValue = BuildGround("ConvergePush", KeremGroundFx.Shape.Push, 102);         // K29
            converge.ApplyModifiedPropertiesWithoutUndo();

            BuildProjectile(BoltPath, DeliveryPath, "Shard", built["ShardBolt"], null, built["ShardShatter"], false, built["ShardPierce"]);
            BuildProjectile(OrbPath, OrbDeliveryPath, "Orb", built["ArcaneWake"], built["ArcaneOrb"], built["ArcaneCollapse"], true,
                built["ArcaneMicro1"], built["ArcaneMicro2"], built["ArcaneMicro3"]);
        }

        private static string PrefabPath(string name)
        {
            if (!AssetDatabase.IsValidFolder(Prefabs)) AssetDatabase.CreateFolder(Path.GetDirectoryName(Prefabs).Replace('\\', '/'), "Kerem");
            string path = Prefabs + "/VFX_Kerem_" + name + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null) AssetDatabase.CopyAsset(TemplatePrefab, path);
            return path;
        }

        private static PixelFxSprite BuildEffect(Fx e)
        {
            string png = Art + e.Strip + ".png";
            Sprite[] frames = AssetDatabase.LoadAllAssetsAtPath(png).OfType<Sprite>()
                .OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1))).ToArray();
            if (frames.Length == 0) throw new FileNotFoundException(png);

            string path = PrefabPath(e.Prefab);
            GameObject go = PrefabUtility.LoadPrefabContents(path);
            try
            {
                go.name = Path.GetFileNameWithoutExtension(path);
                var sr = go.GetComponent<SpriteRenderer>();
                sr.sprite = frames[0];
                sr.drawMode = e.Tiled ? SpriteDrawMode.Tiled : SpriteDrawMode.Simple;
                if (e.Tiled) sr.size = frames[0].bounds.size;
                var so = new SerializedObject(go.GetComponent<PixelFxSprite>());
                SerializedProperty list = so.FindProperty("frames");
                list.arraySize = frames.Length;
                for (int i = 0; i < frames.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
                so.FindProperty("fps").floatValue = e.Fps;
                so.FindProperty("loop").boolValue = e.Loop;
                so.FindProperty("angles").intValue = e.Angles;
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(go, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(go);
            }
            return AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<PixelFxSprite>();
        }

        /// <summary>The cursor area has no strip: KeremSeizeArea draws it at the attack's real radius.</summary>
        private static KeremSeizeArea BuildArea()
        {
            string path = PrefabPath("SeizeArea");
            GameObject go = PrefabUtility.LoadPrefabContents(path);
            try
            {
                go.name = Path.GetFileNameWithoutExtension(path);
                if (go.TryGetComponent(out PixelFxSprite old)) Object.DestroyImmediate(old);
                go.GetComponent<SpriteRenderer>().sprite = null;
                if (!go.TryGetComponent(out KeremSeizeArea _)) go.AddComponent<KeremSeizeArea>();
                PrefabUtility.SaveAsPrefabAsset(go, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(go);
            }
            return AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<KeremSeizeArea>();
        }

        /// <summary>Convergence's floor effects have no strip either: KeremGroundFx draws them along the aim.</summary>
        private static KeremGroundFx BuildGround(string name, KeremGroundFx.Shape shape, int order)
        {
            string path = PrefabPath(name);
            GameObject go = PrefabUtility.LoadPrefabContents(path);
            try
            {
                go.name = Path.GetFileNameWithoutExtension(path);
                if (go.TryGetComponent(out PixelFxSprite old)) Object.DestroyImmediate(old);
                go.GetComponent<SpriteRenderer>().sprite = null;
                if (!go.TryGetComponent(out KeremGroundFx fx)) fx = go.AddComponent<KeremGroundFx>();
                var so = new SerializedObject(fx);
                so.FindProperty("shape").intValue = (int)shape;
                so.FindProperty("sortingOrder").intValue = order;
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(go, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(go);
            }
            return AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<KeremGroundFx>();
        }

        /// <summary>
        /// Kerem's own networked bolt and orb. Copies of the shared needle he used before (same hit radius and behaviour),
        /// with his art; registered as network prefabs and set on his skills, so the other heroes' needle doesn't change.
        /// </summary>
        /// <param name="flight">The part that follows the flight direction.</param>
        /// <param name="body">The orb: a part without a direction, drawn over it. The bolt has none.</param>
        private static void BuildProjectile(string prefabPath, string deliveryPath, string visualName, PixelFxSprite flight, PixelFxSprite body, PixelFxSprite end,
            bool isOrb, params PixelFxSprite[] hits)
        {
            string folder = Path.GetDirectoryName(prefabPath).Replace('\\', '/');
            if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder(Path.GetDirectoryName(folder).Replace('\\', '/'), Path.GetFileName(folder));
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null) AssetDatabase.CopyAsset(BoltTemplate, prefabPath);

            GameObject go = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                go.name = Path.GetFileNameWithoutExtension(prefabPath);
                if (go.TryGetComponent(out CBuilding.Utilities.SpriteBillboard board)) Object.DestroyImmediate(board);
                if (go.TryGetComponent(out SpriteRenderer sr)) Object.DestroyImmediate(sr);

                Transform old = go.transform.Find(visualName);
                if (old != null) Object.DestroyImmediate(old.gameObject);
                var shard = (GameObject)PrefabUtility.InstantiatePrefab(flight.gameObject, go.transform);
                shard.name = visualName;
                shard.transform.localPosition = Vector3.zero;
                Vector3 s = go.transform.localScale;
                shard.transform.localScale = new Vector3(1f / s.x, 1f / s.y, 1f / s.z);

                if (body != null)
                {
                    var core = (GameObject)PrefabUtility.InstantiatePrefab(body.gameObject, shard.transform);
                    core.name = "Body";
                    core.transform.localPosition = Vector3.zero;
                    core.GetComponent<SpriteRenderer>().sortingOrder = shard.GetComponent<SpriteRenderer>().sortingOrder + 1;
                }

                if (!go.TryGetComponent(out AbilityProjectileVfx vfx)) vfx = go.AddComponent<AbilityProjectileVfx>();
                var so = new SerializedObject(vfx);
                so.FindProperty("muzzle").objectReferenceValue = null; // the cast flick is on Kerem himself, once per volley
                so.FindProperty("flightVisual").objectReferenceValue = shard.GetComponent<PixelFxSprite>();
                so.FindProperty("hit").objectReferenceValue = hits[0];
                SerializedProperty more = so.FindProperty("hitVariants");
                more.arraySize = hits.Length - 1;
                for (int i = 1; i < hits.Length; i++) more.GetArrayElementAtIndex(i - 1).objectReferenceValue = hits[i];
                so.FindProperty("end").objectReferenceValue = end;
                so.FindProperty("hitOnTargetBody").boolValue = isOrb;
                so.FindProperty("hitDelay").floatValue = isOrb ? 0.07f : 0f;
                so.FindProperty("hitOnPath").boolValue = !isOrb;
                so.FindProperty("hitOnlyWhenPiercing").boolValue = !isOrb;
                so.ApplyModifiedPropertiesWithoutUndo();

                if (!go.TryGetComponent(out KeremShardVisual start)) start = go.AddComponent<KeremShardVisual>();
                so = new SerializedObject(start);
                so.FindProperty("visual").objectReferenceValue = shard.transform;
                so.FindProperty("holdSeconds").floatValue = isOrb ? 0.1f : 0f; // arcane-cast.js fires on frame 3
                so.FindProperty("joinSeconds").floatValue = isOrb ? 0.09f : 0.14f;
                so.FindProperty("playsArcaneCast").boolValue = isOrb;
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(go);
            }

            var bolt = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            var list = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(NetworkPrefabsPath);
            if (!list.Contains(bolt)) list.Add(new NetworkPrefab { Prefab = bolt });
            // Always saved: Netcode adds new prefabs to the list by itself, but only in memory.
            EditorUtility.SetDirty(list);
            AssetDatabase.SaveAssetIfDirty(list);

            Object delivery = AssetDatabase.LoadMainAssetAtPath(deliveryPath);
            var d = new SerializedObject(delivery);
            d.FindProperty("projectilePrefab").objectReferenceValue = bolt.GetComponent<NetworkObject>();
            d.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(delivery);
            AssetDatabase.SaveAssetIfDirty(delivery);
        }
    }
}
