using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace VoodooChild._Source.Orders
{
    public class OrderFactory : MonoBehaviour
    {
        [SerializeField] private List<OrderSO> orders;
        [SerializeField] private OrderSO testOrder;
        [SerializeField] private OrderProvider orderProviderPrefab;
        [SerializeField] private Transform spawnPoint;

        public event Action OnOrdersCompleted;
        
        private List<OrderSO> _orders;
        private int _currentOrder;

        private OrderProvider _previousOrderList;
        
        private void GenerateQueue()
        {
            _orders = new List<OrderSO>(orders);
            for (int i = orders.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (_orders[i], _orders[j]) = (_orders[j], _orders[i]);
            }
        }

        public Order MakeTest()
        {
            var orderSo = testOrder;
            var order = new Order(orderSo);
            return order;
        }
        
        public Order Make()
        {
            if (_previousOrderList != null)
            {
                Destroy(_previousOrderList);
                _previousOrderList = null;
            }
            if (_orders == null) GenerateQueue();
            if (_currentOrder >= _orders.Count)
            {
                OnOrdersCompleted?.Invoke();
                return null;
            }
            var orderSo = _orders[_currentOrder];
            _currentOrder++;
            var order = new Order(orderSo);
            _previousOrderList = Instantiate(orderProviderPrefab, spawnPoint.position, spawnPoint.rotation);
            _previousOrderList.Set(order);
            return order;
        }
    }
}