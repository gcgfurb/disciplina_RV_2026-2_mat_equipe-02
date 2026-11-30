using UnityEngine;

namespace AulaRV
{
    public class PingPongMover : MonoBehaviour
    {
        public Vector3 axis = Vector3.right;
        public float distance = 1.5f;
        public float speed = 0.6f;
        public float phase;

        Vector3 m_Start;

        void Start() => m_Start = transform.localPosition;

        void Update()
        {
            float k = Mathf.Sin((Time.time + phase) * speed * Mathf.PI);
            transform.localPosition = m_Start + axis.normalized * (k * distance * 0.5f);
        }
    }
}
