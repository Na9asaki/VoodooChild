using System;
using UnityEngine;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.Orders
{
    public class OrderSystem : MonoBehaviour
    {
        [SerializeField] private OrderFactory factory;
        [SerializeField] private Workshop workshop;
        
        public Order Current { get; private set; }

        public void GiveTestOrder()
        {
            Current = factory.MakeTest();
            Current.Condition.OnComplete += Complete;
        }
        
        public void GiveOrder()
        {
            if (Current == null)
            {
                Current = factory.Make();
                workshop.Activate();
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