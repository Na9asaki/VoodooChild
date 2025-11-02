using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source.Craft.CraftStates
{
    public class MaterialCraftState : CraftState
    {
        private Transform _dollPlaced;
        private Transform _doll;
        
        private Vector3 _dollPosition;
        private Quaternion _dollRotation;
        
        public MaterialCraftState(CraftStateMachine machine, List<ItemProvider> providers, AbstractObjectProvider[] trigger, Transform doll)
            : base(machine, providers,  trigger)
        {
            _dollPlaced = doll.parent;
            _doll = doll;
            _dollPosition = doll.localPosition;
            _dollRotation = doll.localRotation;
        }

        public override void Enter()
        {
            if (_machine.CurrentState != null) return;
            _machine.MoveTo<MaterialCraftState>();
            base.Enter();
            _doll.SetParent(_dollPlaced);
            _doll.localPosition = _dollPosition;
            _doll.localRotation = _dollRotation;
        }
    }
}