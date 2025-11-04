using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.CraftAffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Category/Buff/BaseModifier",  fileName = "BaseModifier")]
    public class BaseCategoryModifierAffect : BuffAffectScriptableObject
    {
        public override void Affect(CraftBuff ctx)
        {
        }
    }
}