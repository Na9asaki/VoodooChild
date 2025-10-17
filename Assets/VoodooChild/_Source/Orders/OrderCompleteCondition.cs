using System;
using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.Craft;

namespace VoodooChild._Source.Orders
{
    public class OrderCompleteCondition
    {
        private Dictionary<(BuffCategory, OrderSO.ComparisonMode), float> _categories = new Dictionary<(BuffCategory, OrderSO.ComparisonMode), float>();

        public event Action OnComplete;

        public OrderCompleteCondition(OrderSO so)
        {
            var targets = so.CategoryTargets;
            foreach (var target in targets)
            {
                _categories.Add((target.category, target.comparisonMode), target.value);
            }
        }

        public float Complete(Dictionary<BuffCategory, float> completed)
        {
            int sum = 0;
            int success = 0;
            
            // А НУЖНО СРАВНИВАТЬ РЕЗУЛЬТАТ И ЗАКАЗ КАК БОЛЬШЕ ИЛИ МЕНЬШЕ?!?
            
            foreach (var key in _categories.Keys)
            {
                if (completed.TryGetValue(key.Item1, out var value))
                {
                    switch (key.Item2)
                    {
                        case OrderSO.ComparisonMode.Closest:
                            if (Mathf.Abs(value - _categories[key]) <= 0.1f)
                            {
                                success++;
                            }
                            break;
                        case OrderSO.ComparisonMode.AtLeast:
                            if (value <= _categories[key])
                            {
                                success++;
                            }
                            break;
                        case OrderSO.ComparisonMode.AtMost:
                            if (value >= _categories[key])
                            {
                                success++;
                            }
                            break;
                    }
                }

                sum++;
            }
            OnComplete?.Invoke();
            return (float)success / sum;
        }
    }
}