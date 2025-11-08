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

        public static event Action<Vector3, Vector3> OnBuffProvidersAffected;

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
                        Debug.Log($"{craftSo} - {value.Source}");
                        foreach (var affect in effects)
                        {
                            affect.Affect(value);
                        }
                        if (!value.IsAffected)
                        {
                            var providerIn = _buffViewBinder.GetBy(buffsDict[(keyValue.Key as BuffCraftSo)!]);
                            var providerOut = _buffViewBinder.GetBy(value);
                            OnBuffProvidersAffected?.Invoke(providerIn.transform.position,
                                providerOut.transform.position);
                            value.IsAffected = true;
                        }
                    }
                }
            }
        }
    }
}