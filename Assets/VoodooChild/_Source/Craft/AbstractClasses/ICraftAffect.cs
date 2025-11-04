using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public interface ICraftAffect
    {
        public void Affect(CraftBuff ctx);
        public void Affect(DollContext ctx);
    }
}