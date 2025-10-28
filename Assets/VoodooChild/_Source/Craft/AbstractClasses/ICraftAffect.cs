namespace VoodooChild._Source.Craft.AbstractClasses
{
    public interface ICraftAffect
    {
        public void Affect(DollContext ctx);
        public void Cancel(DollContext ctx);
    }
}