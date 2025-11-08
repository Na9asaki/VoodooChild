using UnityEngine;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public abstract class BuffAndBuffEffectsCondition : BuffEffectCondition
    {
        [SerializeField] protected BuffCategory first;
        [SerializeField] protected BuffCategory second;
    }
}