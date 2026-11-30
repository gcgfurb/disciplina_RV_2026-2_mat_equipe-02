using UnityEngine;

namespace AulaRV
{
    public class ShapesLevel : MonoBehaviour
    {
        public Level level;
        public ShapeSocket[] sockets;

        void Start() => CheckSockets();

        public void CheckSockets()
        {
            if (level.isCompleted)
                return;

            int filled = 0;
            foreach (var socket in sockets)
                if (socket.isFilled) filled++;

            level.SetProgress($"Encaixadas: {filled} / {sockets.Length}");
            if (filled == sockets.Length)
                level.Complete();
        }
    }
}
