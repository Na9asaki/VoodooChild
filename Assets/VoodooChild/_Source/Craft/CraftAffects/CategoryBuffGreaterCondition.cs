using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.CraftAffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Condition/ValueGreater", fileName = "Greater")]
    public class CategoryBuffGreaterCondition : BuffEffectCondition
    {
        [SerializeField] private BuffCategory category;
        [SerializeField] private float value;
        
        public override bool IsFulfilled(DollContext ctx)
        {
            return ctx.VectorResult.CurrentVector[(int)category].Value >= value;
        }
    }
}