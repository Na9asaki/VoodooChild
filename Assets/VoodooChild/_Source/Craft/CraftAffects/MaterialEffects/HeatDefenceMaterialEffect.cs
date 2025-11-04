using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.CraftAffects.MaterialEffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Category/Material/HeatDefence",  fileName = "HeatDefence")]
    public class HeatDefenceMaterialEffect : MaterialAffectScriptableObject
    {
        [SerializeField] private float downGradeMultiplier;
        [SerializeField] private float coldPoints;
        public override void Affect(CraftBuff ctx)
        {
        }

        public override void Implement(DollContext ctx)
        {
        }
    }
}