using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace AulaRV
{
    /// <summary>
    /// Um nível (sala). Mostra as instruções no painel e abre as portas quando concluído.
    /// Os objetivos de cada nível chamam <see cref="SetProgress"/> e <see cref="Complete"/>.
    /// </summary>
    public class Level : MonoBehaviour
    {
        public int number = 1;
        public string title = "Nível";
        [TextArea(3, 8)]
        public string instructions = "";
        public TMP_Text panelText;
        public Door[] doorsToOpen;
        public Transform spawnPoint;
        [Tooltip("Componentes ligados ao concluir (ex.: chão de teletransporte da próxima sala).")]
        public Behaviour[] enableOnComplete;
        [Tooltip("Objetos ativados ao concluir (ex.: confetes).")]
        public GameObject[] activateOnComplete;
        public UnityEvent onCompleted = new UnityEvent();

        public bool isCompleted { get; private set; }

        string m_Progress = "";

        void Start() => RefreshPanel();

        public void SetProgress(string progress)
        {
            m_Progress = progress;
            RefreshPanel();
        }

        public void Complete()
        {
            if (isCompleted)
                return;

            isCompleted = true;
            Sfx.Success(panelText != null ? panelText.transform.position : transform.position);
            if (doorsToOpen != null)
            {
                foreach (var door in doorsToOpen)
                    if (door != null) door.Open();
            }

            if (enableOnComplete != null)
            {
                foreach (var behaviour in enableOnComplete)
                    if (behaviour != null) behaviour.enabled = true;
            }

            if (activateOnComplete != null)
            {
                foreach (var go in activateOnComplete)
                    if (go != null) go.SetActive(true);
            }

            onCompleted.Invoke();
            RefreshPanel();
        }

        public void RefreshPanel()
        {
            if (panelText == null)
                return;

            var status = isCompleted
                ? "<color=#7CFF8A><b>CONCLUÍDO!</b> Siga em frente.</color>"
                : $"<color=#FFD36B>{m_Progress}</color>";

            panelText.text =
                (number > 0 ? $"<size=55%><color=#7FE7FF>NÍVEL {number}</color></size>\n" : "") +
                $"<b>{title}</b>\n<size=62%>\n{instructions}\n\n{status}</size>";
        }
    }
}
