using System;
using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.Craft;

namespace VoodooChild._Source.Orders
{
    [CreateAssetMenu(fileName = "VoodooChild/Orders/OrderResultSO", menuName = "OrderResultSO")]
    public class OrderResultSO : ScriptableObject
    {
        [field: SerializeField] public string Description { get; private set; }
        [field: SerializeField] public float KarmaModifier { get; private set; }
        [field: SerializeField] public float ReputationModifier { get; private set; }
        
        [field: SerializeField] public List<CategoryTarget> CategoryTargets { get; private set; }
        
        [Serializable]
        public struct CategoryTarget
        {
            public BuffCategory category;
            [Range(-1, 1)] public float value;
        }
    }
}