using UnityEngine;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public abstract class BuffEffectCondition : ScriptableObject
    {
        public abstract bool IsFulfilled(DollContext ctx);
    }
}