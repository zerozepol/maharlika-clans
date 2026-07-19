using System.Collections.Generic;
using UnityEngine;

namespace Maharlika
{
    /// Naglo-load ng KayKit FBX models mula sa Resources, pinapalitan ang materials
    /// ng URP Lit (para hindi pink sa URP), at nino-normalize ang taas.
    public static class ModelLibrary
    {
        private static readonly Dictionary<string, GameObject> Models = new();
        private static readonly Dictionary<string, Material> Mats = new();

        private static Material AtlasMaterial(string texName, Color tint)
        {
            string key = texName + tint;
            if (Mats.TryGetValue(key, out var cached)) return cached;

            var mat = new Material(EntityFactory.LitShader()) { color = tint };
            var tex = Resources.Load<Texture2D>("KayKit/Textures/" + texName);
            if (tex != null) mat.mainTexture = tex;
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.08f);
            Mats[key] = mat;
            return mat;
        }

        /// Nag-i-instantiate ng model; null kapag wala (para maka-fallback sa procedural).
        public static GameObject Spawn(string modelPath, string texName, Transform parent,
            float targetHeight, Color? tint = null, float yRotation = 0f, float maxFootprint = 0f)
        {
            if (!Models.TryGetValue(modelPath, out var prefab))
            {
                prefab = Resources.Load<GameObject>("KayKit/" + modelPath);
                Models[modelPath] = prefab;
            }
            if (prefab == null) return null;

            var go = Object.Instantiate(prefab, parent, false);
            go.name = "Model_" + prefab.name;
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.Euler(0, yRotation, 0);

            // Palitan lahat ng materials ng URP atlas material
            var mat = AtlasMaterial(texName, tint ?? Color.white);
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                var mats = new Material[r.sharedMaterials.Length];
                for (int i = 0; i < mats.Length; i++) mats[i] = mat;
                r.sharedMaterials = mats;
            }

            // I-normalize ang taas sa targetHeight (iba-iba ang FBX import scale)
            var bounds = ComputeBounds(go);
            if (bounds.size.y > 0.0001f)
            {
                float k = targetHeight / bounds.size.y;
                go.transform.localScale *= k;
                // Para sa malalapad na models (hal. grain field): limitahan ang footprint
                if (maxFootprint > 0f)
                {
                    bounds = ComputeBounds(go);
                    float w = Mathf.Max(bounds.size.x, bounds.size.z);
                    if (w > maxFootprint) go.transform.localScale *= maxFootprint / w;
                }
                // Idikit sa lupa: itaas para ang pinakababa ng model ay nasa y ng parent
                bounds = ComputeBounds(go);
                float lift = parent.position.y - bounds.min.y;
                go.transform.position += new Vector3(0, lift, 0);
            }
            return go;
        }

        private static Bounds ComputeBounds(GameObject go)
        {
            var renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
            var b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            return b;
        }
    }
}
