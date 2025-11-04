using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.CraftAffects.BuffEffects
{
    public class BuffBlockEffect : BuffAffectScriptableObject
    {
        [SerializeField] private List<BuffCraftSo> blockedBuffs; 
        public override void Affect(DollContext ctx)
        {
            foreach (var buff in ctx.Doll.Buffs)
            {
                BuffCraftSo craftSo = buff.SourceSo as BuffCraftSo;
                if (blockedBuffs.Contains(craftSo))
                {
                    ctx.Doll.Remove(craftSo, true);
                }
            }
        }
    }
}