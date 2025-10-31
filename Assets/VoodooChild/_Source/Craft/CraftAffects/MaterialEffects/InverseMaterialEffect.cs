using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft.CraftAffects.MaterialEffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Category/Material/Inverse",  fileName = "Inverse")]
    public class InverseMaterialEffect : MaterialAffectScriptableObject
    {
        public override void Affect(DollContext ctx)
        {
            for (int i = 0; i < ctx.Coefficients.Length; i++)
            {
                ctx.Coefficients[i] *= -1;
            }
        }

        public override void Implement(DollContext ctx)
        {
        }
    }
}