using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public interface ICraftDollPart
    {
        public IAffectsContainer Source { get; }
        public bool IsActive { get; }
        public void Activate(DollContext context);
        public void Deactivate(DollContext context);
        public void Accept(IDollCraftModelVisitor visitor);
    }
}