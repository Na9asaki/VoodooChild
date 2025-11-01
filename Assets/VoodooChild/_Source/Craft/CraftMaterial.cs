using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft
{
    public class CraftMaterial : CraftDollPart
    {
        public void Implement(DollContext ctx)
        {
            var sourceMat = Source as MaterialCraftSo;
            if (sourceMat == null) return;
            foreach (var affect in sourceMat.Affects)
            {
                affect.Implement(ctx);
            }
        }

        public void Remove(DollContext ctx)
        {
            var sourceMat = Source as MaterialCraftSo;
            if (sourceMat == null) return;
            foreach (var affect in sourceMat.Affects)
            {
                affect.Cancel(ctx);
            }
        }
        public CraftMaterial(IAffectsContainer craftSo) : base(craftSo)
        {
        }
    }
}