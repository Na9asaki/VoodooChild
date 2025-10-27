using UnityEngine;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.AbstractClasses
{
    public abstract class ItemProvider : AbstractObjectProvider, IClickable
    {
        [SerializeField] protected AbstractObjectProvider objectProvider;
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

        public abstract void OnHoverEnter();

        public abstract void OnHoverExit();

        public abstract void OnClick();
    }
}