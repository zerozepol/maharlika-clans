using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Maharlika.EditorTools
{
    /// Awtomatikong ginagawa ang Main scene at inilalagay sa Build Settings
    /// sa unang pagbukas ng project — para walang manual setup.
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";

        static ProjectSetup()
        {
            EditorApplication.delayCall += EnsureScene;
        }

        private static void EnsureScene()
        {
            if (System.IO.File.Exists(ScenePath))
            {
                EnsureBuildSettings();
                return;
            }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            System.IO.Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EnsureBuildSettings();
            Debug.Log("[Maharlika] Nagawa ang Main scene at naidagdag sa Build Settings.");
        }

        private static void EnsureBuildSettings()
        {
            foreach (var s in EditorBuildSettings.scenes)
                if (s.path == ScenePath) return;
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }
    }
}
