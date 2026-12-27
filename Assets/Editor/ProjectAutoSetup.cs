#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using CarMechanicSimulator3D.Bootstrap;

namespace CarMechanicSimulator3D.Editor
{
    [InitializeOnLoad]
    public static class ProjectAutoSetup
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        private const string PackageId = "com.vladimir090913.carmechanicsimulator3d";

        static ProjectAutoSetup()
        {
            EditorApplication.delayCall += EnsureProject;
        }

        [MenuItem("Car Mechanic Simulator 3D/Prepare Project")]
        public static void EnsureProject()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;

            ConfigureAndroidPlayer();
            EnsureDemoScene();
            EnsureBuildSettings();
            AssetDatabase.SaveAssets();
            Debug.Log("Car Mechanic Simulator 3D: project setup checked.");
        }

        [MenuItem("Car Mechanic Simulator 3D/Create or Reset Demo Scene")]
        public static void EnsureDemoScene()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            if (File.Exists(ScenePath)) return;

            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var bootstrapObject = new GameObject("Game Bootstrap");
            bootstrapObject.AddComponent<GameBootstrap>();
            EditorSceneManager.SaveScene(scene, ScenePath);
            EnsureBuildSettings();
            AssetDatabase.Refresh();
            Debug.Log("Car Mechanic Simulator 3D: demo scene created at " + ScenePath);
        }

        private static void EnsureBuildSettings()
        {
            EditorBuildSettingsScene[] current = EditorBuildSettings.scenes;
            foreach (EditorBuildSettingsScene item in current)
                if (item.path == ScenePath && item.enabled) return;

            EditorBuildSettingsScene[] updated = new EditorBuildSettingsScene[current.Length + 1];
            for (int i = 0; i < current.Length; i++) updated[i] = current[i];
            updated[current.Length] = new EditorBuildSettingsScene(ScenePath, true);
            EditorBuildSettings.scenes = updated;
        }

        private static void ConfigureAndroidPlayer()
        {
            PlayerSettings.companyName = "Vladimir Studio";
            PlayerSettings.productName = "Car Mechanic Simulator 3D";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, PackageId);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.stripEngineCode = true;
        }
    }
}
#endif