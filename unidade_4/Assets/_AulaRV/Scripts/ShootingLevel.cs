using System.Collections;
using UnityEngine;

namespace AulaRV
{
    public class ShootingLevel : MonoBehaviour
    {
        public Level level;
        public int targetCount = 5;
        public ShootTarget[] targets;
        public float clearDelay = 0.6f;
        public float clearTime = 1.2f;

        int m_Hits;

        void Start() => UpdateProgress();

        public void TargetHit()
        {
            m_Hits++;
            UpdateProgress();
            if (m_Hits >= targetCount)
            {
                level.Complete();
                StartCoroutine(ClearTargets());
            }
        }

        IEnumerator ClearTargets()
        {
            yield return new WaitForSeconds(clearDelay);

            // Cada alvo é filho de uma raiz (que pode ter um PingPongMover); paramos e afundamos a raiz.
            var roots = new Transform[targets.Length];
            var starts = new Vector3[targets.Length];
            for (int i = 0; i < targets.Length; i++)
            {
                var root = targets[i].pivot != null && targets[i].pivot.parent != null ? targets[i].pivot.parent : targets[i].transform;
                if (root.TryGetComponent(out PingPongMover mover))
                    mover.enabled = false;
                foreach (var col in root.GetComponentsInChildren<Collider>())
                    col.enabled = false;
                roots[i] = root;
                starts[i] = root.localPosition;
            }

            Sfx.Door(transform.position);
            for (float t = 0f; t < 1f; t += Time.deltaTime / clearTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t);
                for (int i = 0; i < roots.Length; i++)
                    roots[i].localPosition = starts[i] + Vector3.down * (k * 3f);
                yield return null;
            }

            foreach (var root in roots)
                root.gameObject.SetActive(false);
        }

        void UpdateProgress() => level.SetProgress($"Alvos: {m_Hits} / {targetCount}");
    }
}
