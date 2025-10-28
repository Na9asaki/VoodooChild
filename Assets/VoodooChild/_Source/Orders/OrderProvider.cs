using TMPro;
using UnityEngine;
using VoodooChild._Source._GameIterations;
using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source.Orders
{
    public class OrderProvider : ObjectProvider
    {
        [SerializeField] public TMP_Text text;

        public MeshRenderer meshRenderer;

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