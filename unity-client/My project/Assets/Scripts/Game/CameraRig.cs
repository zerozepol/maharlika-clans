using UnityEngine;

namespace Maharlika
{
    /// RTS camera: naka-angguhang top-down, WASD/arrow pan, scroll zoom.
    public class CameraRig : MonoBehaviour
    {
        public float PanSpeed = 18f;
        public float ZoomSpeed = 14f;

        private float _zoom = 24f;

        private void Start()
        {
            Apply();
        }

        private void Update()
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            var pos = transform.position;
            pos += new Vector3(h, 0, v) * (PanSpeed * Time.deltaTime);
            pos.x = Mathf.Clamp(pos.x, -30f, 30f);
            pos.z = Mathf.Clamp(pos.z, -22f, 14f);
            transform.position = new Vector3(pos.x, transform.position.y, pos.z);

            _zoom = Mathf.Clamp(_zoom - Input.mouseScrollDelta.y * ZoomSpeed * Time.deltaTime * 8f, 12f, 34f);
            Apply();
        }

        private void Apply()
        {
            var cam = Camera.main;
            if (cam == null) return;
            cam.transform.position = transform.position + new Vector3(0, _zoom, -_zoom * 0.62f);
            cam.transform.rotation = Quaternion.Euler(58f, 0, 0);
        }
    }
}
