using UnityEngine;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public abstract class AffectScriptableObject : ScriptableObject, ICraftAffect
    {
        public abstract void Affect(DollContext ctx);
        public abstract void Cancel(DollContext ctx);
    }
}