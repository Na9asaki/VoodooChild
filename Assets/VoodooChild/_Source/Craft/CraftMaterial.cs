using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.CraftItems;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft
{
    public class CraftMaterial : CraftDollPart<MaterialCraftSo>
    {
        public void Implement(DollContext ctx)
        {
            var sourceMat = SourceSo;
            if (sourceMat == null) return;
            foreach (var affect in sourceMat.Affects)
            {
                affect.Implement(ctx);
            }
        }

        public void Remove(DollContext ctx)
        {
            var sourceMat = SourceSo;
            if (sourceMat == null) return;
        }
        public CraftMaterial(MaterialCraftSo craftSo) : base(craftSo)
        {
        }
        public override void Accept(IDollCraftModelVisitor visitor) => visitor.Visit(this);
    }
}