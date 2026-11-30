using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace AulaRV
{
    /// <summary>
    /// Bolha que estoura ao ser tocada pelo dedo (poke) ou pinçada, mas apenas com rastreamento de mãos.
    /// </summary>
    [RequireComponent(typeof(XRSimpleInteractable))]
    public class HandBubble : MonoBehaviour
    {
        public HandsLevel owner;

        bool m_Popped;

        void Awake()
        {
            // Aceita toque vindo de qualquer direção.
            if (TryGetComponent(out XRPokeFilter poke))
            {
                var config = poke.pokeConfiguration.Value;
                config.pokeDirection = PokeAxis.None;
                config.enablePokeAngleThreshold = false;
            }

            var interactable = GetComponent<XRSimpleInteractable>();
            interactable.hoverEntered.AddListener(args =>
            {
                if (args.interactorObject is XRPokeInteractor)
                    TryPop();
            });
            interactable.selectEntered.AddListener(_ => TryPop());
        }

        void TryPop()
        {
            if (m_Popped)
                return;

            if (!HandsLevel.handsActive)
            {
                Sfx.Error(transform.position);
                owner.WarnControllers();
                return;
            }

            m_Popped = true;
            Sfx.Pop(transform.position);
            owner.BubblePopped();
            StartCoroutine(PopAnimation());
        }

        IEnumerator PopAnimation()
        {
            var start = transform.localScale;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.15f)
            {
                transform.localScale = start * (1f + t * 0.6f);
                yield return null;
            }

            gameObject.SetActive(false);
        }
    }
}
