using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft.CraftAffects.MaterialEffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Category/Material/DoubleMultiplierFirstTwo",  fileName = "DoubleMultiplierFirstTwo")]
    public class MultiplierFirstTwoMaterialEffect : MaterialAffectScriptableObject
    {
        [SerializeField] private float multiplier;
        public override void Affect(DollContext ctx)
        {
            ctx.VectorResult.Set(0, ctx.VectorResult.Get(0) * multiplier);
            ctx.VectorResult.Set(1, ctx.VectorResult.Get(1) * multiplier);
        }

        public override void Cancel(DollContext ctx)
        {
            
        }

        public override void Implement(DollContext ctx)
        {
        }
    }
}