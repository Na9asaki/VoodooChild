using System;
using System.Collections.Generic;
using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source.Craft.CraftStates
{
    public abstract class CraftState
    {
        private List<ItemProvider> providers;
        protected AbstractObjectProvider _trigger;
        
        public event Action OnEntered;
        public event Action OnExited;
        public event Action<CraftState> OnCompleted;

        public CraftState(List<ItemProvider> providers, AbstractObjectProvider tigger)
        {
            this.providers = providers;
            _trigger = tigger;
            _trigger.OnInteract += Enter;
        }

        public void Complete()
        {
            OnCompleted?.Invoke(this);
        }

        public virtual void Enter()
        {
            foreach (var provider in providers)
            {
                provider.Activate();
            }
            OnEntered?.Invoke();
        }

        public virtual void Exit()
        {
            foreach (var provider in providers)
            {
                provider.Deactivate();
            }
            OnExited?.Invoke();
        }
    }
}