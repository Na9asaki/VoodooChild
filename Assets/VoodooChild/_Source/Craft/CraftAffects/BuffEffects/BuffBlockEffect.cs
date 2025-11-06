using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft.CraftAffects.BuffEffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Category/Buff/BlockBuff",  fileName = "BlockBuff")]
    public class BuffBlockEffect : BuffAffectScriptableObject
    {
        public override void Affect(CraftBuff ctx)
        {
            ctx.Removed();
        }
    }
}