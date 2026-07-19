using UnityEngine;

namespace Maharlika
{
    /// World-space HP bar na laging nakaharap sa camera.
    public class HealthBar : MonoBehaviour
    {
        private Transform _fill;
        private Renderer _fillRenderer;
        private static Material _greenMat;
        private static Material _redMat;

        public static HealthBar Create(Transform parent, float height, float width = 1.2f)
        {
            var root = new GameObject("HealthBar");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(0, height, 0);

            var bg = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(bg.GetComponent<Collider>());
            bg.transform.SetParent(root.transform, false);
            bg.transform.localScale = new Vector3(width, 0.16f, 1);
            bg.GetComponent<Renderer>().material = EntityFactory.FlatMaterial(new Color(0.08f, 0.08f, 0.08f));

            var fill = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(fill.GetComponent<Collider>());
            fill.transform.SetParent(root.transform, false);
            fill.transform.localPosition = new Vector3(0, 0, -0.01f);
            fill.transform.localScale = new Vector3(width, 0.12f, 1);

            var bar = root.AddComponent<HealthBar>();
            bar._fill = fill.transform;
            bar._fillRenderer = fill.GetComponent<Renderer>();
            _greenMat ??= EntityFactory.FlatMaterial(new Color(0.43f, 0.81f, 0.35f));
            _redMat ??= EntityFactory.FlatMaterial(new Color(0.81f, 0.35f, 0.27f));
            bar.SetFill(1f, true);
            return bar;
        }

        public void SetFill(float frac, bool friendly)
        {
            frac = Mathf.Clamp01(frac);
            // Itago kapag full HP para malinis ang view
            gameObject.SetActive(frac < 0.999f);
            var s = _fill.localScale;
            float width = transform.GetChild(0).localScale.x;
            _fill.localScale = new Vector3(width * frac, s.y, 1);
            _fill.localPosition = new Vector3(-width * (1 - frac) / 2f, 0, -0.01f);
            _fillRenderer.material = friendly ? _greenMat : _redMat;
        }

        private void LateUpdate()
        {
            var cam = Camera.main;
            if (cam != null) transform.rotation = cam.transform.rotation;
        }
    }
}
