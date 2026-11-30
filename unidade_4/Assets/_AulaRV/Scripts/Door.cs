using System.Collections;
using UnityEngine;

namespace AulaRV
{
    /// <summary>
    /// Porta (ou barreira) que desce para dentro do chão quando aberta e muda a cor da luz de vermelho para verde.
    /// Com openDistance negativo ela sobe (ex.: ponte que sai do fosso).
    /// </summary>
    public class Door : MonoBehaviour
    {
        public float openDistance = 2.7f;
        public float openTime = 1.5f;
        [Tooltip("Desativa o objeto ao terminar de abrir (portas). Desligue para pontes/plataformas que ficam no lugar.")]
        public bool hideWhenOpen = true;
        public Renderer[] statusLights;
        public Color closedColor = new Color(1f, 0.2f, 0.25f);
        public Color openColor = new Color(0.3f, 1f, 0.45f);

        public bool isOpen { get; private set; }

        static readonly int k_BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int k_EmissionColor = Shader.PropertyToID("_EmissionColor");

        void Start() => SetLights(closedColor);

        public void Open()
        {
            if (isOpen)
                return;

            isOpen = true;
            SetLights(openColor);
            Sfx.Door(transform.position);
            StartCoroutine(Slide());
        }

        IEnumerator Slide()
        {
            var from = transform.localPosition;
            var to = from + Vector3.down * openDistance;
            for (float t = 0f; t < 1f; t += Time.deltaTime / openTime)
            {
                transform.localPosition = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }

            transform.localPosition = to;
            if (hideWhenOpen)
                gameObject.SetActive(false);
        }

        void SetLights(Color color)
        {
            if (statusLights == null)
                return;

            var block = new MaterialPropertyBlock();
            block.SetColor(k_BaseColor, color);
            block.SetColor(k_EmissionColor, color * 2f);
            foreach (var r in statusLights)
                if (r != null) r.SetPropertyBlock(block);
        }
    }
}
