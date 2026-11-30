using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace AulaRV
{
    public static class Haptics
    {
        public static void Pulse(IXRInteractor interactor, float amplitude = 0.5f, float duration = 0.1f)
        {
            if (interactor is XRBaseInputInteractor input)
                input.SendHapticImpulse(amplitude, duration);
        }
    }
}
