using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.CraftAffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Category/Buff/BaseSummanad",  fileName = "BaseSummanad")]
    public class BaseCategorySummanadAffect : BuffAffectScriptableObject
    {
        [SerializeField] private BuffCategory category;
        [SerializeField] private float value;

        public override void Affect(DollContext ctx)
        {
            if (condition.IsFulfilled(ctx))
                ctx.VectorResult.Set(category, ctx.VectorResult.Get(category) + value);
        }
    }
}