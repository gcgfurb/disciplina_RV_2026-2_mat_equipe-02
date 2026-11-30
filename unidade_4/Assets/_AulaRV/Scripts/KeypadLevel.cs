using TMPro;
using UnityEngine;

namespace AulaRV
{
    /// <summary>
    /// Nível 7: teclado numérico em uma interface (UI) no mundo. A senha é sorteada a cada partida e os
    /// números ficam espalhados pela sala (um deles no teto), obrigando o jogador a olhar em volta.
    /// Os botões só respondem ao toque do dedo (a interação de UI dos raios é desligada no XR Origin).
    /// </summary>
    public class KeypadLevel : MonoBehaviour
    {
        public Level level;
        public TMP_Text display;
        public TMP_Text[] clueTexts;

        string m_Code = "";
        string m_Entered = "";

        void Start()
        {
            for (int i = 0; i < clueTexts.Length; i++)
            {
                var digit = Random.Range(0, 10).ToString();
                m_Code += digit;
                clueTexts[i].text = $"<size=60%>{i + 1}º número</size>\n<b>{digit}</b>";
            }

            UpdateDisplay();
        }

        public void PressDigit(int digit)
        {
            if (level.isCompleted || m_Entered.Length >= m_Code.Length)
                return;

            m_Entered += digit.ToString();
            Sfx.Click(display.transform.position);
            UpdateDisplay();
        }

        public void Erase()
        {
            if (level.isCompleted || m_Entered.Length == 0)
                return;

            m_Entered = m_Entered.Substring(0, m_Entered.Length - 1);
            Sfx.Click(display.transform.position);
            UpdateDisplay();
        }

        public void Submit()
        {
            if (level.isCompleted)
                return;

            if (m_Entered == m_Code)
            {
                display.text = "<color=#7CFF8A>ABERTO</color>";
                level.Complete();
                return;
            }

            Sfx.Error(display.transform.position);
            level.SetProgress("Senha errada!");
            m_Entered = "";
            display.text = "<color=#FF7A7A>ERRADO</color>";
        }

        void UpdateDisplay()
        {
            var text = "";
            for (int i = 0; i < m_Code.Length; i++)
                text += i < m_Entered.Length ? m_Entered[i] + " " : "_ ";
            display.text = text.TrimEnd();
        }
    }
}
