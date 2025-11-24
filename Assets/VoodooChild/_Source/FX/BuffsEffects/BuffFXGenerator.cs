using System;
using UnityEngine;
using VoodooChild._Source.Craft;

namespace VoodooChild._Source.FX.BuffsEffects
{
    public class BuffFXGenerator : MonoBehaviour
    {
        [SerializeField] private BuffAffectOther prefab;

        private void OnEnable()
        {
            BuffEffectsMatrixImplement.OnBuffProvidersAffected += View;
        }

        private void OnDisable()
        {
            BuffEffectsMatrixImplement.OnBuffProvidersAffected -= View;
        }

        private void View(Vector3 start, Vector3 end)
        {
            var fx = Create();
            fx.Launch(start, end);
        }

        public BuffAffectOther Create() =>  Instantiate(prefab);
    }
}