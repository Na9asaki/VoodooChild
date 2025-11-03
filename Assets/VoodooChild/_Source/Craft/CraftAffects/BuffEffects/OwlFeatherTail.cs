using UnityEngine;
using VoodooChild._Source.Craft.CraftItems;
using VoodooChild._Source.Craft.Dolls;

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
                if (coefficient.Value < 0)
                {
                    newPoints *= -1;
                    break;
                }
            }
            ctx.VectorResult.Set(category, ctx.VectorResult.Get(category) + newPoints);
        }
    }
}