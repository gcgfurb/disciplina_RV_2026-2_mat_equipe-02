using UnityEngine;

namespace AulaRV
{
    public class Projectile : MonoBehaviour
    {
        void OnCollisionEnter(Collision collision) => Destroy(gameObject, 0.05f);
    }
}
