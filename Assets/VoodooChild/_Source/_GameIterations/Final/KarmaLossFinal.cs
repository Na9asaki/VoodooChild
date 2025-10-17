using System;
using UnityEngine.Events;

namespace VoodooChild._Source._GameIterations.Final
{
    public class KarmaLossFinal : GameFinal
    {
        public UnityEvent OnKarmaLoss;

        private void OnEnable()
        {
            karmaSystem.OnKarmaCritical.AddListener(Activate);
            DaySystem.OnDayReseted += Show;
        }

        private void OnDisable()
        {
            DaySystem.OnDayReseted -= Show;
        }

        private void Activate()
        {
            _canActivated = true;
        }

        protected override void Show()
        {
            if(!_canActivated) return;
            Release();
            resultText.text =
                "Владелец Лавки-Вуду был найден мертвым! Причину смерти установить не удалось, подозрение на инсульт";
            
        }
    }
}