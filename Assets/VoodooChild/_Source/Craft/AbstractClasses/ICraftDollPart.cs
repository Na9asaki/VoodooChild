using VoodooChild._Source.Craft.CraftItems;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public interface ICraftDollPart
    {
        public IAffectsContainer Source { get; }
        public void Activate(DollContext context);
        public void Accept(IDollCraftModelVisitor visitor);
    }
}