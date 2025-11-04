using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.CraftAffects.MaterialEffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Category/Material/DoubleMultiplierFirstTwo",  fileName = "DoubleMultiplierFirstTwo")]
    public class MultiplierFirstTwoMaterialEffect : MaterialAffectScriptableObject
    {
        [SerializeField] private float multiplier;
        public override void Affect(CraftBuff ctx)
        {
        }

        public override void Implement(DollContext ctx)
        {
        }
    }
}