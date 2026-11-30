using UnityEngine;

namespace AulaRV
{
    public class PlayerRespawn : MonoBehaviour
    {
        public float fallLimitY = -3f;

        CharacterController m_Controller;

        void Awake() => m_Controller = GetComponent<CharacterController>();

        void Update()
        {
            if (transform.position.y > fallLimitY || LevelManager.instance == null)
                return;

            var point = LevelManager.instance.respawnPoint;
            if (m_Controller != null) m_Controller.enabled = false;
            transform.SetPositionAndRotation(point.position, point.rotation);
            if (m_Controller != null) m_Controller.enabled = true;
            Sfx.Error(point.position);
        }
    }
}
