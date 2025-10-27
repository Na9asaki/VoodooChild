using UnityEngine.Events;

namespace VoodooChild._Source.AbstractClasses
{
    public class ConcreteItemProvider : ItemProvider
    {
        public UnityEvent onHoverEntered;
        public UnityEvent onHoverExited;
        public UnityEvent onClicked;
        
        public override void OnHoverEnter()
        {
            onHoverEntered?.Invoke();
        }

        public override void OnHoverExit()
        {
            onHoverExited?.Invoke();
        }

        public override void OnClick()
        {
            onClicked?.Invoke();
        }
    }
}