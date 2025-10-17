using UnityEngine;
using UnityEngine.SceneManagement;

namespace VoodooChild._Source.ScenesController
{
    public class SceneLoader : MonoBehaviour
    {
        public static void Restart()
        {
            SceneManager.LoadScene(0);
        }
    }
}