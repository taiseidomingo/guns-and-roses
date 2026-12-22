using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GunsAndRoses.EditorTools
{
    /// <summary>
    /// Applies the project's baseline settings. Safe to run again: existing URP assets and
    /// scenes are kept, but the player settings below are reset to these values.
    /// </summary>
    public static class ProjectSetup
    {
        // Permanent once the game is published on Google Play. Change it before then if needed.
        private const string ApplicationId = "com.taiseidomingo.gunsandroses";

        private const string RendererPath = "Assets/_Project/Settings/URP_Renderer.asset";
        private const string PipelinePath = "Assets/_Project/Settings/URP_Asset.asset";
        private const string BootScenePath = "Assets/_Project/Scenes/Boot.unity";

        [MenuItem("Guns and Roses/Apply Project Settings", priority = 0)]
        public static void Apply()
        {
            // Creating the boot scene replaces the open one, so offer to save it first.
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            EditorSettings.serializationMode = SerializationMode.ForceText;
            VersionControlSettings.mode = "Visible Meta Files";

            ApplyPlayerSettings();
            EnsureUrp();
            EnsureBootScene();
            AssetDatabase.SaveAssets();

            // Last, because switching platform reimports assets and reloads scripts.
            SwitchToAndroid();
            Debug.Log("Guns and Roses: project settings applied.");
        }

        private static void ApplyPlayerSettings()
        {
            PlayerSettings.productName = "Guns and Roses";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, ApplicationId);
            PlayerSettings.colorSpace = ColorSpace.Linear;

            // Landscape only, in either direction.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            // Google Play requires 64-bit code, which Unity only builds with IL2CPP.
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel36;

            // Offline-first: do not request internet access unless something in the build uses it.
            PlayerSettings.Android.forceInternetPermission = false;

            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(
                BuildTarget.Android,
                new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });
        }

        private static void EnsureUrp()
        {
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (pipeline == null)
            {
                pipeline = UniversalRenderPipelineAsset.Create(EnsureRenderer());
                AssetDatabase.CreateAsset(pipeline, PipelinePath);
            }

            GraphicsSettings.defaultRenderPipeline = pipeline;
        }

        private static UniversalRendererData EnsureRenderer()
        {
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            if (renderer != null)
            {
                return renderer;
            }

            string urpPackage = UniversalRenderPipelineAsset.packagePath;
            renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            renderer.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>(
                urpPackage + "/Runtime/Data/PostProcessData.asset");
            Directory.CreateDirectory(Path.GetDirectoryName(RendererPath));
            AssetDatabase.CreateAsset(renderer, RendererPath);
            ResourceReloader.ReloadAllNullIn(renderer, urpPackage);
            return renderer;
        }

        private static void EnsureBootScene()
        {
            if (!File.Exists(BootScenePath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(BootScenePath));
                var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                if (!EditorSceneManager.SaveScene(scene, BootScenePath))
                {
                    throw new BuildFailedException("Could not save " + BootScenePath);
                }
            }

            if (EditorBuildSettings.scenes.Length == 0)
            {
                EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(BootScenePath, true) };
            }
        }

        private static void SwitchToAndroid()
        {
            if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
            {
                return;
            }

            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(NamedBuildTarget.Android, BuildTarget.Android))
            {
                throw new BuildFailedException(
                    "Could not switch to Android. Add Android Build Support to this editor in Unity Hub.");
            }
        }
    }
}
