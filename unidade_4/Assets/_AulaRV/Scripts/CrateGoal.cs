using UnityEngine;

namespace AulaRV
{
    [RequireComponent(typeof(Collider))]
    public class CrateGoal : MonoBehaviour
    {
        public Level level;

        void OnTriggerStay(Collider other)
        {
            if (level.isCompleted)
                return;

            var crate = other.GetComponentInParent<Respawnable>();
            if (crate != null && crate.kind == "caixa" && !crate.isHeld)
                level.Complete();
        }
    }
}
