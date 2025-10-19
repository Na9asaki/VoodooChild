using System;
using UnityEngine;
using UnityEngine.Events;
using VoodooChild._Source.ItemView;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.AbstractClasses
{
    public abstract class ObjectProvider : MonoBehaviour, IInteractable
    {
        private CameraFocus _cameraFocus;
        private Collider _collider;

        public UnityEvent OnActivate;
        
        public UnityEvent OnInteractEvent;
        public UnityEvent OnCancelEvent;
        public event Action OnInteract;
        public event Action OnCancel;

        public event Action OnDestroyed;

        private void OnDestroy()
        {
            OnDestroyed?.Invoke();
        }

        protected virtual void Awake()
        {
            _cameraFocus = FindAnyObjectByType<CameraFocus>();
            _collider = GetComponent<Collider>();
        }

        public virtual void Deactivate()
        {
            _collider.enabled = false;
        }

        public virtual void Activate()
        {
            OnActivate.Invoke();
            _collider.enabled = true;
        }

        protected void InteractTriggered()
        {
            OnInteractEvent?.Invoke();
            OnInteract?.Invoke();
        }

        protected void CancelTriggered()
        {
            OnCancelEvent.Invoke();
            OnCancel?.Invoke();
        }

        public virtual void Interact()
        {
            InteractTriggered();
            _cameraFocus?.Place(transform);
        }

        public virtual void Cancel()
        {
            _cameraFocus?.Remove();
            CancelTriggered();
        }
    }
}