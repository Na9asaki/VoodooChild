using TMPro;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.ItemView;

namespace VoodooChild._Source._GameIterations
{
    public class NewsPaperProvider : ObjectProvider
    {
        [SerializeField] private TMP_Text[] texts;

        protected override void Awake()
        {
            base.Awake();
            gameObject.AddComponent<DailyCleanupTag>();
        }

        public void Set(string[] info)
        {
            for (int i = 0; i < texts.Length; i++)
            {
                if (i >= info.Length) break;
                texts[i].text = info[i]; 
            }
        }
    }
}