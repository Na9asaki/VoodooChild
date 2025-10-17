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

        private IEnumerator EffectRoutine(ActionModifier modifier)
        {
            OnEffectStarted?.Invoke();
            OnEffectStartedUnityEvent?.Invoke();
            yield return new WaitForSeconds(timeToCalculateResult);
            Calculate(modifier);
        }
        
        private void Calculate(ActionModifier modifier)
        {
            var result = new Dictionary<BuffCategory, float>();

            foreach (var pair in doll.Buffs)
            {
                float k = (pair.Value.Points + ((float)modifier) - minimalModifier) / (maximalModifier - minimalModifier);
                result[pair.Key] = k;
                Debug.Log($"Category: {pair.Key} | Points: {pair.Value.Points} |  Modifier: {k}");
            }
            var number = orderSystem.Current.Condition.Complete(result);
            Debug.Log($"Number: {number}");
            Debug.Log($"Results: {orderSystem.Current}");
            var orderResult = 
                Mathf.Clamp(Mathf.FloorToInt(orderSystem.Current.Results.Count * number), 0, 
                    orderSystem.Current.Results.Count - 1);
            Debug.Log($"OrderResult: {orderResult} | {orderSystem.Current.Results.Count}");
            OnComplete?.Invoke(orderSystem.Current.Results[orderResult]);
            doll.Dispose();
            dollView.Clear();
            workshop.Deactivate();
            orderSystem.Complete();
        }

        private void StartCalculate(ActionModifier modifier)
        {
            StartCoroutine(EffectRoutine(modifier));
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