using System;
using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.Craft;

namespace VoodooChild._Source.Orders
{
    public class OrderResult : MonoBehaviour
    {
        [SerializeField] private float minimalModifier;
        [SerializeField] private float maximalModifier;
        
        [SerializeField] private Doll doll;
        [SerializeField] private DollView dollView;
        [SerializeField] private OrderSystem orderSystem;
        public static event Action<OrderResultSO> OnComplete;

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
            var orderResult = 
                Mathf.Clamp(Mathf.FloorToInt(orderSystem.Current.Results.Count * number), 0, 
                    orderSystem.Current.Results.Count - 1);
            Debug.Log($"OrderResult: {orderResult} | {orderSystem.Current.Results.Count}");
            OnComplete?.Invoke(orderSystem.Current.Results[orderResult]);
            doll.Dispose();
            dollView.Clear();
        }

        private void OnEnable()
        {
            OrderAction.OnAction += Calculate;
        }

        private void OnDisable()
        {
            OrderAction.OnAction -= Calculate;
        }
    }
}