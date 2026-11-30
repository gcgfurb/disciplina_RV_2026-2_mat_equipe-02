using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace AulaRV
{
    /// <summary>
    /// Colocado no XR Origin: limita o alcance do teletransporte. Encurta o arco dos raios de teletransporte
    /// e recusa destinos mais longe que <see cref="maxDistance"/> (o arco fica inválido e não teletransporta).
    /// </summary>
    public class TeleportRangeLimit : MonoBehaviour, IXRHoverFilter, IXRSelectFilter
    {
        [Tooltip("Distância horizontal máxima (em metros) entre a cabeça do jogador e o destino.")]
        public float maxDistance = 3.5f;
        [Tooltip("Velocidade inicial do arco de teletransporte (o template usa 10).")]
        public float arcVelocity = 6f;

        Transform m_Head;

        public bool canProcess => isActiveAndEnabled;

        void Awake()
        {
            var origin = GetComponent<XROrigin>();
            if (origin != null && origin.Camera != null)
                m_Head = origin.Camera.transform;

            int teleportMask = InteractionLayerMask.GetMask("Teleport");
            foreach (var ray in GetComponentsInChildren<XRRayInteractor>(true))
            {
                if ((ray.interactionLayers.value & teleportMask) == 0)
                    continue;

                if (ray.lineType == XRRayInteractor.LineType.ProjectileCurve)
                    ray.velocity = arcVelocity;
                ray.hoverFilters.Add(this);
                ray.selectFilters.Add(this);
            }
        }

        public bool Process(IXRHoverInteractor interactor, IXRHoverInteractable interactable) => InRange(interactor);
        public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable) => InRange(interactor);

        bool InRange(IXRInteractor interactor)
        {
            if (!(interactor is XRRayInteractor ray) || !ray.TryGetCurrent3DRaycastHit(out var hit))
                return true;

            var head = m_Head != null ? m_Head.position : transform.position;
            var delta = hit.point - head;
            delta.y = 0f;
            return delta.magnitude <= maxDistance;
        }
    }
}
