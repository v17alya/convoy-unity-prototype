using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Feel;
using ConvoyPrototype.Game.Settings;
using ConvoyPrototype.Game.Shapes;
using ConvoyPrototype.Game.Turret;
using ConvoyPrototype.UI.Screens;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace ConvoyPrototype.Editor.Guards
{
    // Game data the Inspector can't stop from being wrong: the convoy's configs within their ranges and with their
    // references set (the blast's too), the turret's values above 0, the feel and effect configs there and within
    // their ranges, the tuning's defaults a playable balance, every robot view with its parts wired and its HP bar
    // and blast radius in their bands, the lead and target marks in theirs, and every neon shape with the palette and
    // the material it draws with.
    public static class ContentRules
    {
        private const string MissingReference = "{fileID: 0}";

        private static readonly string[] s_shapeReferences = { "_palette", "_material" };

        public static List<string> CheckConvoyConfigs()
        {
            var found = new List<string>();
            var levels = Load<LevelConfig>().ToList();
            if (levels.Count == 0)
            {
                found.Add("no LevelConfig asset");
            }

            foreach (LevelConfig level in levels)
            {
                string path = AssetDatabase.GetAssetPath(level);
                if (level.Spacing <= 0f || level.Speed <= 0f || level.HitFlashTime <= 0f)
                {
                    found.Add($"{path}: spacing, speed and the hit flash time must be above 0");
                }

                if (level.Light == null || level.Armored == null)
                {
                    found.Add($"{path}: the light and the armored robot must be set");
                }

                if (level.Explosive == null || !level.Explosive.IsExplosive)
                {
                    found.Add($"{path}: the explosive robot must be set and explosive");
                }
            }

            var blasts = Load<BlastConfig>().ToList();
            if (blasts.Count == 0)
            {
                found.Add("no BlastConfig asset");
            }

            foreach (BlastConfig blast in blasts)
            {
                if (blast.RadiusMargin < 0f)
                {
                    found.Add($"{AssetDatabase.GetAssetPath(blast)}: the radius margin must not be below 0");
                }
            }

            var leadMarks = Load<LeadMarkConfig>().ToList();
            if (leadMarks.Count == 0)
            {
                found.Add("no LeadMarkConfig asset");
            }

            foreach (LeadMarkConfig leadMark in leadMarks)
            {
                if (leadMark.BadgeOffset <= 0f || leadMark.BadgeRadius <= 0f || leadMark.SmoothTime <= 0f || leadMark.MaxAngularSpeed <= 0f
                    || leadMark.CandidateCount < 2 || leadMark.ClearanceMargin < 0f || leadMark.ReturnDwell < 0f)
                {
                    found.Add($"{AssetDatabase.GetAssetPath(leadMark)}: badge offset, radius, smooth time and speed must be above 0, candidates at least 2, margin and return dwell not below 0");
                }

                // The arc must stay above the ring: within (0, 180) degrees, with the preferred angle on it.
                if (leadMark.MinAngle <= 0f || leadMark.MaxAngle >= 180f || leadMark.PreferredAngle < leadMark.MinAngle || leadMark.PreferredAngle > leadMark.MaxAngle)
                {
                    found.Add($"{AssetDatabase.GetAssetPath(leadMark)}: the arc must lie within (0, 180) degrees and hold the preferred angle");
                }

                // The preferred spot must leave every robot's own HP bar uncovered.
                foreach (RobotConfig robot in Load<RobotConfig>())
                {
                    if (robot.ViewPrefab != null
                        && LeadBadge.BarClearance(robot.ViewPrefab.HpBarBounds, leadMark, leadMark.PreferredAngle) <= leadMark.ClearanceMargin)
                    {
                        found.Add($"{AssetDatabase.GetAssetPath(leadMark)}: the preferred angle puts the badge on the HP bar of {robot.name}");
                    }
                }
            }

            foreach (RobotConfig robot in Load<RobotConfig>())
            {
                string path = AssetDatabase.GetAssetPath(robot);
                if (robot.Hp < 1 || robot.Radius <= 0f)
                {
                    found.Add($"{path}: HP must be at least 1 and the radius above 0");
                }

                if (robot.ViewPrefab == null)
                {
                    found.Add($"{path}: no view prefab");
                }
            }

            return found;
        }

        public static List<string> CheckTurretConfigs()
        {
            var found = new List<string>();
            var turrets = Load<TurretConfig>().ToList();
            if (turrets.Count == 0)
            {
                found.Add("no TurretConfig asset");
            }

            foreach (TurretConfig turret in turrets)
            {
                if (turret.TurnSpeed <= 0f || turret.BarrelLength <= 0f || turret.BulletSpeed <= 0f || turret.BulletRadius <= 0f || turret.Damage < 1)
                {
                    found.Add($"{AssetDatabase.GetAssetPath(turret)}: turn speed, barrel length, bullet speed, bullet radius and damage must be above 0");
                }
            }

            var feels = Load<FeelConfig>().ToList();
            if (feels.Count == 0)
            {
                found.Add("no FeelConfig asset");
            }

            // A hit-stop past a few frames reads as a freeze, not a punch.
            foreach (FeelConfig feel in feels)
            {
                if (feel.HitStop < 0f || feel.HitStop > 0.1f || feel.DestroyShake < 0f || feel.BlastShake < feel.DestroyShake
                    || feel.DestroyShakeTime <= 0f || feel.BlastShakeTime <= 0f || feel.ShakeFrequency <= 0f || feel.HitHapticInterval < 0f)
                {
                    found.Add($"{AssetDatabase.GetAssetPath(feel)}: hit-stop within 0..0.1 s, shakes not below 0 with the blast's at least the destroy's, shake times and frequency above 0, haptic interval not below 0");
                }
            }

            if (!Load<ShotFxConfig>().Any())
            {
                found.Add("no ShotFxConfig asset");
            }

            if (!Load<BlastFxConfig>().Any())
            {
                found.Add("no BlastFxConfig asset");
            }

            var reactors = Load<ReactorFxConfig>().ToList();
            if (reactors.Count == 0)
            {
                found.Add("no ReactorFxConfig asset");
            }

            // The label comes within the tension, and the alarm and the pulse only quicken toward impact.
            foreach (ReactorFxConfig reactor in reactors)
            {
                if (reactor.LabelTime > reactor.TensionTime || reactor.BeepIntervalLast > reactor.BeepInterval || reactor.CalmPulseRate > reactor.DangerPulseRate)
                {
                    found.Add($"{AssetDatabase.GetAssetPath(reactor)}: the label time within the tension time, the last beep interval not above the first, the calm pulse not above the danger pulse");
                }

                // The world's IMPACT label and the HUD timer's warning start together.
                foreach (ScreensConfig screens in Load<ScreensConfig>())
                {
                    if (!Mathf.Approximately(reactor.LabelTime, screens.TimerWarnSeconds))
                    {
                        found.Add($"{AssetDatabase.GetAssetPath(reactor)}: label time {reactor.LabelTime} s, the HUD warns at {screens.TimerWarnSeconds} s");
                    }
                }
            }

            return found;
        }

        // The tuning's defaults are the game's balance: the convoy's size and explosives, the blast and the fire rate
        // come from there alone.
        public static List<string> CheckTuningDefaults()
        {
            var found = new List<string>();
            var tunings = Load<TuningConfig>().ToList();
            if (tunings.Count == 0)
            {
                found.Add("no TuningConfig asset");
            }

            foreach (TuningConfig tuning in tunings)
            {
                string path = AssetDatabase.GetAssetPath(tuning);
                if (tuning.RobotsMin < 1 || tuning.RobotsMin > tuning.RobotsMax)
                {
                    found.Add($"{path}: robots {tuning.RobotsMin}..{tuning.RobotsMax}, wanted 1 <= min <= max");
                }

                if (tuning.Explosives < 0 || tuning.Explosives > tuning.RobotsMin - 1)
                {
                    found.Add($"{path}: {tuning.Explosives} explosives, wanted 0..{tuning.RobotsMin - 1} (behind the head of the shortest convoy)");
                }

                if (tuning.BlastDamage < 1 || tuning.BlastReach < 1 || tuning.FireRate <= 0f)
                {
                    found.Add($"{path}: blast damage and reach must be at least 1 and the fire rate above 0");
                }

                // The robots' configs hold the HP, so its multiplier starts neutral; the chain's speed multiplier is
                // part of the balance.
                if (!Mathf.Approximately(tuning.RobotHp, 1f) || tuning.ChainSpeed <= 0f)
                {
                    found.Add($"{path}: the HP multiplier must default to 1 and the speed multiplier be above 0");
                }
            }

            return found;
        }

        public static List<string> CheckRobotViews()
        {
            var found = new List<string>();
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                foreach (MarkView mark in prefab.GetComponentsInChildren<MarkView>(true))
                {
                    int band = mark is LeadMarkView ? SortingBands.Lead : SortingBands.Target;
                    if (mark.GetComponent<SortingGroup>().sortingOrder != band)
                    {
                        found.Add($"{path}: {mark.name} must sort in its band ({band})");
                    }

                    if (mark is LeadMarkView)
                    {
                        found.AddRange(MissingReferences(path, mark.name, new SerializedObject(mark), "_badge"));
                    }
                }

                foreach (RobotView view in prefab.GetComponentsInChildren<RobotView>(true))
                {
                    var serialized = new SerializedObject(view);
                    found.AddRange(MissingReferences(path, view.name, serialized, "_body", "_hpBar"));
                    SerializedProperty flash = serialized.FindProperty("_flash");
                    for (int i = 0; i < flash.arraySize; i++)
                    {
                        if (flash.GetArrayElementAtIndex(i).objectReferenceValue == null)
                        {
                            found.Add($"{path}: {view.name} has an empty flash renderer {i}");
                        }
                    }

                    if (serialized.FindProperty("_blastRadius").objectReferenceValue is BlastRadiusView radius)
                    {
                        found.AddRange(MissingReferences(path, radius.name, new SerializedObject(radius), "_palette", "_material", "_fill", "_ring"));
                        if (radius.GetComponent<SortingGroup>().sortingOrder != SortingBands.BlastRadius)
                        {
                            found.Add($"{path}: {radius.name} must sort in the BlastRadius band ({SortingBands.BlastRadius})");
                        }
                    }

                    if (serialized.FindProperty("_hpBar").objectReferenceValue is not HpBarView bar)
                    {
                        continue;
                    }

                    found.AddRange(MissingReferences(path, bar.name, new SerializedObject(bar), "_palette", "_material", "_track", "_fill"));
                    if (bar.GetComponent<SortingGroup>().sortingOrder != SortingBands.RobotHud)
                    {
                        found.Add($"{path}: {bar.name} must sort in the RobotHud band ({SortingBands.RobotHud})");
                    }
                }
            }

            foreach (RobotConfig robot in Load<RobotConfig>())
            {
                if (robot.IsExplosive && robot.ViewPrefab != null && new SerializedObject(robot.ViewPrefab).FindProperty("_blastRadius").objectReferenceValue == null)
                {
                    found.Add($"{AssetDatabase.GetAssetPath(robot)}: an explosive robot's view must show its blast radius");
                }
            }

            return found;
        }

        public static List<string> CheckNeonShapes()
        {
            var found = new List<string>();
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                foreach (NeonShape shape in prefab.GetComponentsInChildren<NeonShape>(true))
                {
                    var serialized = new SerializedObject(shape);
                    if (serialized.FindProperty("_palette").objectReferenceValue == null || serialized.FindProperty("_material").objectReferenceValue == null)
                    {
                        found.Add($"{path}: {shape.name} has no palette or no material");
                    }
                }
            }

            // Scene objects are read from the files of the build scenes, so the check opens no scene.
            string script = ScriptGuid(typeof(NeonShape));
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (!scene.enabled)
                {
                    continue;
                }

                if (!File.Exists(scene.path))
                {
                    found.Add($"{scene.path}: a build scene with no file");
                    continue;
                }

                found.AddRange(CheckSceneText(scene.path, File.ReadAllText(scene.path), script, guid => AssetDatabase.GUIDToAssetPath(guid).Length > 0));
            }

            return found;
        }

        // A scene file's neon shapes, and the palette and material overrides of its prefab instances: a reference
        // cleared to nothing or pointing at an asset that no longer exists.
        internal static List<string> CheckSceneText(string path, string yaml, string neonShapeScript, Func<string, bool> assetExists)
        {
            var found = new List<string>();
            foreach (string block in yaml.Split(new[] { "\n--- " }, StringSplitOptions.None))
            {
                if (block.Contains("guid: " + neonShapeScript, StringComparison.Ordinal))
                {
                    foreach (string field in s_shapeReferences)
                    {
                        Match reference = Regex.Match(block, "\n  " + field + ": (\\{[^}\n]*\\})");
                        if (!reference.Success || IsBroken(reference.Groups[1].Value, assetExists))
                        {
                            found.Add($"{path}: a Neon Shape has no {field.TrimStart('_')} or a missing one");
                        }
                    }
                }

                if (block.Contains("\nPrefabInstance:", StringComparison.Ordinal))
                {
                    foreach (Match modification in Regex.Matches(block, "propertyPath: (_palette|_material)\\s*\n\\s*value:[^\n]*\n\\s*objectReference: (\\{[^}\n]*\\})"))
                    {
                        if (IsBroken(modification.Groups[2].Value, assetExists))
                        {
                            found.Add($"{path}: a prefab instance overrides {modification.Groups[1].Value.TrimStart('_')} with none or a missing one");
                        }
                    }
                }
            }

            return found;
        }

        private static IEnumerable<T> Load<T>()
            where T : UnityEngine.Object
        {
            return AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { "Assets/_Project" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)));
        }

        private static IEnumerable<string> MissingReferences(string path, string objectName, SerializedObject serialized, params string[] fields)
        {
            foreach (string field in fields)
            {
                if (serialized.FindProperty(field).objectReferenceValue == null)
                {
                    yield return $"{path}: {objectName} has no {field.TrimStart('_')}";
                }
            }
        }

        private static string ScriptGuid(Type type)
        {
            return AssetDatabase.FindAssets("t:MonoScript " + type.Name)
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path => AssetDatabase.LoadAssetAtPath<MonoScript>(path).GetClass() == type)
                .Select(AssetDatabase.AssetPathToGUID)
                .Single();
        }

        private static bool IsBroken(string reference, Func<string, bool> assetExists)
        {
            if (reference == MissingReference)
            {
                return true;
            }

            Match guid = Regex.Match(reference, "guid: ([0-9a-f]+)");
            return guid.Success && !assetExists(guid.Groups[1].Value);
        }
    }
}
