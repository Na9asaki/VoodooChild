using System;
using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.Craft.CraftStates
{
    public class CraftStateMachine : MonoBehaviour
    {
        [Serializable]
        public struct StateItemProviders
        {
            public List<ItemProvider> ItemProviders;
            public AbstractObjectProvider[] Trigger;
        }
        
        [SerializeField] private StateItemProviders[] _stateItemProviders;
        [SerializeField] private ObjectProvider ritualStand;
        [SerializeField] private ObjectProvider doll;
        
        private Workshop _workshop;
        
        private Dictionary<Type, CraftState> _states;
        public CraftState CurrentState { get; private set; }

        public void Awake()
        {
            _workshop = FindAnyObjectByType<Workshop>();
            _states = new Dictionary<Type, CraftState>()
            {
                [typeof(MaterialCraftState)] = new MaterialCraftState(this, _stateItemProviders[0].ItemProviders,
                    _stateItemProviders[0].Trigger, doll.transform),
                [typeof(BuffsCraftState)] = new BuffsCraftState(this, _stateItemProviders[1].ItemProviders,
                    _stateItemProviders[1].Trigger),
                [typeof(RitualCraftState)] = new RitualCraftState(this, _stateItemProviders[2].ItemProviders,
                    _stateItemProviders[2].Trigger,
                    ritualStand, doll)
            };
            _workshop.OnInteract += ActivateState;
            _workshop.OnCancel += Exit;
        }

        private void ResetMachine()
        {
            CurrentState?.Exit();
            CurrentState = null;
        }

        private void ActivateState()
        {
            CurrentState?.Enter();
        }

        private void Exit()
        {
            CurrentState?.Exit();
        }

        public void MoveTo<T>() where T : CraftState
        {
            CurrentState?.Exit();
            CurrentState = _states[typeof(T)];
        }

        private void OnEnable()
        {
            RitualStand.OnRitualCompleted += ResetMachine;
        }

        private void OnDisable()
        {
            RitualStand.OnRitualCompleted -= ResetMachine;
        }
    }
}