using System;
using System.Collections.Generic;
using System.Linq;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft
{
    public class DollCraftModel
    {
        private readonly float[] _coefficients = new float[Enum.GetValues(typeof(BuffCategory)).Length];
        
        private List<CraftBuff> _buffs = new List<CraftBuff>();
        public CraftMaterial Material { get; private set; }
        private readonly DollContext _ctx;
        
        public IReadOnlyList<CraftBuff> Buffs => _buffs;

        public event Action<AbstractCraftItem<BuffAffectScriptableObject>> OnBuffAdded;
        public event Action<AbstractCraftItem<BuffAffectScriptableObject>> OnBuffRemoved;
        public event Action<AbstractCraftItem<MaterialAffectScriptableObject>> OnMaterialAdded;
        public event Action<AbstractCraftItem<MaterialAffectScriptableObject>> OnMaterialRemoved;
        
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
            _ctx.Coefficients = _coefficients;
            _ctx.Buffs = _buffs;
        }
        
        public void Add(CraftMaterial material)
        {
            if (Material != null)
            {
                OnMaterialRemoved?.Invoke(Material.Source);
            }
            Material = material;
            OnMaterialAdded?.Invoke(material.Source);
        }

        public void Add(CraftBuff craftBuff)
        {
            if (Material == null) return;
            _buffs.Add(craftBuff);
            foreach (var affect in craftBuff.Source.Affects)
            {
                affect.Affect(_ctx);
            }
            OnBuffAdded?.Invoke(craftBuff.Source);
        }

        public void Remove(BuffCraftSo craftSo)
        {
            if (Material == null) return;
            var element = _buffs.FirstOrDefault(x => x.Source == craftSo);
            foreach (var affect in element.Source.Affects)
            {
                affect.Cancel(_ctx);
            }
            _buffs.Remove(element);
            OnBuffRemoved?.Invoke(craftSo);
        }

        public void ImplementMaterial()
        {
            foreach (var affect in Material.Source.Affects)
            {
                affect.Implement(_ctx);
            }
        }
        
        public void Dispose()
        {
            _buffs.Clear();
            Material = null;
            _ctx.Buffs = null;
            _ctx.Coefficients = new float[Enum.GetValues(typeof(BuffCategory)).Length];
        }

    }
}