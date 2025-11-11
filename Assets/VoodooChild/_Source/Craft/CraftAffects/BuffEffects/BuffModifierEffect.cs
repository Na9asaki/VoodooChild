using System.Collections.Generic;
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
            var newValues = new Dictionary<BuffCategory, float>();
            foreach (var pair in ctx.CurrentCategoriesPoints)
                newValues[pair.Key] = pair.Value * modifier;

            ctx.CurrentCategoriesPoints = newValues;
        }
    }
}