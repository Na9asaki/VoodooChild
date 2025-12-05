using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using VoodooChild._Source._GameIterations;
using VoodooChild._Source.Craft;
using VoodooChild._Source.PlayerInteractions;
using Random = UnityEngine.Random;

namespace VoodooChild._Source.Orders
{
    public class OrderSystem : MonoBehaviour
    {
        [SerializeField] private OrderFactory factory;
        [SerializeField] private Workshop workshop;
        [SerializeField] private Watch watch;
        [SerializeField] private NewsPaper newsPaper;
        [SerializeField] private int orderInDay = 3;
        [SerializeField] private Vector2 timeToGiveNextOrder;

        public UnityEvent OnOrderGived;
        public UnityEvent OnOrdersCompletedEvent;
        public static event Action OnOrdersCompleted;
        
        public Order Current { get; private set; }
        private int _currentOrderInDay = 0;
        private Order _testOrder;

        private bool _tutorialState = false;

        public void PlayTest()
        {
            _tutorialState = true;
        }

        public void StopTest()
        {
            _tutorialState = false;
        }
        
        public void GiveOrder()
        {
            if (Current == null)
            {
                OnOrderGived?.Invoke();
                if (_tutorialState)
                    Current = factory.MakeTest();
                else
                    Current = factory.Make();
                if (Current != null)
                {
                    workshop.Activate();
                    _currentOrderInDay++;
                }
                else
                {
                    OnOrdersCompleted?.Invoke();
                    OnOrdersCompletedEvent?.Invoke();
                }
            }
        }

        private IEnumerator GiveOrderRoutine()
        {
            yield return new WaitForSeconds(Random.Range(timeToGiveNextOrder.x, timeToGiveNextOrder.y));
            GiveOrder();
        }

        public void Complete(OrderResultSO orderResult)
        {
            newsPaper.Add(orderResult);
            if (Current == _testOrder)
            {
                Current = null;
                return;
            }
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