using System;
using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source.Craft
{
    public abstract class CraftItemProviderBase : ItemProvider
    {
        public static event Action<CraftItemProviderBase> OnClickEvent;

        protected void ClickTriggered()
        {
            OnClickEvent?.Invoke(this);
        }
    }
}