using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft.CraftItems
{
    public abstract class AbstractCraftItem<T> : ScriptableObject where T : AffectScriptableObject
    {
        [field: SerializeField] public List<T> Affects;
        
        [field: SerializeField] public float HeatPoints { get; private set; }
    }
}