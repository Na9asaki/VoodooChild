using System;
using System.Collections.Generic;
using System.Linq;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft
{
    public class DollCraftModel : IDollCraftModelVisitor
    {
        private readonly float[] _coefficients = new float[Enum.GetValues(typeof(BuffCategory)).Length];
        
        private List<CraftBuff> _buffs = new List<CraftBuff>();
        public CraftMaterial Material { get; private set; }
        public DollContext _ctx { get; private set; }
        
        public IReadOnlyList<CraftBuff> Buffs => _buffs;

        public event Action<IAffectsContainer> OnBuffAdded;
        public event Action<IAffectsContainer> OnBuffRemoved;
        public event Action<IAffectsContainer> OnMaterialAdded;
        public event Action<IAffectsContainer> OnMaterialRemoved;
        
        public float[] Coefficients
        {
            get
            {
                var duplicate = new float[_coefficients.Length];
                _coefficients.CopyTo(duplicate, 0);
                return duplicate;
            }
        }

        public DollCraftModel()
        {
            _ctx = new DollContext();
            _ctx.VectorResult = new DollVectorResult();
            _ctx.Buffs = _buffs;
            _ctx.Doll = this;
        }
        public void Add(ICraftDollPart dollPart)
        {
            dollPart.Accept(this);
        }

        public void Remove(BuffCraftSo craftSo)
        {
            if (Material == null) return;
            var element = _buffs.FirstOrDefault(x => (BuffCraftSo)x.SourceSo == craftSo);
            _buffs.Remove(element);
            _ctx.Reset();
            foreach (var buff in _buffs)
            {
                buff.Activate(_ctx);
            }
            OnBuffRemoved?.Invoke(craftSo);
        }

        public void ImplementMaterial()
        {
            Material.Activate(_ctx);
        }
        
        public void Dispose()
        {
            _buffs.Clear();
            Material = null;
            _ctx.Buffs = null;
            _ctx.Reset();
        }

        public void Visit(CraftMaterial material)
        {
            if (Material != null)
            {
                Material.Remove(_ctx);
                OnMaterialRemoved?.Invoke(Material.SourceSo);
            }
            Material = material;
            Material.Implement(_ctx);
            OnMaterialAdded?.Invoke(material.SourceSo);
        }

        public void Visit(CraftBuff buff)
        {
            if (Material == null) return;
            _buffs.Add(buff);
            _ctx.Reset();
            _ctx.View();
            foreach (var bu in _buffs)
            {
                bu.Activate(_ctx);
                _ctx.View();
            }
            OnBuffAdded?.Invoke(buff.SourceSo);
        }
    }
}