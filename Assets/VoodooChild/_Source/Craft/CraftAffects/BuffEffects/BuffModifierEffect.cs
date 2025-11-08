using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft.CraftAffects.BuffEffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Category/Buff/ModifyBuff",  fileName = "BuffModifier")]
    public class BuffModifierEffect : BuffAffectScriptableObject
    {
        [SerializeField] private float modifier;
        public override void Affect(CraftBuff ctx)
        {
            foreach (var key in ctx.CurrentCategoriesPoints.Keys)
            {
                ctx.CurrentCategoriesPoints[key] *= modifier;
            }
        }
    }
}