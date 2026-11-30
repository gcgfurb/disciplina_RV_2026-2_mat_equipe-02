using System.Collections;
using UnityEngine;

namespace AulaRV
{
    [RequireComponent(typeof(Collider))]
    public class BallTarget : MonoBehaviour
    {
        public Level level;
        public int hitsRequired = 2;

        int m_Hits;

        void Start() => UpdateProgress();

        void OnTriggerEnter(Collider other)
        {
            var ball = other.GetComponentInParent<Respawnable>();
            if (ball == null || ball.kind != "bola" || ball.isHeld || ball.scored)
                return;

            ball.scored = true;

            m_Hits++;
            Sfx.Hit(transform.position);
            Haptics.Pulse(ball.lastInteractor, 0.8f, 0.25f);
            UpdateProgress();
            StartCoroutine(ReturnBall(ball));

            if (m_Hits >= hitsRequired)
                level.Complete();
        }

        IEnumerator ReturnBall(Respawnable ball)
        {
            yield return new WaitForSeconds(1f);
            ball.ResetToStart();
        }

        void UpdateProgress() => level.SetProgress($"Cestas: {Mathf.Min(m_Hits, hitsRequired)} / {hitsRequired}");
    }
}
