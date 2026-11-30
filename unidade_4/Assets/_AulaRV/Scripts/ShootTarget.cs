using System.Collections;
using UnityEngine;

namespace AulaRV
{
    public class ShootTarget : MonoBehaviour
    {
        public ShootingLevel owner;
        public Transform pivot;

        bool m_Hit;

        void OnCollisionEnter(Collision collision)
        {
            if (m_Hit || collision.collider.GetComponent<Projectile>() == null)
                return;

            m_Hit = true;
            Sfx.Hit(transform.position);
            if (TryGetComponent(out PingPongMover mover))
                mover.enabled = false;
            StartCoroutine(FallOver());
            owner.TargetHit();
        }

        IEnumerator FallOver()
        {
            var target = pivot != null ? pivot : transform;
            var from = target.localRotation;
            var to = from * Quaternion.Euler(80f, 0f, 0f);
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.3f)
            {
                target.localRotation = Quaternion.Slerp(from, to, t);
                yield return null;
            }

            target.localRotation = to;
        }
    }
}
