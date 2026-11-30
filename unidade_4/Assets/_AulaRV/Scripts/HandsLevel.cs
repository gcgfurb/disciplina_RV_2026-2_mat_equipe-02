using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs;

namespace AulaRV
{
    public class HandsLevel : MonoBehaviour
    {
        public Level level;
        public HandBubble[] bubbles;

        int m_Popped;

        public static bool handsActive =>
            XRInputModalityManager.currentInputMode.Value == XRInputModalityManager.InputMode.TrackedHand;

        void OnEnable() => XRInputModalityManager.currentInputMode.Subscribe(OnModeChanged);
        void OnDisable() => XRInputModalityManager.currentInputMode.Unsubscribe(OnModeChanged);
        void Start() => UpdateProgress();

        void OnModeChanged(XRInputModalityManager.InputMode mode) => UpdateProgress();

        public void BubblePopped()
        {
            m_Popped++;
            UpdateProgress();
            if (m_Popped >= bubbles.Length)
                level.Complete();
        }

        public void WarnControllers()
        {
            if (!level.isCompleted)
                level.SetProgress("Largue os controles!");
        }

        void UpdateProgress()
        {
            if (level.isCompleted)
                return;

            var mode = XRInputModalityManager.currentInputMode.Value switch
            {
                XRInputModalityManager.InputMode.TrackedHand => "<color=#7CFF8A>Mãos detectadas</color>",
                XRInputModalityManager.InputMode.MotionController => "<color=#FF7A7A>Usando controles</color>",
                _ => "<color=#FF7A7A>Mãos não detectadas</color>",
            };
            level.SetProgress($"{mode}\nBolhas: {m_Popped} / {bubbles.Length}");
        }
    }
}
