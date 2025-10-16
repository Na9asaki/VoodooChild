using System.Collections.Generic;
using UnityEngine;

namespace VoodooChild._Source.Orders
{
    public class OrderFactory : MonoBehaviour
    {
        [SerializeField] private List<OrderSO> orders;
        [SerializeField] private OrderSO testOrder;
        [SerializeField] private OrderProvider orderProviderPrefab;
        [SerializeField] private Transform spawnPoint;

        public Order MakeTest()
        {
            var orderSo = testOrder;
            var order = new Order(orderSo);
            return order;
        }
        
        public Order Make()
        {
            var orderSo = orders[Random.Range(0, orders.Count)];
            var order = new Order(orderSo);
            var orderProvider = Instantiate(orderProviderPrefab, spawnPoint.position, spawnPoint.rotation);
            orderProvider.Set(order);
            return order;
        }
    }
}