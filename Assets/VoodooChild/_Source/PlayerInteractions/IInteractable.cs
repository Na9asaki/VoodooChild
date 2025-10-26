using System;

namespace VoodooChild._Source.PlayerInteractions
{
    public interface IInteractable
    {
        public bool CanControlBlockRequired { get; set; }
        public event Action OnDestroyed;
        public void Interact();
        public void Cancel();
    }
}