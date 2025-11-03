using UnityEngine;
using VoodooChild._Source.Craft.CraftItems;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public abstract class CraftDollPart<T> : ICraftDollPart where T : IAffectsContainer
    {
        public T SourceSo { get; private set; }

        public IAffectsContainer Source => SourceSo;

        public void Activate(DollContext ctx)
        {
            Debug.Log("Activating");
            foreach (var affect in SourceSo.GetAffects())
            {
                affect.Affect(ctx);
            }
        }

        public abstract void Accept(IDollCraftModelVisitor visitor);

        protected CraftDollPart(T craftSo)
        {
            SourceSo = craftSo;
        }
    }
}