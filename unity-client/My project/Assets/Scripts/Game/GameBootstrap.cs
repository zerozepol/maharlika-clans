using UnityEngine;

namespace Maharlika
{
    /// Binubuo ang buong game sa runtime — walang manual scene wiring na kailangan.
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (GameManager.I != null) return;

            // Siguraduhing may camera at ilaw
            if (Camera.main == null)
            {
                var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
                camGo.AddComponent<Camera>();
            }
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = new Color(0.09f, 0.12f, 0.07f);

            if (Object.FindAnyObjectByType<Light>() == null)
            {
                var lightGo = new GameObject("Sun");
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.25f;
                light.color = new Color(1f, 0.93f, 0.80f); // gintong sikat ng araw
                light.shadows = LightShadows.Soft;
                lightGo.transform.rotation = Quaternion.Euler(48f, -38f, 0);
            }

            // Atmosphere: malamlam na fog sa malayo para may depth ang tanawin
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.65f, 0.72f, 0.60f);
            RenderSettings.fogStartDistance = 38f;
            RenderSettings.fogEndDistance = 95f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.42f, 0.45f, 0.38f);

            var game = new GameObject("Game");
            game.AddComponent<GameManager>();
            game.AddComponent<SelectionController>();
            game.AddComponent<UIController>();

            var rig = new GameObject("CameraRig");
            rig.AddComponent<CameraRig>();

            var bridge = new GameObject("Web3Bridge");
            bridge.AddComponent<Web3Bridge>();

            // Visual polish: bloom/vignette/color grading + sakura petals
            FxFactory.SetupPostFX();
            FxFactory.SpawnSakuraPetals(null);
        }
    }
}
