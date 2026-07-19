using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Maharlika
{
    /// Visual effects: post-processing, particles, procedural ground texture.
    public static class FxFactory
    {
        private static Material _particleMat;

        private static Material ParticleMat()
        {
            if (_particleMat != null) return _particleMat;
            // Build-safe: material asset sa Resources ang unang pagpipilian
            var baseMat = Resources.Load<Material>("BaseMaterials/BaseParticle");
            if (baseMat != null)
            {
                _particleMat = new Material(baseMat) { color = Color.white };
                return _particleMat;
            }
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit");
            _particleMat = new Material(shader != null ? shader : EntityFactory.LitShader()) { color = Color.white };
            return _particleMat;
        }

        // ---------- Post-processing: bloom + vignette + color grading ----------

        public static void SetupPostFX()
        {
            var volGo = new GameObject("PostFX");
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            vol.profile = profile;

            var bloom = profile.Add<Bloom>();
            bloom.intensity.Override(0.55f);
            bloom.threshold.Override(0.9f);

            var vig = profile.Add<Vignette>();
            vig.intensity.Override(0.24f);
            vig.smoothness.Override(0.42f);

            var ca = profile.Add<ColorAdjustments>();
            ca.saturation.Override(14f);
            ca.contrast.Override(10f);
            ca.postExposure.Override(0.12f);

            var cam = Camera.main;
            if (cam != null)
            {
                var data = cam.GetUniversalAdditionalCameraData();
                data.renderPostProcessing = true;
                data.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            }
        }

        // ---------- Sakura petals na lumulutang sa buong mapa ----------

        public static void SpawnSakuraPetals(Transform parent)
        {
            var go = new GameObject("SakuraPetals");
            go.transform.SetParent(parent);
            go.transform.position = new Vector3(0, 9f, 0);

            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(7f, 11f);
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0, Mathf.PI * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(0.95f, 0.72f, 0.80f), new Color(0.90f, 0.55f, 0.66f));
            main.gravityModifier = 0.025f;
            main.maxParticles = 250;

            var em = ps.emission;
            em.rateOverTime = 14f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(64f, 0.5f, 34f);

            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.55f;
            noise.frequency = 0.25f;

            var rot = ps.rotationOverLifetime;
            rot.enabled = true;
            rot.z = new ParticleSystem.MinMaxCurve(-2f, 2f);

            ps.GetComponent<ParticleSystemRenderer>().material = ParticleMat();
        }

        // ---------- Apoy (brazier, atbp.) ----------

        public static void Fire(Transform parent, Vector3 localPos, float scale = 1f)
        {
            var go = new GameObject("FireFX");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;

            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.9f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.8f * scale, 1.6f * scale);
            main.startSize = new ParticleSystem.MinMaxCurve(0.12f * scale, 0.30f * scale);
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(1f, 0.62f, 0.15f), new Color(0.95f, 0.30f, 0.08f));
            main.maxParticles = 60;

            var em = ps.emission;
            em.rateOverTime = 26f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 9f;
            shape.radius = 0.12f * scale;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(new Color(0.6f, 0.1f, 0.05f), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            col.color = grad;

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 1f, 1, 0.2f));

            ps.GetComponent<ParticleSystemRenderer>().material = ParticleMat();

            // Kumikislap na liwanag
            var lightGo = new GameObject("FireLight");
            lightGo.transform.SetParent(go.transform, false);
            lightGo.transform.localPosition = Vector3.up * 0.6f;
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.58f, 0.20f);
            light.range = 7f * scale;
            light.intensity = 2.4f;
            lightGo.AddComponent<LightFlicker>();
        }

        // ---------- Alikabok/usok kapag may namatay ----------

        public static void Puff(Vector3 pos, Color color, int count = 16, float size = 1f)
        {
            var go = new GameObject("PuffFX");
            go.transform.position = pos;

            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = false;
            main.duration = 0.7f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f * size, 3.2f * size);
            main.startSize = new ParticleSystem.MinMaxCurve(0.12f * size, 0.30f * size);
            main.startColor = color;
            main.stopAction = ParticleSystemStopAction.Destroy;
            main.maxParticles = count;

            var em = ps.emission;
            em.rateOverTime = 0f;
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.3f * size;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(color, 0f), new GradientColorKey(color, 1f) },
                new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0f, 1f) });
            col.color = grad;

            ps.GetComponent<ParticleSystemRenderer>().material = ParticleMat();
            ps.Play();
        }

        // ---------- Procedural ground texture (Perlin noise na damuhan) ----------

        public static Texture2D GroundTexture()
        {
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGB24, true);
            var dark = new Color(0.25f, 0.36f, 0.18f);
            var mid = new Color(0.31f, 0.43f, 0.22f);
            var light = new Color(0.38f, 0.48f, 0.26f);
            var dirt = new Color(0.42f, 0.36f, 0.24f);

            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    float p1 = Mathf.PerlinNoise(x * 0.035f, y * 0.035f);
                    float p2 = Mathf.PerlinNoise(x * 0.12f + 40f, y * 0.12f + 40f);
                    var c = Color.Lerp(dark, light, p1);
                    c = Color.Lerp(c, mid, p2 * 0.5f);
                    // Kaunting dirt speckles
                    float p3 = Mathf.PerlinNoise(x * 0.3f + 99f, y * 0.3f + 99f);
                    if (p3 > 0.78f) c = Color.Lerp(c, dirt, (p3 - 0.78f) * 2.5f);
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply(true);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;
            return tex;
        }
    }

    /// Kumikislap na ilaw para sa apoy.
    public class LightFlicker : MonoBehaviour
    {
        private Light _light;
        private float _base;
        private float _seed;

        private void Start()
        {
            _light = GetComponent<Light>();
            _base = _light != null ? _light.intensity : 1f;
            _seed = Random.Range(0f, 100f);
        }

        private void Update()
        {
            if (_light == null) return;
            float t = Time.time * 9f + _seed;
            _light.intensity = _base * (0.85f + Mathf.PerlinNoise(t, 0f) * 0.4f);
        }
    }
}
