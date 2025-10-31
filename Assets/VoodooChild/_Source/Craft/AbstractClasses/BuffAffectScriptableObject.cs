namespace VoodooChild._Source.Craft.AbstractClasses
{
    public abstract class BuffAffectScriptableObject : AffectScriptableObject, IBuffCraftAffect
    {
        public abstract void Cancel(DollContext ctx);
    }
}