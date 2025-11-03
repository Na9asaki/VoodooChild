namespace VoodooChild._Source.Craft.AbstractClasses
{
    public interface IDollCraftModelVisitor
    {
        void Visit(CraftMaterial material);
        void Visit(CraftBuff buff);
    }
}