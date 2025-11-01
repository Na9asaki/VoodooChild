using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft.CraftAffects.BuffEffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Category/Buff/Base",  fileName = "Base")]
    public class BaseBuffEffect : BuffAffectScriptableObject
    {
        [SerializeField] protected float points;
        [SerializeField] protected BuffCategory category;
        [SerializeField] protected float heatPoints;
        public override void Affect(DollContext ctx)
        {
            ctx.VectorResult.Set(category, ctx.VectorResult.Get(category) + points);
            ctx.HeatPoints +=  heatPoints;
        }

        public override void Cancel(DollContext ctx)
        {
            ctx.VectorResult.Set(category, ctx.VectorResult.Get(category) - points);
            ctx.HeatPoints -= heatPoints;
        }
    }
}