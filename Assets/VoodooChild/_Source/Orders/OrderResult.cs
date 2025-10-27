using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using VoodooChild._Source.Craft;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.Orders
{
    public class OrderResult : MonoBehaviour
    {
        [SerializeField] private float timeToCalculateResult = 1.5f;
        
        [SerializeField] private float minimalModifier;
        [SerializeField] private float maximalModifier;
        
        [SerializeField] private Doll doll;
        [SerializeField] private DollView dollView;
        [SerializeField] private OrderSystem orderSystem;
        [SerializeField] private Workshop workshop;
        public static event Action<OrderResultSO> OnComplete;
        public UnityEvent OnEffectStartedUnityEvent;
        public static event Action OnEffectStarted;

        private IEnumerator EffectRoutine()
        {
            OnEffectStarted?.Invoke();
            OnEffectStartedUnityEvent?.Invoke();
            yield return new WaitForSeconds(timeToCalculateResult);
            Calculate();
        }
        
        private void Calculate()
        {
            var result = new float[Enum.GetValues(typeof(BuffCategory)).Length];

            int i = 0;
            foreach (var pair in doll.Buffs)
            {
                float k = 0;
                foreach (var buff in pair.Value)
                {
                    k += buff.Points;
                }
                result[i] = k;
                i++;
            }
            var number = orderSystem.Current.Condition.Complete(result);
            OnComplete?.Invoke(orderSystem.Current.Results[number]);
            doll.Dispose();
            dollView.Clear();
            workshop.Deactivate();
            orderSystem.Complete();
        }

        private void StartCalculate()
        {
            StartCoroutine(EffectRoutine());
        }

        private void OnEnable()
        {
            OrderAction.OnAction += StartCalculate;
        }

        private void OnDisable()
        {
            OrderAction.OnAction -= StartCalculate;
        }
    }
}