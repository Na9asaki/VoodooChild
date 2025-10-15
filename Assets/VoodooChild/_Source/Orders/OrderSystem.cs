using System;
using UnityEngine;

namespace VoodooChild._Source.Orders
{
    public class OrderSystem : MonoBehaviour
    {
        [SerializeField] private OrderFactory factory;
        
        public Order Current { get; private set; }

        private void Start()
        {
            GiveOrder();
        }

        public void GiveOrder()
        {
            if (Current == null)
            {
                Current = factory.Make();
                Current.Condition.OnComplete += Complete;
            }
        }

        private void Complete()
        {
            Current.Condition.OnComplete -= Complete;
            Current = null;
            GiveOrder();
        }
    }
}