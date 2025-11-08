using System.Collections.Generic;
using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft
{
    public class CraftBuff : CraftDollPart<BuffCraftSo>
    {
        public int Priority { get; private set; }
        public bool IsAffected {get; set; }
        public CraftBuff(BuffCraftSo craftSo) : base(craftSo)
        {
            Priority = craftSo.Priority;
     
            foreach (var categoryPoints in craftSo.CategoriesPoints)
            {
                BaseCategoriesPoints.Add(categoryPoints.Category, categoryPoints.Points);
                CurrentCategoriesPoints.Add(categoryPoints.Category, categoryPoints.Points);
            }
        }

        public override void Accept(IDollCraftModelVisitor visitor) => visitor.Visit(this);
    }
}