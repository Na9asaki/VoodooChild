using TMPro;
using UnityEngine;
using VoodooChild._Source._GameIterations;
using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source.Orders
{
    public class OrderProvider : ObjectProvider
    {
        [SerializeField] private TMP_Text text;

        protected override void Awake()
        {
            base.Awake();
            gameObject.AddComponent<DailyCleanupTag>();
        }

        public void Set(Order order)
        {
            text.text = order.Description;
        }
    }
}