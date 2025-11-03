using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft.Dolls
{
    public class DollCraftModel : IDollCraftModelVisitor
    {
        private LinkedList<CraftBuff> _buffs = new LinkedList<CraftBuff>();
        public CraftMaterial Material { get; private set; }
        public DollContext _ctx { get; private set; }
        
        public IReadOnlyCollection<CraftBuff> Buffs => _buffs;

        public event Action<IAffectsContainer> OnBuffAdded;
        public event Action<IAffectsContainer> OnBuffRemoved;
        public event Action<IAffectsContainer> OnMaterialAdded;
        public event Action<IAffectsContainer> OnMaterialRemoved;
        
        public float[] Coefficients => _ctx.VectorResult.ToArray();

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
            Debug.Log("Removing");
            var element = _buffs.FirstOrDefault(x => x.SourceSo == craftSo);
            _buffs.Remove(element);
            _ctx.Reset();
            foreach (var buff in _buffs)
            {
                buff.Activate(_ctx);
            }
#if UNITY_EDITOR
            _ctx.View();
#endif
            OnBuffRemoved?.Invoke(craftSo);
        }

        public void ImplementMaterial()
        {
            Material.Activate(_ctx);
        }
        
        public void Dispose()
        {
            _buffs.Clear();
            _ctx.Dispose();
            Material = null;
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
            if (_buffs.FirstOrDefault(x => x.SourceSo == buff.SourceSo) != null) return;
            var first = _buffs.First;
            while (first != null && first.Value.Priority > buff.Priority)
            {
                first = first.Next;
            }
            if (first != null)
            {
                _buffs.AddBefore(first, buff);
            }
            else
            {
                _buffs.AddLast(buff);
            }
            _ctx.Reset();
            Debug.Log("Count " + _buffs.Count);
            foreach (var bu in _buffs)
            {
                Debug.Log(bu.SourceSo);
                bu.Activate(_ctx);
            }
#if UNITY_EDITOR
            _ctx.View();
#endif
            OnBuffAdded?.Invoke(buff.SourceSo);
        }
    }
}