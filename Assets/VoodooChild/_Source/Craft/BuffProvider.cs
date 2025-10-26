using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source.Craft
{
    public class BuffProvider : ItemProvider
    {
        [field: SerializeField] public BuffCategory Category { get; private set; }
        [field: SerializeField] public BuffSO BuffSo { get; private set; }

        public UnityEvent onEntered;
        public UnityEvent onExited;
        
        public static event Action<BuffProvider> OnClickEvent;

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
            Debug.Log(Category);
            OnClickEvent?.Invoke(this);
        }
    }
}