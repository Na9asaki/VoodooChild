using System;
using UnityEngine;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.AbstractClasses
{
    public abstract class ItemProvider : AbstractObjectProvider, IClickable
    {
        [SerializeField] protected AbstractObjectProvider objectProvider;

        public event Action OnHoverEntered;
        public event Action OnHoverExited;
        
        protected override void Awake()
        {
            base.Awake();
            if (objectProvider != null)
            {
                objectProvider.OnInteract += Activate;
                objectProvider.OnCancel += Deactivate;
            }
        }
        public override void Interact()
        {
            base.Interact();
            OnClick();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (objectProvider != null)
            {
                objectProvider.OnInteract -= Activate;
                objectProvider.OnCancel -= Deactivate;
            }
        }

        public virtual void OnHoverEnter()
        {
            EnteredTriggered();
            OnHoverEntered?.Invoke();
        }

        public virtual void OnHoverExit()
        {
            ExitedTriggered();
            OnHoverExited?.Invoke();
        }

        public abstract void OnClick();
    }
}