using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace AulaRV
{
    /// <summary>
    /// Nível 6: objeto pesado que só se move segurando com as DUAS mãos/controles.
    /// Com uma mão só ele não sai do lugar; se soltar uma das mãos no meio do caminho, ele cai.
    /// Só pode ser pego de perto: segurar pelo raio (região "Far") faz o template desligar a locomoção.
    /// </summary>
    [RequireComponent(typeof(XRGrabInteractable))]
    public class TwoHandedGrab : MonoBehaviour, IXRSelectFilter, IXRHoverFilter
    {
        public Level level;
        public string oneHandMessage = "Muito pesada! Use as duas mãos.";
        [Tooltip("Distância máxima (m) entre a mão e a superfície da caixa para conseguir pegar.")]
        public float maxGrabDistance = 0.3f;

        XRGrabInteractable m_Grab;
        bool m_HadTwoHands;
        bool m_DropPending;

        void Awake()
        {
            m_Grab = GetComponent<XRGrabInteractable>();
            m_Grab.selectMode = InteractableSelectMode.Multiple;
            m_Grab.selectEntered.AddListener(_ => Refresh());
            m_Grab.selectExited.AddListener(_ => Refresh());
            m_Grab.selectFilters.Add(this);
            m_Grab.hoverFilters.Add(this);
            SetTracking(false);
        }

        void Start()
        {
            // A caixa segurada não pode empurrar o próprio jogador (senão ele não consegue andar)
            var origin = FindFirstObjectByType<XROrigin>();
            if (origin != null && origin.TryGetComponent(out CharacterController body))
            {
                foreach (var col in GetComponentsInChildren<Collider>())
                    Physics.IgnoreCollision(col, body);
            }
        }

        public bool canProcess => isActiveAndEnabled;
        public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable) => IsNear(interactor);
        public bool Process(IXRHoverInteractor interactor, IXRHoverInteractable interactable) => IsNear(interactor);

        bool IsNear(IXRInteractor interactor)
        {
            if (interactor is XRSocketInteractor)
                return true;

            var hand = interactor.transform.position;
            foreach (var col in m_Grab.colliders)
            {
                if (col != null && (col.ClosestPoint(hand) - hand).sqrMagnitude <= maxGrabDistance * maxGrabDistance)
                    return true;
            }
            return false;
        }

        void Refresh()
        {
            int hands = m_Grab.interactorsSelecting.Count;
            bool twoHands = hands >= 2;
            SetTracking(twoHands);

            if (!level.isCompleted)
                level.SetProgress(hands == 1 ? oneHandMessage : "");

            if (hands == 1)
                Haptics.Pulse(m_Grab.interactorsSelecting[0], 0.3f, 0.1f);

            // Soltou uma das duas mãos: a caixa cai (feito no próximo frame, fora do evento de seleção)
            m_DropPending = hands == 1 && m_HadTwoHands;
            m_HadTwoHands = twoHands;
        }

        void Update()
        {
            if (!m_DropPending)
                return;

            m_DropPending = false;
            if (m_Grab.interactorsSelecting.Count == 1)
                m_Grab.interactionManager.SelectExit(m_Grab.interactorsSelecting[0], m_Grab);
        }

        void SetTracking(bool enabled)
        {
            m_Grab.trackPosition = enabled;
            m_Grab.trackRotation = enabled;
        }
    }
}
