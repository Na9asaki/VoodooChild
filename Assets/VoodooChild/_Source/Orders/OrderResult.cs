using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using VoodooChild._Source.Craft;
using VoodooChild._Source.Craft.CraftStates;
using VoodooChild._Source.Craft.Dolls;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.Orders
{
    public class OrderResult : MonoBehaviour
    {
        [SerializeField] private float timeToCalculateResult = 1.5f;
        
        [SerializeField] private float minimalModifier;
        [SerializeField] private float maximalModifier;
        
        [SerializeField] private Doll doll;
        [SerializeField] private DollView dollView;
        [SerializeField] private OrderSystem orderSystem;
        [SerializeField] private Workshop workshop;
        
        public UnityEvent OnEffectStartedUnityEvent;
        public static event Action OnEffectStarted;
        public static event Action OnComplete;

        private IEnumerator EffectRoutine()
        {
            OnEffectStarted?.Invoke();
            OnEffectStartedUnityEvent?.Invoke();
            yield return new WaitForSeconds(timeToCalculateResult);
            Calculate();
        }
        
        private void Calculate()
        {
            doll.Implement();
            var result = doll.Coefficients;
            var number = orderSystem.Current.Condition.Complete(result);
            OnComplete?.Invoke();
            orderSystem.Complete(orderSystem.Current.Results[number]);
        }

        private void StartCalculate()
        {
            StartCoroutine(EffectRoutine());
        }

        private void OnEnable()
        {
            RitualStand.OnRitualCompleted += StartCalculate;
            //OrderAction.OnAction += StartCalculate;
        }

        private void OnDisable()
        {
            RitualStand.OnRitualCompleted -= StartCalculate;
        }
    }
}