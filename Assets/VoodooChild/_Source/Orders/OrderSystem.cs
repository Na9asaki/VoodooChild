using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using VoodooChild._Source._GameIterations;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.Orders
{
    public class OrderSystem : MonoBehaviour
    {
        [SerializeField] private OrderFactory factory;
        [SerializeField] private Workshop workshop;
        [SerializeField] private Watch watch;
        [SerializeField] private int orderInDay = 3;
        [SerializeField] private Vector2 timeToGiveNextOrder;

        public UnityEvent OnOrderGived;
        
        public Order Current { get; private set; }
        private int _currentOrderInDay = 0;

        public void GiveTestOrder()
        {
            Current = factory.MakeTest();
            Current.Condition.OnComplete += Complete;
        }
        
        public void GiveOrder()
        {
            if (Current == null)
            {
                OnOrderGived?.Invoke();
                Current = factory.Make();
                if (Current != null)
                {
                    workshop.Activate();
                    _currentOrderInDay++;
                }
            }
        }

        private IEnumerator GiveOrderRoutine()
        {
            yield return new WaitForSeconds(Random.Range(timeToGiveNextOrder.x, timeToGiveNextOrder.y));
            GiveOrder();
        }

        public void Complete()
        {
            Current = null;
            if (_currentOrderInDay == orderInDay)
            {
                _currentOrderInDay = 0;
                watch.Activate();
            }
            else
            {
                StartCoroutine(GiveOrderRoutine());
            }
        }
    }
}