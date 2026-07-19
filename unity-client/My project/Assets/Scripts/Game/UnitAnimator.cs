using UnityEngine;

namespace Maharlika
{
    /// Procedural animation: walk bob, attack lunge, idle breathing.
    /// Ina-animate ang "Rig" child para hindi nito nagagalaw ang movement logic sa root.
    public class UnitAnimator : MonoBehaviour
    {
        private Unit _unit;
        private Transform _rig;
        private Vector3 _lastPos;
        private float _phase;
        private float _popUntil;

        /// Panandaliang pag-laki kapag tinamaan — visual hit feedback.
        public void Pop() => _popUntil = Time.time + 0.12f;

        private void Start()
        {
            _unit = GetComponent<Unit>();
            _rig = transform.Find("Rig");
            _lastPos = transform.position;
        }

        private void LateUpdate()
        {
            // Nagre-rebuild ang rig kapag nag-iba ang role (hal. peasant -> swordsman)
            if (_rig == null) _rig = transform.Find("Rig");
            if (_rig == null || _unit == null) return;

            float speed = (transform.position - _lastPos).magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
            _lastPos = transform.position;

            float bobY = 0f;
            float rollZ = 0f;
            float lungeZ = 0f;

            if (speed > 0.4f)
            {
                // Walk cycle: talbog at gentle roll
                _phase += Time.deltaTime * 11f;
                bobY = Mathf.Abs(Mathf.Sin(_phase)) * 0.09f;
                rollZ = Mathf.Sin(_phase) * 4.5f;
            }
            else
            {
                // Idle breathing
                _phase += Time.deltaTime * 2.2f;
                bobY = Mathf.Sin(_phase) * 0.02f;
            }

            // Attack lunge: sandaling sulong pagkatapos umatake
            float sinceAtk = Time.time - _unit.LastAtk;
            if (sinceAtk >= 0f && sinceAtk < 0.28f)
            {
                float t = sinceAtk / 0.28f;
                lungeZ = Mathf.Sin(t * Mathf.PI) * 0.34f;
            }

            _rig.localPosition = new Vector3(0, bobY, lungeZ);
            _rig.localRotation = Quaternion.Euler(lungeZ * 40f, 0, rollZ);
            _rig.localScale = Time.time < _popUntil ? Vector3.one * 1.14f : Vector3.one;
        }
    }
}
