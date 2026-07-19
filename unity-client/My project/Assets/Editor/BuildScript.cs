using UnityEditor;
using UnityEngine;

namespace Maharlika.EditorTools
{
    public static class BuildScript
    {
        /// Gumagawa ng material assets sa Resources para laging kasama sa build
        /// ang URP shaders (nafa-fail ang Shader.Find sa build kapag walang asset
        /// na naka-reference sa shader).
        private static void EnsureBaseMaterials()
        {
            System.IO.Directory.CreateDirectory("Assets/Resources/BaseMaterials");
            CreateMatIfMissing("Assets/Resources/BaseMaterials/BaseLit.mat",
                "Universal Render Pipeline/Lit", "Standard");
            CreateMatIfMissing("Assets/Resources/BaseMaterials/BaseParticle.mat",
                "Universal Render Pipeline/Particles/Unlit", "Particles/Standard Unlit");
            AssetDatabase.SaveAssets();
        }

        private static void CreateMatIfMissing(string path, string shaderName, string fallback)
        {
            if (System.IO.File.Exists(path)) return;
            var shader = Shader.Find(shaderName) ?? Shader.Find(fallback);
            if (shader == null)
            {
                Debug.LogWarning($"[Maharlika] Hindi nakita ang shader {shaderName}");
                return;
            }
            AssetDatabase.CreateAsset(new Material(shader), path);
            Debug.Log($"[Maharlika] Nagawa ang {path}");
        }

        [MenuItem("Maharlika/Build WebGL")]
        public static void BuildWebGL()
        {
            EnsureBaseMaterials();
            // Gzip + fallback para gumana sa kahit anong static host (kahit walang
            // Content-Encoding headers ang server)
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            // Lahat ng game objects ay runtime-generated kaya walang scene references —
            // huwag i-strip ang engine modules (Physics atbp.) para hindi mawala ang colliders
            PlayerSettings.stripEngineCode = false;
            var report = BuildPipeline.BuildPlayer(
                new[] { "Assets/Scenes/Main.unity" },
                "Builds/WebGL",
                BuildTarget.WebGL,
                BuildOptions.None);
            Debug.Log($"[Maharlika] WebGL build: {report.summary.result}, " +
                      $"{report.summary.totalSize / (1024 * 1024)} MB sa Builds/WebGL");
        }
    }
}
