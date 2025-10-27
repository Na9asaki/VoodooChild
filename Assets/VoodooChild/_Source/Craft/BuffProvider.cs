using System;
using UnityEngine;
using UnityEngine.Events;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft
{
    public class BuffProvider : ItemProvider
    {
        [field: SerializeField] public AbstractCraftItem BuffCraftSo { get; private set; }

        public UnityEvent onEntered;
        public UnityEvent onExited;
        
        public bool IsPlaced { get; private set; }
        
        public static event Action<BuffProvider> OnClickEvent;

        public void Place()
        {
            IsPlaced = true;
        }

        public override void OnHoverEnter()
        {
            onEntered?.Invoke();
        }

        public override void OnHoverExit()
        {
            onExited?.Invoke();
        }

        public override void OnClick()
        {
            Debug.Log(IsPlaced);
            if (!IsPlaced)
            {
                OnClickEvent?.Invoke(this);
            }
        }
    }
}