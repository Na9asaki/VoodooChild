using System;
using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source.Craft.CraftStates
{
    public class CraftStateMachine : MonoBehaviour
    {
        [Serializable]
        public struct StateItemProviders
        {
            public List<ItemProvider> ItemProviders;
            public AbstractObjectProvider Trigger;
        }
        
        [SerializeField] private StateItemProviders[] _stateItemProviders;
        [SerializeField] private ObjectProvider ritualStand;
        [SerializeField] private ObjectProvider doll;
        
        private CraftState[] _states;
        
        private int  _currentStateIndex;
        private CraftState _currentState;

        public void Awake()
        {
            _states = new CraftState[_stateItemProviders.Length];
            _states[0] = new MaterialCraftState(_stateItemProviders[0].ItemProviders, _stateItemProviders[0].Trigger);
            _states[1] = new BuffsCraftState(_stateItemProviders[1].ItemProviders, _stateItemProviders[1].Trigger);
            _states[2] = new RitualCraftState(_stateItemProviders[2].ItemProviders, _stateItemProviders[2].Trigger,
                ritualStand, doll);
            foreach (var state in _states)
            {
                state.OnEntered += MoveNext;
            }
        }

        private void MoveNext()
        {
            _currentState?.Exit();
            _currentStateIndex = (_currentStateIndex + 1) % _states.Length;
            _currentState = _states[_currentStateIndex];
        }
    }
}