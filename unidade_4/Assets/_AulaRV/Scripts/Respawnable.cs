using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace AulaRV
{
    /// <summary>
    /// Objeto que pode ser agarrado e volta para o lugar de origem se cair do cenário ou for longe demais.
    /// Também guarda qual mão/controle soltou o objeto por último (para vibração).
    /// </summary>
    [RequireComponent(typeof(XRGrabInteractable))]
    public class Respawnable : MonoBehaviour
    {
        public string kind = "bola";
        public float resetBelowY = -2f;
        public float maxDistance = 20f;
        [Tooltip("Se > 0, depois de solto o objeto volta para o lugar de origem após esse tempo (para tentar de novo).")]
        public float returnAfterRelease;

        public bool scored { get; set; }

        public IXRSelectInteractor lastInteractor { get; private set; }
        public bool isHeld => m_Grab.isSelected && !(m_Grab.firstInteractorSelecting is XRSocketInteractor);

        XRGrabInteractable m_Grab;
        Rigidbody m_Body;
        Vector3 m_StartPos;
        Quaternion m_StartRot;
        Coroutine m_Return;

        void Awake()
        {
            m_Grab = GetComponent<XRGrabInteractable>();
            m_Body = GetComponent<Rigidbody>();
            m_StartPos = transform.position;
            m_StartRot = transform.rotation;
            m_Grab.selectEntered.AddListener(_ => CancelReturn());
            m_Grab.selectExited.AddListener(args =>
            {
                lastInteractor = args.interactorObject;
                if (returnAfterRelease > 0f && !(args.interactorObject is XRSocketInteractor))
                {
                    CancelReturn();
                    m_Return = StartCoroutine(ReturnLater());
                }
            });
        }

        void Update()
        {
            if (m_Grab.isSelected)
                return;

            if (transform.position.y < resetBelowY || Vector3.Distance(transform.position, m_StartPos) > maxDistance)
                ResetToStart();
        }

        public void ResetToStart()
        {
            CancelReturn();
            scored = false;
            if (m_Body != null && !m_Body.isKinematic)
            {
                m_Body.linearVelocity = Vector3.zero;
                m_Body.angularVelocity = Vector3.zero;
            }

            transform.SetPositionAndRotation(m_StartPos, m_StartRot);
        }

        IEnumerator ReturnLater()
        {
            yield return new WaitForSeconds(returnAfterRelease);
            m_Return = null;
            if (!m_Grab.isSelected)
                ResetToStart();
        }

        void CancelReturn()
        {
            if (m_Return == null)
                return;
            StopCoroutine(m_Return);
            m_Return = null;
        }
    }
}
