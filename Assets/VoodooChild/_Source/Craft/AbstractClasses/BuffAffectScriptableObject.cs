using UnityEngine;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public abstract class BuffAffectScriptableObject : AffectScriptableObject, IBuffCraftAffect
    {
        [field: SerializeField] public bool IsGlobalEffect { get; private set; } = false;
        [field: SerializeField] protected BuffEffectCondition condition;
    }
}