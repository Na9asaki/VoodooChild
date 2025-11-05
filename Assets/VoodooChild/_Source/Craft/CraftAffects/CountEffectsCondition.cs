using System.Linq;
using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.CraftAffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Condition/Count", fileName = "Count")]
    public class CountEffectsCondition : BuffEffectCondition
    {
        [SerializeField] private BuffCategory category;
        [SerializeField] private int count;
        
        public override bool IsFulfilled(DollContext ctx)
        {
            int nCount = 0;
            foreach (var buff in ctx.Buffs)
            {
                if (buff.SourceSo.CategoriesPoints.Select(x => x.Category == category).Count() != 0)
                {
                    nCount++;
                }
            }

            return nCount >= count;
        }
    }
}