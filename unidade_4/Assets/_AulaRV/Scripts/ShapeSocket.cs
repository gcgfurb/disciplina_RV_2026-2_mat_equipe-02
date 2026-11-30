using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace AulaRV
{
    /// <summary>
    /// Nível 5 (Raio Trator): encaixe (XRSocketInteractor) que só aceita a forma com o mesmo <see cref="ShapeKey.shapeId"/>.
    /// </summary>
    [RequireComponent(typeof(XRSocketInteractor))]
    public class ShapeSocket : MonoBehaviour, IXRSelectFilter, IXRHoverFilter
    {
        public string shapeId;
        public ShapesLevel owner;
        public Renderer indicator;

        public bool isFilled { get; private set; }

        static readonly int k_BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int k_EmissionColor = Shader.PropertyToID("_EmissionColor");

        public bool canProcess => isActiveAndEnabled;

        void Awake()
        {
            var socket = GetComponent<XRSocketInteractor>();
            socket.selectFilters.Add(this);
            socket.hoverFilters.Add(this);
            socket.selectEntered.AddListener(_ => SetFilled(true));
            socket.selectExited.AddListener(_ => SetFilled(false));
        }

        public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable) => Matches(interactable);
        public bool Process(IXRHoverInteractor interactor, IXRHoverInteractable interactable) => Matches(interactable);

        bool Matches(IXRInteractable interactable)
        {
            var key = interactable.transform.GetComponent<ShapeKey>();
            return key != null && key.shapeId == shapeId;
        }

        void SetFilled(bool filled)
        {
            isFilled = filled;
            if (indicator != null)
            {
                var color = filled ? new Color(0.3f, 1f, 0.45f) : new Color(1f, 0.85f, 0.3f);
                var block = new MaterialPropertyBlock();
                block.SetColor(k_BaseColor, color);
                block.SetColor(k_EmissionColor, color * 2f);
                indicator.SetPropertyBlock(block);
            }

            if (filled)
                Sfx.Hit(transform.position);
            owner.CheckSockets();
        }
    }
}
