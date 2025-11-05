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
        private readonly BuffEffectsRegistry _buffEffectsRegistry; 
        private LinkedList<CraftBuff> _buffs = new LinkedList<CraftBuff>();
        public CraftMaterial Material { get; private set; }
        public DollContext _ctx { get; private set; }
        
        public IReadOnlyCollection<CraftBuff> Buffs => _buffs;

        public event Action<IAffectsContainer> OnBuffAdded;
        public event Action<IAffectsContainer> OnBuffRemoved;
        public event Action<IAffectsContainer> OnMaterialAdded;
        public event Action<IAffectsContainer> OnMaterialRemoved;
        
        public float[] Coefficients => _ctx.VectorResult.ToArray();

        public DollCraftModel(BuffEffectsRegistry buffEffectsRegistry)
        {
            _buffEffectsRegistry = buffEffectsRegistry;
            _ctx = new DollContext();
            _ctx.VectorResult = new DollVectorResult();
            _ctx.Buffs = _buffs;
            _ctx.Doll = this;
        }

        private void AddOfPriority(CraftBuff buff)
        {
            var first = _buffs.First;
            while (first != null && first.Value.Priority < buff.Priority)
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
        }

        private void Recalculate()
        {
            _ctx.Reset();
            foreach (var buff in _buffs)
            {
                buff.Reset();
            }

            var buffsDict = _buffs.ToDictionary(x => x.SourceSo, x => x);
            
            foreach (var keyValue in _buffEffectsRegistry.Matrix)
            {
                if (!buffsDict.ContainsKey((keyValue.Key as BuffCraftSo)!))
                    continue;
                var effects = keyValue.Key.GetAffects();
                foreach (var craftSo in keyValue.Value)
                {
                    if (buffsDict.TryGetValue(craftSo, out var value))
                    {
                        foreach (var affect in effects)
                        {
                            affect.Affect(value);
                        }
                    }
                }
            }
            
            foreach (var buff in _buffs)
            {
                buff.Activate(_ctx);
            }
            foreach (var buff in _buffs)
            {
                buff.ApplyEffects(_ctx);
            }
            Material.Implement(_ctx);
            _ctx.View();
        }
        
        public void Add(ICraftDollPart dollPart)
        {
            dollPart.Accept(this);
        }

        public void Remove(BuffCraftSo craftSo, bool temporary = false)
        {
            if (Material == null) return;
            var element = _buffs.FirstOrDefault(x => x.SourceSo == craftSo);
            _buffs.Remove(element);
            Recalculate();
            OnBuffRemoved?.Invoke(craftSo);
#if UNITY_EDITOR
            _ctx.View();
#endif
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
            OnMaterialAdded?.Invoke(material.SourceSo);
        }

        public void Visit(CraftBuff buff)
        {
            if (Material == null) return;
            if (_buffs.FirstOrDefault(x => x.SourceSo == buff.SourceSo) != null) return;
            AddOfPriority(buff);
            Recalculate();
#if UNITY_EDITOR
            _ctx.View();
#endif
            OnBuffAdded?.Invoke(buff.SourceSo);
        }
    }
}