using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace AulaRV
{
    [RequireComponent(typeof(XRGrabInteractable))]
    public class SimpleBlaster : MonoBehaviour
    {
        public Transform muzzle;
        public float speed = 18f;
        public float cooldown = 0.2f;
        public Material projectileMaterial;

        float m_NextShot;

        void Awake()
        {
            GetComponent<XRGrabInteractable>().activated.AddListener(OnActivated);
        }

        void OnActivated(ActivateEventArgs args)
        {
            if (Time.time < m_NextShot)
                return;

            m_NextShot = Time.time + cooldown;
            Fire();
            Haptics.Pulse(args.interactorObject, 0.7f, 0.08f);
        }

        public void Fire()
        {
            var shot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            shot.name = "Projetil";
            shot.transform.SetPositionAndRotation(muzzle.position + muzzle.forward * 0.05f, muzzle.rotation);
            shot.transform.localScale = Vector3.one * 0.05f;
            if (projectileMaterial != null)
                shot.GetComponent<Renderer>().sharedMaterial = projectileMaterial;

            var body = shot.AddComponent<Rigidbody>();
            body.useGravity = false;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.linearVelocity = muzzle.forward * speed;
            shot.AddComponent<Projectile>();

            // Não colidir com o próprio blaster.
            foreach (var col in GetComponentsInChildren<Collider>())
                Physics.IgnoreCollision(shot.GetComponent<Collider>(), col);

            Destroy(shot, 3f);
            Sfx.Shoot(muzzle.position);
        }
    }
}
