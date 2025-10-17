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
            OrderSystem.OnOrdersCompleted += Activate;
            DaySystem.OnDayReseted += Show;
        }

        private void OnDisable()
        {
            OrderSystem.OnOrdersCompleted -= Activate;
            DaySystem.OnDayReseted -= Show;
        }
        
        private void Activate()
        {
            _canActivated = true;
        }

        protected override void Show()
        {
            if (!_canActivated) return;
            Release();
            resultText.text =
                "Популярная лавка-вуду закрывается! Со слов владельца он хочет бросить бизнес и наслаждаться жизнью!";
        }
    }
}