using System;
using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.Craft;

namespace VoodooChild._Source.Orders
{
    [CreateAssetMenu(menuName = "VoodooChild/Orders/OrderSO", fileName = "OrderSO")]
    public class OrderSO : ScriptableObject
    {
        public enum OrderType
        {
            Evil = 0,
            Peaceful = 1
        }
        [field: SerializeField] public string Description { get; private set; }
        [field: SerializeField] public List<OrderResultSO> OrderResults { get; private set; }
        [field: SerializeField] public OrderType Type { get; private set; }
    }
}