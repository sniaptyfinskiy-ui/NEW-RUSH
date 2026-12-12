#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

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

            if (!(GraphicsSettings.defaultRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset))
                throw new Exception("URP is not assigned. Run NEON RUSH → Prepare Android Project and rebuild.");

            if (PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
                throw new Exception("Android target architecture must be ARM64.");

            string[] scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();

            if (scenes.Length == 0 || !File.Exists("Assets/Scenes/Main.unity"))
                throw new Exception("Main.unity is missing or no enabled scene is configured for the Android build.");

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