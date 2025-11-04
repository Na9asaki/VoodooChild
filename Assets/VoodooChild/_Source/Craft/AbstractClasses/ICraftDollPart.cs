using System;
using VoodooChild._Source.Craft.CraftItems;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public interface ICraftDollPart
    {
        public event Action<ICraftDollPart> OnPartAdded;
        public event Action<ICraftDollPart> OnPartRemoved;
        public IAffectsContainer Source { get; }
        public void Activate(DollContext context);
        public void Removed(DollContext context);
        public void Accept(IDollCraftModelVisitor visitor);
    }
}