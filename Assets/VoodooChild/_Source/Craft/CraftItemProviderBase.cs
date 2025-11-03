using System;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft
{
    public abstract class CraftItemProviderBase : ItemProvider
    {
        public static event Action<CraftItemProviderBase> OnClickEvent;

        protected void ClickTriggered()
        {
            OnClickEvent?.Invoke(this);
        }

        public abstract ICraftDollPart CreateCraftPart();
    }
}