using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.GameUI;

namespace VoodooChild._Source.Craft.CraftItems
{
    public abstract class AbstractCraftItem<T> : ScriptableObject, IDescribable, IAffectsContainer where T : AffectScriptableObject
    {
        [Serializable]
        public struct CategoryPoints
        {
            public float Points;
            public BuffCategory Category;
        }
        
        [field: SerializeField] public List<T> Affects;
        [field: SerializeField] public float HeatPoints { get; private set; }
        [field: SerializeField] public CategoryPoints[] CategoriesPoints { get; private set; }
        public List<AffectScriptableObject> GetAffects()
        {
            return Affects.Select(x => x as AffectScriptableObject).ToList();
        }

        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public string Description { get; private set; }
        public BuffCategory[] Categories => CategoriesPoints.Select(x => x.Category).ToArray();
        public float[] Points => CategoriesPoints.Select(x => x.Points).ToArray();
    }
}