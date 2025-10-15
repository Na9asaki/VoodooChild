using UnityEngine;
using VoodooChild._Source.Orders;

namespace VoodooChild._Source._GameIterations
{
    public class KarmaSystem : MonoBehaviour
    {
        [SerializeField] private float value;

        private void OnEnable()
        {
            OrderResult.OnComplete += OnComplete;
        }

        private void OnDisable()
        {
            OrderResult.OnComplete += OnComplete;
        }

        private void OnComplete(OrderResultSO resultSo)
        {
            Add(resultSo.KarmaModifier);
        }

        private void Add(float delta)
        {
            value = Mathf.Clamp(value + delta, 0, 100);
        }
    }
}