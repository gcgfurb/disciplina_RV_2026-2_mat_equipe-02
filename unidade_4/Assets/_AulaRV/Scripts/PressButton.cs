using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace AulaRV
{
    /// <summary>
    /// Botão grande que pode ser apertado com o dedo (poke), com o grip/gatilho ou com a pinça da mão.
    /// Pode exigir que o jogador esteja perto (para obrigar a usar o teletransporte).
    /// </summary>
    [RequireComponent(typeof(XRSimpleInteractable))]
    public class PressButton : MonoBehaviour
    {
        public Transform cap;
        public float pressDepth = 0.04f;
        public bool singleUse = true;
        [Tooltip("0 = sem limite. Distância máxima (horizontal) entre a cabeça do jogador e o botão.")]
        public float maxUserDistance = 0f;
        public Level level;
        public string tooFarMessage = "Chegue mais perto do botão!";
        public UnityEvent onPressed = new UnityEvent();

        bool m_Used;
        bool m_Animating;

        void Awake()
        {
            GetComponent<XRSimpleInteractable>().selectEntered.AddListener(OnSelect);
        }

        void OnSelect(SelectEnterEventArgs args)
        {
            if (m_Used && singleUse)
                return;

            if (maxUserDistance > 0f && Camera.main != null)
            {
                var head = Camera.main.transform.position;
                var delta = head - transform.position;
                delta.y = 0f;
                if (delta.magnitude > maxUserDistance)
                {
                    Sfx.Error(transform.position);
                    if (level != null) level.SetProgress(tooFarMessage);
                    return;
                }
            }

            m_Used = true;
            Sfx.Click(transform.position);
            Haptics.Pulse(args.interactorObject, 0.6f, 0.15f);
            if (cap != null && !m_Animating)
                StartCoroutine(Animate());
            onPressed.Invoke();
        }

        IEnumerator Animate()
        {
            m_Animating = true;
            var up = cap.localPosition;
            var down = up + Vector3.down * pressDepth;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.08f)
            {
                cap.localPosition = Vector3.Lerp(up, down, t);
                yield return null;
            }

            yield return new WaitForSeconds(0.2f);
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.2f)
            {
                cap.localPosition = Vector3.Lerp(down, up, t);
                yield return null;
            }

            cap.localPosition = up;
            m_Animating = false;
        }
    }
}
