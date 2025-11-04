using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft.CraftAffects.BuffEffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Category/Buff/BlockBuff",  fileName = "BlockBuff")]
    public class BuffBlockEffect : BuffAffectScriptableObject
    {
        [SerializeField] private List<BuffCraftSo> blockedBuffs; 
        public override void Affect(CraftBuff ctx)
        {
            if (blockedBuffs.Contains(ctx.SourceSo))
            {
                ctx.Removed();
            }
        }
    }
}