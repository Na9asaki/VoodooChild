using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public abstract class MaterialAffectScriptableObject : AffectScriptableObject, IMaterialCraftAffect
    {
        public abstract void Implement(DollContext ctx);
    }
}