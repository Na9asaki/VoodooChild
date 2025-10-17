using UnityEngine;

namespace VoodooChild._Source.Orders
{
    [CreateAssetMenu(fileName = "VoodooChild/Orders/OrderResultSO", menuName = "OrderResultSO")]
    public class OrderResultSO : ScriptableObject
    {
        [field: SerializeField] public string Description { get; private set; }
        [field: SerializeField] public float KarmaModifier { get; private set; }
        [field: SerializeField] public float ReputationModifier { get; private set; }
    }
}