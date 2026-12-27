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

        static ProjectAutoSetup()
        {
            EditorApplication.delayCall += EnsureDemoScene;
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
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
            AssetDatabase.Refresh();
            Debug.Log("Car Mechanic Simulator 3D: demo scene created at " + ScenePath);
        }
    }
}
#endif