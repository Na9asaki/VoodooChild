using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.CraftAffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Condition/Buff&Buff/Less", fileName = "Less")]
    public class BuffAndBuffGreater :  BuffAndBuffEffectsCondition
    {
        public override bool IsFulfilled(DollContext ctx)
        {
            return ctx.VectorResult.Get(first) > ctx.VectorResult.Get(second);
        }
    }
}