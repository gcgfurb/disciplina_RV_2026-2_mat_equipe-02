using UnityEngine;
using UnityEngine.SceneManagement;

namespace AulaRV
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager instance { get; private set; }

        public Level[] levels;
        public Transform startPoint;

        void Awake() => instance = this;

        public Level currentLevel
        {
            get
            {
                foreach (var level in levels)
                    if (level != null && !level.isCompleted)
                        return level;
                return levels.Length > 0 ? levels[levels.Length - 1] : null;
            }
        }

        public Transform respawnPoint
        {
            get
            {
                var level = currentLevel;
                return level != null && level.spawnPoint != null ? level.spawnPoint : startPoint;
            }
        }

        public void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
