using UnityEngine;
using VoodooChild._Source.ItemView;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source._GameIterations
{
    public class Watch : MonoBehaviour, IInteractable
    {
        private CameraFocus _cameraFocus;
        private DaySystem _daySystem;

        private void Awake()
        {
            _cameraFocus = FindAnyObjectByType<CameraFocus>();
            _daySystem = FindAnyObjectByType<DaySystem>();
        }

        private void OnMouseDown()
        {
            _daySystem.ResetDay();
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