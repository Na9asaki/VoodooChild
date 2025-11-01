using UnityEngine;
using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft.CraftAffects.BuffEffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Category/Buff/OwlTail",  fileName = "OwlTail")]
    public class OwlFeatherTail : BaseBuffEffect
    {
        public override void Affect(DollContext ctx)
        {
            var newPoints = points;
            foreach (var coefficient in ctx.VectorResult.CurrentVector)
            {
                if (coefficient < 0)
                {
                    newPoints *= -1;
                    break;
                }
            }
            ctx.VectorResult.Set(category, ctx.VectorResult.Get(category) + newPoints);
        }

        public override void Cancel(DollContext ctx)
        {
            var newPoints = points;
            ctx.VectorResult.Set(category, ctx.VectorResult.Get(category) - newPoints);
        }
    }
}