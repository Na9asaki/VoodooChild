using System;
using UnityEngine;

namespace VoodooChild._Source.Orders
{
    public class OrderAction : MonoBehaviour
    {
        [field: SerializeField] public ActionModifier Modifier { get; private set; }
        
        public static event Action<ActionModifier> OnAction;

        private void OnMouseDown()
        {
            OnAction?.Invoke(Modifier);
        }
    }
}

public enum ActionModifier
{
    Pin = -1,
    Bow = 1
}