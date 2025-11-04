using System.Collections.Generic;
using UnityEngine;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public abstract class AffectScriptableObject : ScriptableObject, ICraftAffect
    {
        public abstract void Affect(CraftBuff ctx);
    }
}