using System;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ConvoyPrototype.Editor.Builds
{
    // Builds a Build Profile asset to Builds/<Platform>/<profile>/. A profile that isn't a development build gets
    // the release Player settings for the build only.
    public static class ProfileBuilds
    {
        public const string ProfilesFolder = "Assets/_Project/Content/Configs/Editor/BuildProfiles/";
        private const string MenuRoot = MenuPaths.Root + "Build/";

        private static readonly BuildTarget[] s_batchingTargets = { BuildTarget.Android, BuildTarget.iOS, BuildTarget.WebGL };

        [MenuItem(MenuRoot + "Android Release")]
        public static void BuildAndroidRelease()
        {
            Build("Android_Release");
        }

        [MenuItem(MenuRoot + "Android Dev")]
        public static void BuildAndroidDev()
        {
            Build("Android_Dev");
        }

        [MenuItem(MenuRoot + "Web Release")]
        public static void BuildWebRelease()
        {
            Build("Web_Release");
        }

        [MenuItem(MenuRoot + "Web Dev")]
        public static void BuildWebDev()
        {
            Build("Web_Dev");
        }

        // outputPath overrides the default folder (an .apk file path on Android).
        public static BuildReport Build(string profileName, string outputPath = null)
        {
            BuildProfile profile = AssetDatabase.LoadAssetAtPath<BuildProfile>(ProfilesFolder + profileName + ".asset");
            if (profile == null)
            {
                throw new ArgumentException($"No Build Profile {profileName} in {ProfilesFolder}", nameof(profileName));
            }

            var serialized = new SerializedObject(profile);
            var target = (BuildTarget)serialized.FindProperty("m_BuildTarget").intValue;
            bool isDevelopment = serialized.FindProperty("m_PlatformBuildProfile.m_Development").boolValue;
            var options = new BuildPlayerWithProfileOptions
            {
                buildProfile = profile,
                locationPathName = outputPath ?? DefaultPath(target, profileName),
            };

            // During a build Input System adds its settings to Preloaded Assets and a platform's dynamic batching
            // turns off; both go back afterwards.
            UnityEngine.Object[] preloaded = PlayerSettings.GetPreloadedAssets();
            bool[] dynamicBatching = Array.ConvertAll(s_batchingTargets, PlayerSettings.GetDynamicBatchingForPlatform);
            ReleasePlayerSettings release = isDevelopment ? null : ReleasePlayerSettings.Apply();
            try
            {
                BuildReport report = BuildPipeline.BuildPlayer(options);
                BuildSummary summary = report.summary;
                Debug.Log($"{profileName}: {summary.result}, {summary.totalSize} bytes, {summary.totalTime}, {summary.outputPath}");
                return report;
            }
            finally
            {
                release?.Dispose();
                PlayerSettings.SetPreloadedAssets(preloaded);
                for (int i = 0; i < s_batchingTargets.Length; i++)
                {
                    PlayerSettings.SetDynamicBatchingForPlatform(s_batchingTargets[i], dynamicBatching[i]);
                }

                // The build saves ProjectSettings.asset with its own values; only SaveAssets writes it again, and
                // no call saves that file alone.
                AssetDatabase.SaveAssets();
            }
        }

        private static string DefaultPath(BuildTarget target, string profileName)
        {
            string folder = $"Builds/{target}/{profileName}";
            return target == BuildTarget.Android ? $"{folder}/{profileName}.apk" : folder;
        }
    }
}
