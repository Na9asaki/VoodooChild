using UnityEngine;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.AbstractClasses
{
    public abstract class ItemProvider : AbstractObjectProvider, IClickable
    {
        [SerializeField] protected ObjectProvider objectProvider;
        protected override void Awake()
        {
            base.Awake();
            objectProvider.OnInteract += Activate;
            objectProvider.OnCancel += Deactivate;
        }
        public override void Interact()
        {
            OnClick();
        }

        public abstract void OnHoverEnter();

        public abstract void OnHoverExit();

        public abstract void OnClick();
    }
}