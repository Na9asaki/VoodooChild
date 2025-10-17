using System;
using UnityEngine;
using UnityEngine.Events;
using VoodooChild._Source.Orders;

namespace VoodooChild._Source._GameIterations
{
    public class KarmaSystem : MonoBehaviour
    {
       [SerializeField] private float karmaValue;
       [SerializeField] private float reputationValue;
       [SerializeField] private float maxValue = 60;
       
        public UnityEvent OnKarmaHigh;
        public UnityEvent OnKarmaNeutral;
        public UnityEvent OnKarmaLow;
        public UnityEvent OnKarmaCritical;
        
        public UnityEvent OnReputationHigh;
        public UnityEvent OnReputationNeutral;
        public UnityEvent OnReputationLow;
        public UnityEvent OnReputationCritical;
        
        public static event Action<float> OnKarmaValueChanged;
        public static event Action<float> OnreputationValueChanged;

        private void OnEnable()
        {
            OrderResult.OnComplete += OnComplete;
        }

        private void OnDisable()
        {
            OrderResult.OnComplete += OnComplete;
        }

        private void InvokeValueStatus(float value, bool isKarma)
        {
            if (isKarma)
            {
                if (value >= 75)
                {
                    OnKarmaHigh.Invoke();
                }
                else if (value >= 50)
                {
                    OnKarmaNeutral.Invoke();
                }
                else if (value >= 25)
                {
                    OnKarmaLow.Invoke();
                }
                else
                {
                    OnKarmaCritical.Invoke();
                }
                OnKarmaValueChanged?.Invoke(value);
            }
            else
            {
                if (value >= 75)
                {
                    OnReputationHigh.Invoke();
                }
                else if (value >= 50)
                {
                    OnReputationNeutral.Invoke();
                }
                else if (value >= 25)
                {
                    OnReputationLow.Invoke();
                }
                else
                {
                    OnReputationCritical.Invoke();
                }
                OnreputationValueChanged?.Invoke(value);
            }
        }

        private void OnComplete(OrderResultSO resultSo)
        {
            karmaValue = Mathf.Clamp(karmaValue + resultSo.KarmaModifier, 0, maxValue);
            reputationValue = Mathf.Clamp(reputationValue + resultSo.ReputationModifier, 0, maxValue);
            InvokeValueStatus(karmaValue / maxValue * 100, true);
            InvokeValueStatus(reputationValue / maxValue * 100, false);
        }
    }
}