using System.Linq;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.CraftItems;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft
{
    public class CraftMaterial : CraftDollPart<MaterialCraftSo>
    {
        public CraftMaterial(MaterialCraftSo craftSo) : base(craftSo)
        {
            foreach (var categoryPoints in craftSo.CategoriesPoints)
            {
                BaseCategoriesPoints.Add(categoryPoints.Category, categoryPoints.Points);
                CurrentCategoriesPoints.Add(categoryPoints.Category, categoryPoints.Points);
            }
        }
        public void Implement(DollContext ctx)
        {
            var sourceMat = SourceSo;
            if (sourceMat == null) return;
            float[] values = ctx.VectorResult.CurrentVector.Select(x => x.Value).ToArray();
            ctx.VectorResult.MakeSnapshot(values);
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
        public override void Accept(IDollCraftModelVisitor visitor) => visitor.Visit(this);
    }
}