using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft.CraftItems
{
    public abstract class AbstractCraftItem<T> : ScriptableObject, IAffectsContainer where T : AffectScriptableObject
    {
        [field: SerializeField] public List<T> Affects;
        
        [field: SerializeField] public float HeatPoints { get; private set; }
        public List<AffectScriptableObject> GetAffects()
        {
            return Affects.Select(x => x as AffectScriptableObject).ToList();
        }
    }
}