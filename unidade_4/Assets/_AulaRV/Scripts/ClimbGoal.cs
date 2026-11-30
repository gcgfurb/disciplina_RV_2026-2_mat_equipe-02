using Unity.XR.CoreUtils;
using UnityEngine;

namespace AulaRV
{
    public class ClimbGoal : MonoBehaviour
    {
        public Level level;
        [Tooltip("Altura (Y do XR Origin) que conta como topo.")]
        public float topHeight = 3.6f;

        XROrigin m_Origin;
        int m_ShownDecimeters = -1;

        void Start() => m_Origin = FindFirstObjectByType<XROrigin>();

        void Update()
        {
            if (level.isCompleted || m_Origin == null)
                return;

            float height = Mathf.Max(0f, m_Origin.transform.position.y);
            if (height >= topHeight)
            {
                level.Complete();
                return;
            }

            // Atualiza o painel só quando muda 10 cm (evita reconstruir o texto todo frame)
            int decimeters = Mathf.FloorToInt(height * 10f);
            if (decimeters != m_ShownDecimeters)
            {
                m_ShownDecimeters = decimeters;
                level.SetProgress($"Altura: {height:0.0} m / {topHeight:0.0} m");
            }
        }
    }
}
