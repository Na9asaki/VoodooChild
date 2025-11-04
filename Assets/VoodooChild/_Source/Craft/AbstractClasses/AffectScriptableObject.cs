using UnityEngine;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public abstract class AffectScriptableObject : ScriptableObject, ICraftAffect
    {
        public virtual void Affect(CraftBuff ctx) {}
        public virtual void Affect(DollContext ctx) {}
    }
}