using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public interface IMaterialCraftAffect : ICraftAffect
    {
        public void Implement(DollContext ctx);
    }
}