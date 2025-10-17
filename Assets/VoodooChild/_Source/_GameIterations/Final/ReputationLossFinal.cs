using UnityEngine;
using UnityEngine.Events;

namespace VoodooChild._Source._GameIterations.Final
{
    public class ReputationLossFinal : GameFinal
    {
        public UnityEvent OnReputationLoss;

        private void OnEnable()
        {
            karmaSystem.OnReputationCritical.AddListener(Activate);
            DaySystem.OnDayReseted += Show;
        }

        private void OnDisable()
        {
            DaySystem.OnDayReseted -= Show;
        }

        private void Activate()
        {
            Debug.Log("REPUTATION LOST");
            _canActivated = true;
        }

        protected override void Show()
        {
            Debug.Log("DAY RESETED");
            if(!_canActivated) return;
            Release();
            resultText.text =
                "Сегодня была сожжена лавка-вуду! Очевидцы сообщают о странных людях в костюмах!";
        }
    }
}