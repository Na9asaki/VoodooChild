using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.CraftAffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Condition/Buff&Buff/Equals", fileName = "Equals")]
    public class BuffAndBuffEquals : BuffAndBuffEffectsCondition
    {
        [SerializeField] private float error = 0.01f;
        public override bool IsFulfilled(DollContext ctx)
        {
            var value1 = ctx.VectorResult.Get(first);
            var value2 = ctx.VectorResult.Get(second);
            return Mathf.Abs(value1 - value2) <= error;
        }
    }
}