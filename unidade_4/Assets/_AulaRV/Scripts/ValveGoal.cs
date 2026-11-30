using Unity.VRTemplate;
using UnityEngine;

namespace AulaRV
{
    /// <summary>
    /// Nível 4: gire a válvula (XRKnob do template) várias voltas até o ponteiro chegar na zona verde
    /// e segure por um instante. O número de voltas vem da faixa de ângulos do XRKnob (maxAngle - minAngle).
    /// </summary>
    public class ValveGoal : MonoBehaviour
    {
        public Level level;
        public XRKnob knob;
        public Transform needle;
        public float needleMinAngle = 80f;
        public float needleMaxAngle = -80f;
        public Transform fillBar;
        [Range(0f, 1f)]
        public float targetValue = 0.9f;
        public float holdTime = 0.6f;

        float m_HeldFor;
        Vector3 m_FillScale;

        void Start()
        {
            if (fillBar != null)
                m_FillScale = fillBar.localScale;
            knob.onValueChange.AddListener(OnValueChanged);
            OnValueChanged(knob.value);
        }

        void OnValueChanged(float value)
        {
            if (needle != null)
                needle.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(needleMinAngle, needleMaxAngle, value));
            if (fillBar != null)
                fillBar.localScale = new Vector3(m_FillScale.x, m_FillScale.y * Mathf.Max(0.02f, value), m_FillScale.z);
            if (!level.isCompleted)
                level.SetProgress($"Pressão: {Mathf.RoundToInt(value * 100f)}%");
        }

        void Update()
        {
            if (level.isCompleted)
                return;

            m_HeldFor = knob.value >= targetValue ? m_HeldFor + Time.deltaTime : 0f;
            if (m_HeldFor >= holdTime)
                level.Complete();
        }
    }
}
