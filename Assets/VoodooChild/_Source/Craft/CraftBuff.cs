using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft
{
    public class CraftBuff : CraftDollPart<BuffCraftSo>
    {
        public int Priority { get; private set; }
        public CraftBuff(BuffCraftSo craftSo) : base(craftSo)
        {
            Priority = craftSo.Priority;
        }

        public override void Accept(IDollCraftModelVisitor visitor) => visitor.Visit(this);
    }
}