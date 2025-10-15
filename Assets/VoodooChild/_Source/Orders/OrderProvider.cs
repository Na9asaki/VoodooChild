using System;
using TMPro;
using UnityEngine;
using VoodooChild._Source._GameIterations;
using VoodooChild._Source.ItemView;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.Orders
{
    public class OrderProvider : MonoBehaviour, IInteractable
    {
        [SerializeField] private TMP_Text text;
        private CameraFocus _cameraFocus;

        private void Awake()
        {
            _cameraFocus = FindAnyObjectByType<CameraFocus>();
            gameObject.AddComponent<DailyCleanupTag>();
        }

        public void Set(Order order)
        {
            text.text = order.Description;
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