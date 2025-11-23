using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VoodooChild._Source.Craft;

namespace VoodooChild._Source.FX.BuffsEffects
{
    public class BuffFXGenerator : MonoBehaviour
    {
        [SerializeField] private BuffAffectOther prefab;
        
        private Dictionary<(int, int), BuffAffectOther> _affects = new Dictionary<(int, int), BuffAffectOther>();

        private void OnEnable()
        {
            BuffEffectsMatrixImplement.OnBuffProvidersAffected += View;
            BuffEffectsMatrixImplement.OnBuffProvidersRemoved += Hide;
        }

        private void OnDisable()
        {
            BuffEffectsMatrixImplement.OnBuffProvidersAffected -= View;
            BuffEffectsMatrixImplement.OnBuffProvidersRemoved -= Hide;
        }

        private void View(Transform start, Transform end, int hashCode, int outHashCode)
        {
            if (_affects.ContainsKey((hashCode, outHashCode))) return;
            var fx = Create();
            _affects.Add((hashCode, outHashCode), fx);
            fx.Launch(start, end);
        }

        private void Hide(int hashCode)
        {
            var obj = _affects.Keys.Where(x => x.Item1 == hashCode ||  x.Item2 == hashCode).ToList();
            foreach (var hashCodes in obj)
            {
                Destroy(_affects[hashCodes].gameObject);
                _affects.Remove(hashCodes);
            }
        }

        public void Clear()
        {
            foreach (var keyValue in _affects)
            {
                Destroy(keyValue.Value.gameObject);
            }
            _affects.Clear();
        }

        public BuffAffectOther Create() =>  Instantiate(prefab);
    }
}