#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using NeonRush.Core;

namespace NeonRush.Editor
{
    [InitializeOnLoad]
    public static class NeonRushProjectSetup
    {
        static NeonRushProjectSetup()
        {
            EditorApplication.delayCall += EnsureProject;
        }

        [MenuItem("NEON RUSH/Prepare Android Project")]
        public static void EnsureProject()
        {
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory("Assets/Settings");
            EnsureUrpAsset();
            PlayerSettings.companyName = "NEON RUSH Studio";
            PlayerSettings.productName = "NEON RUSH";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.neonrush.openworld");
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);

            const string scenePath = "Assets/Scenes/Main.unity";
            if (!File.Exists(scenePath))
            {
                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                GameObject bootstrap = new GameObject("NEON_RUSH_BOOTSTRAP");
                bootstrap.AddComponent<GameBootstrap>();
                EditorSceneManager.SaveScene(scene, scenePath);
            }

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(scenePath, true)
            };
            AssetDatabase.SaveAssets();
            Debug.Log("NEON RUSH project setup completed. Build target: Android ARM64.");
        }

        private static void EnsureUrpAsset()
        {
            const string pipelinePath = "Assets/Settings/NEON_RUSH_URP.asset";
            const string rendererPath = "Assets/Settings/NEON_RUSH_Renderer.asset";

            UniversalRenderPipelineAsset pipeline =
                AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);

            if (pipeline == null)
            {
                ScriptableRendererData rendererData =
                    AssetDatabase.LoadAssetAtPath<ScriptableRendererData>(rendererPath);

                if (rendererData == null)
                {
                    UniversalRenderPipelineAsset temporaryAsset =
                        ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();
                    rendererData = temporaryAsset.LoadBuiltinRendererData();
                    if (rendererData == null)
                    {
                        Object.DestroyImmediate(temporaryAsset);
                        throw new System.InvalidOperationException("URP could not create its built-in Universal Renderer data.");
                    }

                    if (string.IsNullOrEmpty(AssetDatabase.GetAssetPath(rendererData)))
                        AssetDatabase.CreateAsset(rendererData, rendererPath);
                    Object.DestroyImmediate(temporaryAsset);
                }

                pipeline = UniversalRenderPipelineAsset.Create(rendererData);
                AssetDatabase.CreateAsset(pipeline, pipelinePath);
            }

            GraphicsSettings.defaultRenderPipeline = pipeline;
            EditorUtility.SetDirty(pipeline);
            AssetDatabase.SaveAssets();
        }
    }
}
#endif