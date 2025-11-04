using System;
using UnityEngine;
using VoodooChild._Source.Craft.CraftItems;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public abstract class CraftDollPart<T> : ICraftDollPart where T : IAffectsContainer
    {
        public T SourceSo { get; private set; }

        public event Action<ICraftDollPart> OnPartAdded;
        public event Action<ICraftDollPart> OnPartRemoved;
        
        public IAffectsContainer Source => SourceSo;

        public void Activate(DollContext ctx)
        {
            foreach (var affect in SourceSo.GetAffects())
            {
                affect.Affect(ctx);
            }
            OnPartAdded?.Invoke(this);
        }

        public void Removed(DollContext context)
        {
            OnPartRemoved?.Invoke(this);
        }

        public abstract void Accept(IDollCraftModelVisitor visitor);

        protected CraftDollPart(T craftSo)
        {
            SourceSo = craftSo;
        }
    }
}