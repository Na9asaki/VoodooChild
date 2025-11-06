using UnityEngine;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public abstract class BuffAffectScriptableObject : AffectScriptableObject, IBuffCraftAffect
    {
        [field: SerializeField] protected BuffEffectCondition condition;
    }
}