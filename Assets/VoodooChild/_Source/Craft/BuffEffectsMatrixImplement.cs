using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace VoodooChild._Source.Craft
{
    public class BuffEffectsMatrixImplement
    {
        private readonly BuffEffectsRegistry _registry;
        private readonly BuffViewBinder _buffViewBinder;

        public static event Action<Transform, Transform, int, int> OnBuffProvidersAffected;
        public static event Action<int> OnBuffProvidersRemoved;
        
        private HashSet<CraftBuff> _buffs = new HashSet<CraftBuff>();

        public BuffEffectsMatrixImplement(BuffEffectsRegistry registry,  BuffViewBinder buffViewBinder)
        {
            _registry = registry;
            _buffViewBinder = buffViewBinder;
        }

        public void Implement(LinkedList<CraftBuff> buffs)
        {
            var buffsDict = buffs.ToDictionary(x => x.SourceSo, x => x);
            
            foreach (var keyValue in _registry.Matrix)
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
                        var providerIn = _buffViewBinder.GetBy(buffsDict[(keyValue.Key as BuffCraftSo)!]);
                        var providerOut = _buffViewBinder.GetBy(value);
                        var outValue = buffsDict[(keyValue.Key as BuffCraftSo)!];
                        OnBuffProvidersAffected?.Invoke(providerIn.transform,
                            providerOut.transform, value.GetHashCode(), outValue.GetHashCode());
                        _buffs.Add(value);
                        _buffs.Add(outValue);
                        value.IsAffected = true;
                    }
                }
            }
            CleanupRemovedBuffs(buffs);
        }

        private void CleanupRemovedBuffs(LinkedList<CraftBuff> buffs)
        {
            var buffsSet = buffs.ToHashSet();
            var removedNeeded = _buffs.Where(x => !buffsSet.Contains(x)).ToList();
            foreach (var removed in removedNeeded)
            {
                OnBuffProvidersRemoved?.Invoke(removed.GetHashCode());
                _buffs.Remove(removed);
            }
        }
    }
}