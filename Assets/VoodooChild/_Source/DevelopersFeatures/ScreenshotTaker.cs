namespace VoodooChild._Source.DevelopersFeatures
{
    using UnityEngine;

    public class ScreenshotTaker : MonoBehaviour
    {
        [Header("Настройки скриншота")]
        public KeyCode screenshotKey = KeyCode.F12;
        public int superSize = 2;
        public string folder = "Screenshots";

        [Header("Защита для игроков")]
        public bool allowScreenshots = true; // включить только для тестов

        void Update()
        {
            // мурр… проверяем можно ли вообще делать скриншоты
#if UNITY_EDITOR
            TakeScreenshotCheck();
#else
        if (allowScreenshots)
            TakeScreenshotCheck();
#endif
        }

        void TakeScreenshotCheck()
        {
            if (Input.GetKeyDown(screenshotKey))
            {
                TakeScreenshot();
            }
        }

        void TakeScreenshot()
        {
            if (!allowScreenshots)
            {
                Debug.LogWarning("Скриншоты отключены для игроков~");
                return;
            }

            if (!System.IO.Directory.Exists(folder))
                System.IO.Directory.CreateDirectory(folder);

            string timestamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string filename = $"{folder}/screenshot_{timestamp}.png";

            ScreenCapture.CaptureScreenshot(filename, superSize);
            Debug.Log($"Мурр~ Скриншот сохранён: {filename}");
        }
    }

}