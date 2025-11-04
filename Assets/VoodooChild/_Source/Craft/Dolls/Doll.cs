using System;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Orders;

namespace VoodooChild._Source.Craft.Dolls
{
    public class Doll : ObjectProvider
    {
        [SerializeField] private BuffEffectsRegistry buffEffectsRegistry;
        
        private DollCraftModel _model;
        private DollOverheatSystem _overheatSystem;

        public float[] Coefficients
        {
            get
            {
                return _model.Coefficients;
            }
        }
        public DollCraftModel Model => _model;
        
        public event Action OnMateralAdded;
        public event Action OnBuffAdded;
        public event Action OnBuffRemoved;

        protected override void Awake()
        {
            base.Awake();
            _model = new DollCraftModel(buffEffectsRegistry);
            _overheatSystem = new DollOverheatSystem(_model, 0, 100);
        }
        
        public void Add(ICraftDollPart dollPart)
        {
            _model.Add(dollPart);
            OnMateralAdded?.Invoke();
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

        public void Implement()
        {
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