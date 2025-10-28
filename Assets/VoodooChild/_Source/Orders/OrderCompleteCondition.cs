using System;
using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.Craft;

namespace VoodooChild._Source.Orders
{
    public class OrderCompleteCondition
    {
        private float[,] _targetVectorValues;

        public event Action OnComplete;

        private float CosSimilarity(float[] u, int rank)
        {
            float uMagn = 0;
            float vMagn = 0;
            float dotProduct = 0;

            for (int i = 0; i < u.Length; i++)
            {
                dotProduct += u[i] * _targetVectorValues[rank, i];
                vMagn += _targetVectorValues[rank, i] * _targetVectorValues[rank, i];
                uMagn += u[i] * u[i];
            }
            
            vMagn = Mathf.Sqrt(vMagn);
            uMagn = Mathf.Sqrt(uMagn);
            return dotProduct / (vMagn * uMagn);
        }
        
        public OrderCompleteCondition(OrderSO so)
        {
            _targetVectorValues = new float[so.OrderResults.Count, Enum.GetValues(typeof(BuffCategory)).Length];
            for (int i = 0; i < so.OrderResults.Count; i++)
            {
                var currentResult = so.OrderResults[i];
                for (int j = 0; j < Enum.GetValues(typeof(BuffCategory)).Length; j++)
                {
                    _targetVectorValues[i, j] = currentResult.CategoryTargets[j].value;
                }
            }
        }

        public int Complete(float[] currentVector)
        {
            int resultNumber = 0;
            float result = 0;
            for (int i = 0; i < _targetVectorValues.GetLength(0); i++)
            {
                float newResult = CosSimilarity(currentVector, i);
                if (newResult > result)
                {
                    result = newResult;
                    resultNumber = i;
                }
            }
            OnComplete?.Invoke();
            return resultNumber;
        }
    }
}