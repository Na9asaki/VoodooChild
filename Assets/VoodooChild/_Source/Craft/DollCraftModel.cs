using System;
using System.Collections.Generic;
using System.Linq;

namespace VoodooChild._Source.Craft
{
    public class DollCraftModel
    {
        private float[] _coefficients = new float[Enum.GetValues(typeof(BuffCategory)).Length];
        
        private List<CraftBuff> _buffs = new List<CraftBuff>();
        public CraftMaterial Material { get; private set; }
        private DollContext _ctx;
        
        public IReadOnlyList<CraftBuff> Buffs => _buffs;
        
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
            Material = material;
        }

        public void Add(CraftBuff craftBuff)
        {
            if (Material == null) return;
            _buffs.Add(craftBuff);
            foreach (var affect in craftBuff.Source.Affects)
            {
                affect.Affect(_ctx);
            }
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
        }

        public void ImplementMaterial()
        {
            foreach (var affect in Material.Source.Affects)
            {
                affect.Cancel(_ctx);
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