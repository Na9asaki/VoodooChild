using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public abstract class CraftDollPart
    {
        public IAffectsContainer Source { get; private set; }
        public bool IsActive { get; private set; }

        public void Activate(DollContext ctx)
        {
            //if (IsActive) return;
            IsActive = true;
            foreach (var affect in Source.GetAffects())
            {
                affect.Affect(ctx);
            }
        }

        public void Deactivate(DollContext ctx)
        {
            if (!IsActive) return;
            IsActive = false;
            foreach (var affect in Source.GetAffects())
            {
                affect.Cancel(ctx);
            }
        }
        
        public CraftDollPart(IAffectsContainer craftSo)
        {
            Source = craftSo;
        }
    }
}