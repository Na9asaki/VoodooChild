using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft.CraftItems
{
    public abstract class AbstractCraftItem : ScriptableObject
    {
        [field: SerializeField] public List<AffectScriptableObject> Affects { get; private set; }
        [field: SerializeField] public float HeatPoints { get; private set; }
    }
}