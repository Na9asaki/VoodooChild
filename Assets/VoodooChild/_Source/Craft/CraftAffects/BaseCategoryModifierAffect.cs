using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.CraftAffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Category/Buff/BaseModifier",  fileName = "BaseModifier")]
    public class BaseCategoryModifierAffect : BuffAffectScriptableObject
    {
        [SerializeField] private float baseModifier;
        [SerializeField] private BuffCategory category;
        public override void Affect(DollContext ctx)
        {
            Debug.Log($"Modifier: {baseModifier}");
            ctx.VectorResult.Set(category, ctx.VectorResult.Get(category) + baseModifier);
        }
    }
}