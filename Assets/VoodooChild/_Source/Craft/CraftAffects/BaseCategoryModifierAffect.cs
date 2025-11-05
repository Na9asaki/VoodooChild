using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.CraftAffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Category/Buff/BaseModifier",  fileName = "BaseModifier")]
    public class BaseCategoryModifierAffect : BuffAffectScriptableObject
    {
        [SerializeField] private BuffCategory category;
        [SerializeField] private float modifier;
        
        public override void Affect(DollContext ctx)
        {
            if (condition.IsFulfilled(ctx)) 
                ctx.VectorResult.Set(category, ctx.VectorResult.Get(category) * modifier);
        }
    }
}