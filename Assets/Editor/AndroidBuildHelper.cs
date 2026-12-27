#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace CarMechanicSimulator3D.Editor
{
    public static class AndroidBuildHelper
    {
        [MenuItem("Car Mechanic Simulator 3D/Build Android APK")]
        public static void BuildAndroidApk()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                Debug.LogError("Android Build Support is missing. Install Android Build Support, SDK & NDK Tools and OpenJDK in Unity Hub.");
                return;
            }

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            string[] scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();

            if (scenes.Length == 0)
            {
                Debug.LogError("No enabled scenes found. Run Car Mechanic Simulator 3D > Prepare Project first.");
                return;
            }

            const string outputFolder = "Builds";
            const string outputPath = outputFolder + "/CarMechanicSimulator3D.apk";
            Directory.CreateDirectory(outputFolder);

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
                Debug.Log("Android APK created: " + Path.GetFullPath(outputPath) +
                    " (" + (report.summary.totalSize / (1024f * 1024f)).ToString("0.0") + " MB)");
            else
                Debug.LogError("Android build failed: " + report.summary.result +
                    ". Check the Unity Console for the first compilation or build error.");
        }
    }
}
#endif