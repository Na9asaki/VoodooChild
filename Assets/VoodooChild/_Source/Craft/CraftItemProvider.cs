using UnityEngine;
using UnityEngine.Events;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft
{
    public abstract class CraftItemProvider<T, C> : CraftItemProviderBase where T : AbstractCraftItem<C> where C : AffectScriptableObject
    {
        [field: SerializeField] public T CraftItemSO { get; private set; }
        
        public UnityEvent onEntered;
        public UnityEvent onExited;
        
        public override void OnHoverEnter()
        {
            onEntered?.Invoke();
        }

        public override void OnHoverExit()
        {
            onExited?.Invoke();
        }
    }
}