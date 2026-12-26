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

        private const string KeremData = "Assets/_Project/Data/Heroes/Gladiators/Kerem/";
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
            new() { Strip = "Arcane/arcane-orb", Prefab = "ArcaneOrb", On = null, Loop = true, Angles = 16 }, // K23
            new() { Strip = "Arcane/arcane-micro-1", Prefab = "ArcaneMicro1", On = null }, // K24
            new() { Strip = "Arcane/arcane-micro-2", Prefab = "ArcaneMicro2", On = null },
            new() { Strip = "Arcane/arcane-micro-3", Prefab = "ArcaneMicro3", On = null },
            new() { Strip = "Arcane/arcane-collapse", Prefab = "ArcaneCollapse", On = null }, // K25
            new() { Strip = "Converge/pull-streak", Prefab = "PullStreak", On = typeof(KeremConvergeVfx), Field = "streakFx", Loop = true, Angles = 16 }, // K27
            new() { Strip = "Converge/converge-land", Prefab = "ConvergeLand", On = typeof(KeremConvergeVfx), Field = "landFx" }, // K30
            new() { Strip = "Converge/converge-wall", Prefab = "ConvergeWall", On = typeof(KeremConvergeVfx), Field = "wallFx" },
            new() { Strip = "Singularity/sing-target", Prefab = "SingTarget", On = typeof(KeremUltimateVfx), Field = "targetFx", Loop = true }, // K31
            new() { Strip = "Singularity/sing-takeoff", Prefab = "SingTakeoff", On = typeof(KeremUltimateVfx), Field = "takeoffFx" }, // K32
            new() { Strip = "Singularity/sing-pyre", Prefab = "SingPyre", On = null, Loop = true }, // K33
            new() { Strip = "Singularity/sing-pyre-out", Prefab = "SingPyreOut", On = null },
            new() { Strip = "Singularity/ignite", Prefab = "Ignite", On = typeof(KeremIgniteVfx), Field = "igniteFx", Loop = true }, // K35
            new() { Strip = "Singularity/sing-impact-ground", Prefab = "SingImpactGround", On = typeof(KeremUltimateVfx), Field = "impactGroundFx" }, // K36
            new() { Strip = "Singularity/sing-impact-front", Prefab = "SingImpactFront", On = typeof(KeremUltimateVfx), Field = "impactFrontFx" },
            new() { Strip = "Singularity/sing-ascend", Prefab = "SingAscend", On = typeof(KeremUltimateVfx), Field = "ascendFx" }, // K37
            new() { Strip = "Singularity/sing-aura-back", Prefab = "SingAuraBack", On = typeof(KeremUltimateVfx), Field = "auraBackFx", Loop = true }, // K38
            new() { Strip = "Singularity/sing-aura-front", Prefab = "SingAuraFront", On = typeof(KeremUltimateVfx), Field = "auraFrontFx", Loop = true },
            new() { Strip = "Singularity/sing-overlay-bolt", Prefab = "SingOverlayBolt", On = null, Loop = true, Angles = 16 }, // K40
            new() { Strip = "Singularity/sing-overlay-orb", Prefab = "SingOverlayOrb", On = null, Loop = true, Angles = 16 },
            new() { Strip = "Singularity/sing-ready", Prefab = "SingReady", On = typeof(KeremUltimateVfx), Field = "readyFx", Loop = true }, // K41
            new() { Strip = "Singularity/sing-ready-glint", Prefab = "SingReadyGlint", On = typeof(KeremUltimateVfx), Field = "readyGlintFx", Loop = true },
            new() { Strip = "Singularity/sing-gather-ground", Prefab = "SingGatherGround", On = typeof(KeremUltimateVfx), Field = "gatherGroundFx" }, // K42
            new() { Strip = "Singularity/sing-gather-front", Prefab = "SingGatherFront", On = typeof(KeremUltimateVfx), Field = "gatherFrontFx" },
            new() { Strip = "Singularity/sing-nova-ground", Prefab = "SingNovaGround", On = typeof(KeremUltimateVfx), Field = "novaGroundFx" }, // K43
            new() { Strip = "Singularity/sing-nova-front", Prefab = "SingNovaFront", On = typeof(KeremUltimateVfx), Field = "novaFrontFx" },
            new() { Strip = "Singularity/sing-end", Prefab = "SingEnd", On = typeof(KeremUltimateVfx), Field = "endFx" }, // K44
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
            converge.FindProperty("sweepFx").objectReferenceValue = BuildGround("ConvergeSweep", KeremGroundFx.Shape.Sweep, -1);
            converge.ApplyModifiedPropertiesWithoutUndo();

            var ult = new SerializedObject(hero.GetComponent<KeremUltimateVfx>());
            ult.FindProperty("streakFx").objectReferenceValue = BuildGround("SingStreak", KeremGroundFx.Shape.Streak, 102); // K34
            ult.FindProperty("shockFx").objectReferenceValue = BuildGround("SingShock", KeremGroundFx.Shape.Shock, -1);
            ult.ApplyModifiedPropertiesWithoutUndo();
            var ignite = new SerializedObject(hero.GetComponent<KeremIgniteVfx>());
            ignite.FindProperty("burnEffect").objectReferenceValue = AssetDatabase.LoadMainAssetAtPath(KeremData + "Effects/Fx_Kerem_Burn.asset");
            ignite.ApplyModifiedPropertiesWithoutUndo();
            BuildStamps(hero);
            BuildZone("PF_Kerem_Burn_Pyre", "Del_Kerem_OriginBurn", KeremBurnZone.Look.Pyre, built["SingPyre"], built["SingPyreOut"]); // K33
            BuildZone("PF_Kerem_Burn_Trace", "Del_Kerem_Trace", KeremBurnZone.Look.Patch, null, null);                                // K39
            BuildZone("PF_Kerem_Burn_Trail", "Del_Kerem_TrailBurn", KeremBurnZone.Look.None, null, null);                             // under K34

            BuildProjectile(BoltPath, DeliveryPath, "Shard", built["ShardBolt"], built["SingOverlayBolt"], built["ShardShatter"], false, built["ShardPierce"]);
            BuildProjectile(OrbPath, OrbDeliveryPath, "Orb", built["ArcaneOrb"], built["SingOverlayOrb"], built["ArcaneCollapse"], true,
                built["ArcaneMicro1"], built["ArcaneMicro2"], built["ArcaneMicro3"]);
            ApplyHud(hero);
        }

        /// <summary>His ability icons (I01-I07) and KeremHud's charges, Singularity bar and cursor (U01-U03).</summary>
        private static void ApplyHud(GameObject hero)
        {
            const string Icons = "Assets/_Project/Art/Sprites/UI/Icons/Kerem/icon-", Parts = "Assets/_Project/Art/Sprites/UI/Kerem/";
            Sprite Icon(string n) => AssetDatabase.LoadAllAssetsAtPath(Icons + n + ".png").OfType<Sprite>().FirstOrDefault() ?? throw new FileNotFoundException(n);

            SetSprite("Ability_Kerem_Skill1", "icon", Icon("arcane"));
            SetSprite("Ability_Kerem_Skill2", "icon", Icon("converge"));
            SetSprite("Ability_Kerem_Ultimate", "icon", Icon("ult"));
            SetSprite("Ability_Kerem_Ultimate", "explosionIcon", Icon("nova"));
            SetSprite("HeroStats_Kerem", "PassiveIcon", Icon("passive"));

            var so = new SerializedObject(hero.TryGetComponent(out CBuilding.UI.KeremHud hud) ? hud : hero.AddComponent<CBuilding.UI.KeremHud>());
            so.FindProperty("primaryIcon").objectReferenceValue = Icon("primary");
            so.FindProperty("seizeIcon").objectReferenceValue = Icon("seize");
            LoadFrames(so.FindProperty("orbPip"), Parts + "ui-charge-orb.png");
            LoadFrames(so.FindProperty("diamondPip"), Parts + "ui-charge-diamond.png");
            so.FindProperty("barFrame").objectReferenceValue = AssetDatabase.LoadAllAssetsAtPath(Parts + "ui-sing-bar-frame.png").OfType<Sprite>().First();
            LoadFrames(so.FindProperty("barFill"), Parts + "ui-sing-bar-fill.png");
            LoadFrames(so.FindProperty("barTip"), Parts + "ui-sing-bar-tip.png");
            LoadFrames(so.FindProperty("barFull"), Parts + "ui-sing-bar-full.png");
            so.FindProperty("aimCursor").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Texture2D>(Parts + "cursor-aim.png");
            so.FindProperty("clawCursor").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Texture2D>(Parts + "cursor-claw.png");
            so.ApplyModifiedPropertiesWithoutUndo();

            void SetSprite(string asset, string field, Sprite sprite)
            {
                string path = AssetDatabase.FindAssets(asset, new[] { KeremData.TrimEnd('/') }).Select(AssetDatabase.GUIDToAssetPath).First(p => Path.GetFileNameWithoutExtension(p) == asset);
                Object target = AssetDatabase.LoadMainAssetAtPath(path);
                var data = new SerializedObject(target);
                data.FindProperty(field).objectReferenceValue = sprite;
                data.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(target);
                AssetDatabase.SaveAssetIfDirty(target);
            }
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
        /// <param name="wrap">Laid over it in Ultimate Mode (K40).</param>
        private static void BuildProjectile(string prefabPath, string deliveryPath, string visualName, PixelFxSprite flight, PixelFxSprite wrap, PixelFxSprite end,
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

                // the visual is all it has for children (a renamed or missing one must go too)
                for (int i = go.transform.childCount - 1; i >= 0; i--) Object.DestroyImmediate(go.transform.GetChild(i).gameObject);
                var shard = (GameObject)PrefabUtility.InstantiatePrefab(flight.gameObject, go.transform);
                shard.name = visualName;
                shard.transform.localPosition = Vector3.zero;
                Vector3 s = go.transform.localScale;
                shard.transform.localScale = new Vector3(1f / s.x, 1f / s.y, 1f / s.z);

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
                so.FindProperty("hitRepeats").intValue = isOrb ? 3 : 1; // as many as Fx_Kerem_S1_MicroExplosion deals
                so.FindProperty("hitRepeatInterval").floatValue = 0.12f;
                so.FindProperty("hitRepeatScatter").floatValue = isOrb ? 0.35f : 0f;
                so.FindProperty("hitOnPath").boolValue = !isOrb;
                so.FindProperty("hitOnlyWhenPiercing").boolValue = !isOrb;
                so.ApplyModifiedPropertiesWithoutUndo();

                if (!go.TryGetComponent(out KeremShardVisual start)) start = go.AddComponent<KeremShardVisual>();
                so = new SerializedObject(start);
                so.FindProperty("visual").objectReferenceValue = shard.transform;
                so.FindProperty("holdSeconds").floatValue = isOrb ? 0.1f : 0f; // arcane-cast.js fires on frame 3
                so.FindProperty("joinSeconds").floatValue = isOrb ? 0.09f : 0.14f;
                so.FindProperty("playsArcaneCast").boolValue = isOrb;
                so.FindProperty("smokes").boolValue = isOrb;
                so.FindProperty("flameWrap").objectReferenceValue = wrap;
                so.FindProperty("trace").intValue = (int)(isOrb ? KeremStamps.Kind.Medium : KeremStamps.Kind.Thin);
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(go);
            }

            Register(prefabPath, deliveryPath, "projectilePrefab");
        }

        /// <summary>Kerem's trails (K23 smoke, K39 burning floor): a few drawings of each, so they don't repeat.</summary>
        private static void BuildStamps(GameObject hero)
        {
            var so = new SerializedObject(hero.GetComponent<KeremStamps>());
            so.FindProperty("material").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(TemplatePrefab).GetComponent<SpriteRenderer>().sharedMaterial;
            SerializedProperty sheets = so.FindProperty("sheets");
            sheets.arraySize = 4;
            Fill(KeremStamps.Kind.Smoke, "Arcane/arcane-smoke", 5, 0.17f, 0.12f, 99);
            Fill(KeremStamps.Kind.Thin, "Singularity/burn-trace-thin", 3, 0.2f, 0.04f, -1);
            Fill(KeremStamps.Kind.Medium, "Singularity/burn-trace-medium", 3, 0.42f, 0.06f, -1);
            Fill(KeremStamps.Kind.Patch, "Singularity/burn-trace-patch", 2, 1.4f, 0f, -1);
            so.ApplyModifiedPropertiesWithoutUndo();

            void Fill(KeremStamps.Kind kind, string strip, int variants, float spacing, float scatter, int order)
            {
                SerializedProperty sheet = sheets.GetArrayElementAtIndex((int)kind), frames = sheet.FindPropertyRelative("textures");
                frames.arraySize = variants;
                for (int v = 0; v < variants; v++) LoadFrames(frames.GetArrayElementAtIndex(v).FindPropertyRelative("frames"), Art + strip + "-" + (v + 1) + ".png");
                sheet.FindPropertyRelative("spacing").floatValue = spacing;
                sheet.FindPropertyRelative("scatter").floatValue = scatter;
                sheet.FindPropertyRelative("sortingOrder").intValue = order;
            }
        }

        private static void LoadFrames(SerializedProperty list, string png)
        {
            Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(png).OfType<Sprite>().OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1))).ToArray();
            if (sprites.Length == 0) throw new FileNotFoundException(png);
            list.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
        }

        /// <summary>
        /// A burning zone of the ultimate. They used to borrow Test_Skill_Poison, which is saved switched off, so its
        /// AbilityZone never ran; Kerem's own are on, and look like his fire.
        /// </summary>
        private static void BuildZone(string name, string delivery, KeremBurnZone.Look look, PixelFxSprite pyre, PixelFxSprite pyreOut)
        {
            string path = KeremData + "Prefabs/" + name + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null)
            {
                var fresh = new GameObject(name, typeof(NetworkObject), typeof(CBuilding.Abilities.Delivery.AbilityZone), typeof(KeremBurnZone));
                PrefabUtility.SaveAsPrefabAsset(fresh, path);
                Object.DestroyImmediate(fresh);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
            GameObject go = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var so = new SerializedObject(go.GetComponent<KeremBurnZone>());
                so.FindProperty("look").intValue = (int)look;
                so.FindProperty("pyreFx").objectReferenceValue = pyre;
                so.FindProperty("pyreOutFx").objectReferenceValue = pyreOut;
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(go, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(go);
            }
            Register(path, KeremData + "Delivers/" + delivery + ".asset", "zonePrefab");
        }

        /// <summary>Makes it a network prefab and sets it on the skill's delivery.</summary>
        private static void Register(string prefabPath, string deliveryPath, string field)
        {
            var bolt = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            var list = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(NetworkPrefabsPath);
            if (!list.Contains(bolt)) list.Add(new NetworkPrefab { Prefab = bolt });
            // Always saved: Netcode adds new prefabs to the list by itself, but only in memory.
            EditorUtility.SetDirty(list);
            AssetDatabase.SaveAssetIfDirty(list);

            Object delivery = AssetDatabase.LoadMainAssetAtPath(deliveryPath);
            var d = new SerializedObject(delivery);
            d.FindProperty(field).objectReferenceValue = bolt.GetComponent<NetworkObject>();
            d.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(delivery);
            AssetDatabase.SaveAssetIfDirty(delivery);
        }
    }
}
