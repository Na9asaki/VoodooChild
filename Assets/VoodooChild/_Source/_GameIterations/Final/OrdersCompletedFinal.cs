using System;
using UnityEngine.Events;
using VoodooChild._Source.Orders;

namespace VoodooChild._Source._GameIterations.Final
{
    public class OrdersCompletedFinal : GameFinal
    {
        public UnityEvent OnOrdersCompleted;

        private void OnEnable()
        {
            OrderSystem.OnOrdersCompleted += Show;
        }

        private void OnDisable()
        {
            OrderSystem.OnOrdersCompleted -= Show;
        }

        protected override void Show()
        {
            OnOrdersCompleted.Invoke();
        }
    }
}