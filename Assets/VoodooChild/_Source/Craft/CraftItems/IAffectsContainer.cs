using System.Collections.Generic;
using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft.CraftItems
{
    public interface IAffectsContainer
    {
        public List<AffectScriptableObject> GetAffects();
    }
}