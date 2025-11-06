using UnityEngine;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public abstract class AffectScriptableObject : ScriptableObject, ICraftAffect
    {
        [field: SerializeField] public bool IsGlobalEffect { get; private set; } = false;
        public virtual void Affect(CraftBuff ctx) {}
        public virtual void Affect(DollContext ctx) {}
    }
}