using System;
using UnityEngine;
using VoodooChild._Source.Orders;

namespace VoodooChild._Source._GameIterations
{
    public class DaySystem : MonoBehaviour
    {
        [SerializeField] private OrderSystem orderSystem;
        [SerializeField] private NewsPaper newsPaper;
        [SerializeField] private Animator blackScreen;

        public static event Action OnDayReseted;

        public void ResetDay()
        {
            var cleanup =
                FindObjectsByType<DailyCleanupTag>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID);
            foreach (var clean in cleanup)
            {
                Destroy(clean.gameObject);
            }
            
            newsPaper.GenerateNewsPaper();
            blackScreen.SetTrigger("Activate");
            orderSystem.GiveOrder();
            OnDayReseted?.Invoke();
        }
    }
}