using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Shapes;
using UnityEditor;
using UnityEngine;

namespace ConvoyPrototype.Editor.Guards
{
    // Game data the Inspector can't stop from being wrong: the convoy's configs within their ranges and with their
    // references set, and every neon shape with the palette and the material it draws with.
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
                if (level.MinRobots < 1 || level.MinRobots > level.MaxRobots)
                {
                    found.Add($"{path}: robots {level.MinRobots}..{level.MaxRobots}, wanted 1 <= min <= max");
                }

                if (level.Spacing <= 0f || level.Speed <= 0f)
                {
                    found.Add($"{path}: spacing and speed must be above 0");
                }

                if (level.Light == null || level.Armored == null)
                {
                    found.Add($"{path}: the light and the armored robot must be set");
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
