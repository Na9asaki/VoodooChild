using System;
using System.Collections;
using UnityEngine;
using VoodooChild._Source.Orders;

namespace VoodooChild._Source._GameIterations
{
    public class DaySystem : MonoBehaviour
    {
        [SerializeField] private OrderSystem orderSystem;
        [SerializeField] private NewsPaper newsPaper;
        [SerializeField] private Animator blackScreen;
        [SerializeField] private float blackScreenDelay = 1f;

        public static event Action OnDayReseted;

        private IEnumerator ResetDayRoutine()
        {
            yield return new WaitForSeconds(blackScreenDelay/2);
            var cleanup =
                FindObjectsByType<DailyCleanupTag>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID);
            foreach (var clean in cleanup)
            {
                Destroy(clean.gameObject);
            }
            
            newsPaper.GenerateNewsPaper();
            
            yield return new WaitForSeconds(blackScreenDelay/2);
            orderSystem.GiveOrder();
            OnDayReseted?.Invoke();
        }
        
        public void ResetDay()
        {
            blackScreen.SetTrigger("Activate");
            StartCoroutine(ResetDayRoutine());
        }
    }
}