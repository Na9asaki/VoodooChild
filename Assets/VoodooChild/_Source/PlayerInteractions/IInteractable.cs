using System;

namespace VoodooChild._Source.PlayerInteractions
{
    public interface IInteractable
    {
        public bool CanControlBlockRequired { get; set; }
        public event Action OnDestroyed;
        public event Action OnDeactivated;
        public event Action OnActivated;
        public void Interact();
        public void Cancel();
    }
}