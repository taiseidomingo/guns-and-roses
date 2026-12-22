using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GunsAndRoses.EditorTools
{
    /// <summary>Android builds, from the menu or from the command line with -executeMethod.</summary>
    public static class AndroidBuild
    {
        private const string OutputFolder = "Builds/Android";

        [MenuItem("Guns and Roses/Build/Development APK", priority = 20)]
        public static void BuildDevelopment()
        {
            Build("GunsAndRoses-dev.apk", false, BuildOptions.Development | BuildOptions.AllowDebugging);
        }

        [MenuItem("Guns and Roses/Build/Development APK, then install and run", priority = 21)]
        public static void BuildAndRunDevelopment()
        {
            Build(
                "GunsAndRoses-dev.apk",
                false,
                BuildOptions.Development | BuildOptions.AllowDebugging | BuildOptions.AutoRunPlayer);
        }

        [MenuItem("Guns and Roses/Build/Release App Bundle", priority = 40)]
        public static void BuildRelease()
        {
            if (!PlayerSettings.Android.useCustomKeystore)
            {
                Debug.LogWarning(
                    "No release keystore is set, so this bundle is debug-signed and Google Play will reject it.");
            }

            Build("GunsAndRoses-release.aab", true, BuildOptions.None);
        }

        private static void Build(string fileName, bool appBundle, BuildOptions options)
        {
            string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.Length == 0)
            {
                throw new BuildFailedException(
                    "No scenes to build. Run Guns and Roses > Apply Project Settings first.");
            }

            Directory.CreateDirectory(OutputFolder);
            EditorUserBuildSettings.buildAppBundle = appBundle;

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = OutputFolder + "/" + fileName,
                targetGroup = BuildTargetGroup.Android,
                target = BuildTarget.Android,
                options = options,
            });

            // Throwing makes a command-line build exit with an error code.
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new BuildFailedException("Android build failed: " + report.summary.result);
            }

            Debug.Log("Android build written to " + report.summary.outputPath);
        }
    }
}
