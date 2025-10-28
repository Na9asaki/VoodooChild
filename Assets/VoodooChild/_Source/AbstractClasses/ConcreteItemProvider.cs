using UnityEngine;
using UnityEngine.Events;

namespace VoodooChild._Source.AbstractClasses
{
    public class ConcreteItemProvider : ItemProvider
    {
        public UnityEvent onHoverEntered;
        public UnityEvent onHoverExited;
        public UnityEvent onClicked;

        public override void Activate()
        {
            base.Activate();
        }

        public override void Deactivate()
        {
            base.Deactivate();
            Debug.Log(name + "Deactivated");
        }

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