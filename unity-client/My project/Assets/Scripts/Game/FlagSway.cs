using UnityEngine;

namespace Maharlika
{
    /// Banayad na pagwagayway ng mga banner/flag.
    public class FlagSway : MonoBehaviour
    {
        private float _seed;

        private void Start()
        {
            _seed = Random.Range(0f, 10f);
        }

        private void Update()
        {
            float t = Time.time * 2.6f + _seed;
            transform.localRotation = Quaternion.Euler(
                Mathf.Sin(t) * 6f, Mathf.Sin(t * 0.7f) * 10f, 0);
        }
    }
}
