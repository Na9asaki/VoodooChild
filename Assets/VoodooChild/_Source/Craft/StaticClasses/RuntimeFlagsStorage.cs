using UnityEngine;

namespace VoodooChild._Source.Craft.StaticClasses
{
    public static class RuntimeFlagsStorage
    {
        public const string TutorialCompletedKey = "TutorialCompleted";
        public const int TutorialCompletedValue = 1;
        public const int TutorialNotCompletedValue = 0;
        
        public static void StoreInt(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
            PlayerPrefs.Save();
        }
        
        public static void StoreString(string key, string value)
        {
            PlayerPrefs.SetString(key, value);
            PlayerPrefs.Save();
        }

        public static int GetIntBy(string key)
        {
            return PlayerPrefs.GetInt(key, -1);
        }
        
        public static float GetFloatBy(string key)
        {
            return PlayerPrefs.GetFloat(key, -1);
        }
    }
}