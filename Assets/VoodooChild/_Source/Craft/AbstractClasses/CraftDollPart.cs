using System;
using System.Collections.Generic;
using VoodooChild._Source.Craft.CraftItems;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.AbstractClasses
{
    public abstract class CraftDollPart<T> : ICraftDollPart where T : IAffectsContainer
    {
        public T SourceSo { get; private set; }
        
        protected Dictionary<BuffCategory, float> BaseCategoriesPoints { get; set; }
        public Dictionary<BuffCategory, float> CurrentCategoriesPoints { get; set; }

        public event Action<ICraftDollPart> OnPartAdded;
        public event Action<ICraftDollPart> OnPartRemoved;
        
        public IAffectsContainer Source => SourceSo;

        private bool _isActive = true;

        protected CraftDollPart(T craftSo)
        {
            SourceSo = craftSo;     
            BaseCategoriesPoints = new Dictionary<BuffCategory, float>();
            CurrentCategoriesPoints = new Dictionary<BuffCategory, float>();
        }

        public void Activate(DollContext ctx)
        {
            if (!_isActive) return;
            _isActive = false;
            foreach (var key in CurrentCategoriesPoints.Keys)
            {
                ctx.VectorResult.Set(key, ctx.VectorResult.Get(key) + CurrentCategoriesPoints[key]);
            }
            OnPartAdded?.Invoke(this);
        }

        public void ApplyEffects(DollContext ctx)
        {
            var effects = Source.GetAffects();
            foreach (var effect in effects)
            {
                if (effect.IsGlobalEffect)
                    effect.Affect(ctx);
            }
        }
        
        public void Reset()
        {
            _isActive = true;
            foreach (var key in BaseCategoriesPoints.Keys)
            {
                CurrentCategoriesPoints[key] = BaseCategoriesPoints[key];
            }
        }

        public void Removed()
        {
            _isActive = false;
            OnPartRemoved?.Invoke(this);
        }

        public abstract void Accept(IDollCraftModelVisitor visitor);
    }
}