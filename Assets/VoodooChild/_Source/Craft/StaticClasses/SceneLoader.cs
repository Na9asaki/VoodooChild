using UnityEngine.Device;
using UnityEngine.SceneManagement;

namespace VoodooChild._Source.Craft.StaticClasses
{
    public static class SceneLoader
    {
        public static void LoadMenu()
        {
            SceneManager.LoadScene(0);
        }

        public static void LoadGameplay()
        {
            SceneManager.LoadScene(1);
        }

        public static void Quit()
        {
            Application.Quit();
        }

        public static void RestartCurrent()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}