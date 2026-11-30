using UnityEngine;

namespace AulaRV
{
    public class Floater : MonoBehaviour
    {
        public float amplitude = 0.05f;
        public float frequency = 0.5f;
        public Vector3 spin;
        public float phase;

        Vector3 m_Start;

        void Start() => m_Start = transform.localPosition;

        void Update()
        {
            transform.localPosition = m_Start + Vector3.up * (Mathf.Sin((Time.time + phase) * frequency * 2f * Mathf.PI) * amplitude);
            if (spin != Vector3.zero)
                transform.Rotate(spin * Time.deltaTime, Space.Self);
        }
    }
}
