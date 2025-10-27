using System;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.Orders;

namespace VoodooChild._Source.Craft
{
    public class Doll : ObjectProvider
    {
        private DollCraftModel _model;

        public float[] Coefficients
        {
            get
            {
                _model.ImplementMaterial();
                return _model.Coefficients;
            }
        }
        public event Action OnMateralAdded;
        public event Action OnBuffAdded;
        public event Action OnBuffRemoved;

        protected override void Awake()
        {
            base.Awake();
            _model = new DollCraftModel();
        }
        
        public void Add(CraftMaterial material)
        {
            OnMateralAdded?.Invoke();
            _model.Add(material);
        }

        public void Add(CraftBuff craftBuff)
        {
            _model.Add(craftBuff);
            OnBuffAdded?.Invoke();
        }

        public void Remove(BuffCraftSo craftSo)
        {
            _model.Remove(craftSo);
            OnBuffRemoved?.Invoke();
        }

        private void Dispose()
        {
            Deactivate();
            _model.Dispose();
        }

        private void OnEnable()
        {
            OrderResult.OnComplete += Dispose;
        }

        private void OnDisable()
        {
            OrderResult.OnComplete -= Dispose;
        }
    }
}