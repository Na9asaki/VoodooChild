using System.Collections.Generic;
using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source.Craft.CraftStates
{
    public class BuffsCraftState : CraftState
    {
        public BuffsCraftState(List<ItemProvider> providers, AbstractObjectProvider trigger) : base(providers, trigger)
        {
        }
    }
}