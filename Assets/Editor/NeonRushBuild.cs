#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace NeonRush.Editor
{
    public static class NeonRushBuild
    {
        public static void BuildAndroid()
        {
            NeonRushProjectSetup.EnsureProject();

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(
                    BuildTargetGroup.Android, BuildTarget.Android);
                if (!switched)
                    throw new Exception("Could not switch Unity to the Android build target. Install the Android Build Support module.");
            }

            string[] scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();

            if (scenes.Length == 0)
                throw new Exception("No enabled scenes are configured for the Android build.");

            const string outputPath = "build/Android/NEON-RUSH.apk";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = BuildOptions.Development | BuildOptions.AllowDebugging
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("NEON RUSH Android build failed: " + report.summary.result +
                    ". Check the Unity build log for compiler or Android toolchain errors.");

            Debug.Log("NEON RUSH Android APK built: " + outputPath +
                " | Size: " + report.summary.totalSize + " bytes");
        }
    }
}
#endif