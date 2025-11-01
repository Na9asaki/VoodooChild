using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft.CraftAffects.MaterialEffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Category/Material/HeatDefence",  fileName = "HeatDefence")]
    public class HeatDefenceMaterialEffect : MaterialAffectScriptableObject
    {
        [SerializeField] private float downGradeMultiplier;
        [SerializeField] private float coldPoints;
        public override void Affect(DollContext ctx)
        {
            for (int i = 0; i < ctx.VectorResult.CurrentVector.Length; i++)
            {
                ctx.VectorResult.Set(i, ctx.VectorResult.Get(i) * downGradeMultiplier);
            }

            ctx.HeatPoints -= coldPoints;
        }

        public override void Cancel(DollContext ctx)
        {
            
        }

        public override void Implement(DollContext ctx)
        {
        }
    }
}