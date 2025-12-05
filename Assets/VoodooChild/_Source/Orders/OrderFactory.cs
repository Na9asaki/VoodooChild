using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

namespace VoodooChild._Source.Orders
{
    public class OrderFactory : MonoBehaviour
    {
        [SerializeField] private List<OrderSO> orders;
        [SerializeField] private List<OrderSO> testOrder;
        [SerializeField] private OrderProvider orderProviderPrefab;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private Animator spawnPointAnimator;
        
        [SerializeField] private Color[] orderColors;
        [SerializeField] private Color[] textColors;
        
        private List<OrderSO> _orders;
        private int _currentOrder;
        private int _currentTestOrder;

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
            var orderSo = testOrder[_currentTestOrder++];
            var order = new Order(orderSo);
            return order;
        }
        
        public Order Make()
        {
            if (_previousOrderList != null)
            {
                Destroy(_previousOrderList.gameObject);
                _previousOrderList = null;
            }
            if (_orders == null) GenerateQueue();
            if (_currentOrder >= _orders.Count)
            {
                return null;
            }
            var orderSo = _orders[_currentOrder];
            _currentOrder++;
            var order = new Order(orderSo);
            spawnPointAnimator.SetTrigger("Spawn");
            _previousOrderList = Instantiate(orderProviderPrefab, spawnPointAnimator.transform.position, spawnPointAnimator.transform.rotation);
            _previousOrderList.Set(order);
            _previousOrderList.transform.SetParent(spawnPointAnimator.transform);

            _previousOrderList.text.color = textColors[(int)orderSo.Type];
            _previousOrderList.meshRenderer.material.color = orderColors[(int)orderSo.Type];
            return order;
        }
    }
}