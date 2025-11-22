using System;
using UnityEngine;
using UnityEngine.Events;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.AbstractClasses
{
    public class AbstractObjectProvider : MonoBehaviour, IInteractable
    {
        private Collider _collider;

        public UnityEvent OnActivate;
        public UnityEvent OnDeactivate;
        public UnityEvent OnInteractEvent;
        public UnityEvent OnCancelEvent;
        
        public event Action OnDestroyed;
        public event Action OnDeactivated;
        public event Action OnActivated;
        public event Action OnInteract;
        public event Action OnCancel;
        public event Action OnEntered;
        public event Action OnExited;

        [field: SerializeField] public bool CanControlBlockRequired { get; set; } = true;

        protected virtual void OnDestroy()
        {
            OnDestroyed?.Invoke();
        }

        protected virtual void Awake()
        {
            _collider = GetComponent<Collider>();
        }

        public virtual void Deactivate()
        {
            OnDeactivated?.Invoke();
            OnDeactivate?.Invoke();
            _collider.enabled = false;
        }

        public virtual void Activate()
        {
            OnActivated?.Invoke();
            OnActivate.Invoke();
            _collider.enabled = true;
        }

        protected void EnteredTriggered()
        {
            OnEntered?.Invoke();
        }

        protected void ExitedTriggered()
        {
            OnExited?.Invoke();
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
        }

        public virtual void Cancel()
        {
            CancelTriggered();
        }
    }
}