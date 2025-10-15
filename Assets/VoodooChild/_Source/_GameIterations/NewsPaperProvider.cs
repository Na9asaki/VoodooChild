using TMPro;
using UnityEngine;
using VoodooChild._Source.ItemView;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source._GameIterations
{
    public class NewsPaperProvider : MonoBehaviour, IInteractable
    {
        [SerializeField] private TMP_Text[] texts;
        
        private CameraFocus  _cameraFocus;

        private void Awake()
        {
            _cameraFocus = FindAnyObjectByType<CameraFocus>();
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

        public void Interact()
        {
            _cameraFocus.Place(transform);
        }

        public void Cancel()
        {
            _cameraFocus.Remove();
        }
    }
}