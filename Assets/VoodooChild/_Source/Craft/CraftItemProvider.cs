using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.CraftItems;
using VoodooChild._Source.GameUI;

namespace VoodooChild._Source.Craft
{
    public abstract class CraftItemProvider<T, C> : CraftItemProviderBase, IDescribableProvider where T : AbstractCraftItem<C> where C : AffectScriptableObject
    {
        [field: SerializeField] public T CraftItemSO { get; private set; }
        public IDescribable GetDescribable()
        {
            return CraftItemSO;
        }
    }
}