using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public abstract class CraftDollPart<T> : ICraftDollPart where T : IAffectsContainer
    {
        public T SourceSo { get; private set; }

        public IAffectsContainer Source => SourceSo;

        public bool IsActive { get; private set; }

        public void Activate(DollContext ctx)
        {
            if (IsActive) return;
            IsActive = true;
            foreach (var affect in SourceSo.GetAffects())
            {
                affect.Affect(ctx);
            }
        }

        public void Deactivate(DollContext ctx)
        {
            if (!IsActive) return;
            IsActive = false;
            foreach (var affect in SourceSo.GetAffects())
            {
                affect.Cancel(ctx);
            }
        }

        public abstract void Accept(IDollCraftModelVisitor visitor);

        protected CraftDollPart(T craftSo)
        {
            SourceSo = craftSo;
        }
    }
}