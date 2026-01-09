using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Source
{
    public class LevelLoader : MonoBehaviour
    {
        public static void LoadFirst()
        {
            SceneManager.LoadScene(0);
        }

        public static void LoadPcGameBadEndScene()
        {
            SceneManager.LoadScene(1);
        }
    }
}