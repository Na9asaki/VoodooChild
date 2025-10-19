using System;
using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.Craft;

namespace VoodooChild._Source.Orders
{
    [CreateAssetMenu(menuName = "VoodooChild/Orders/OrderSO", fileName = "OrderSO")]
    public class OrderSO : ScriptableObject
    {
        public enum ComparisonMode {
            AtLeast,  
            AtMost,    
            Closest   
        }

        public enum OrderType
        {
            Evil = 0,
            Peaceful = 1
        }
        
        [Serializable]
        public struct CategoryTarget
        {
            public BuffCategory category;
            [Range(0, 1)] public float value;
            public ComparisonMode comparisonMode;
        }
        [field: SerializeField] public string Description { get; private set; }
        
        [field: SerializeField] public List<CategoryTarget> CategoryTargets { get; private set; }
        [field: SerializeField] public List<OrderResultSO> OrderResults { get; private set; }
        [field: SerializeField] public OrderType Type { get; private set; }
    }
}