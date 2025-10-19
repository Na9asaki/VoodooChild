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
            float t = value * 100;
            if (isKarma)
            {
                if (t >= 75)
                {
                    OnKarmaHigh.Invoke();
                }
                else if (t >= 50)
                {
                    OnKarmaNeutral.Invoke();
                }
                else if (t >= 25)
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
                if (t >= 75)
                {
                    OnReputationHigh.Invoke();
                }
                else if (t >= 50)
                {
                    OnReputationNeutral.Invoke();
                }
                else if (t >= 25)
                {
                    OnReputationLow.Invoke();
                }
                else
                {
                    OnReputationCritical.Invoke();
                }
                OnreputationValueChanged?.Invoke(value);
            }
            Debug.Log($"Karma : Rep | {karmaValue} : {reputationValue}");
        }

        private void OnComplete(OrderResultSO resultSo)
        {
            karmaValue = Mathf.Clamp(karmaValue + resultSo.KarmaModifier, 0, maxValue);
            reputationValue = Mathf.Clamp(reputationValue + resultSo.ReputationModifier, 0, maxValue);
            Debug.Log(karmaValue);
            Debug.Log(reputationValue);
            InvokeValueStatus(karmaValue / maxValue, true);
            InvokeValueStatus(reputationValue / maxValue, false);
        }
    }
}