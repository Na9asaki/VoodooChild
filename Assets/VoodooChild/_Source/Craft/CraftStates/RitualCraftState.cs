using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.ItemView;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.Craft.CraftStates
{
    public class RitualCraftState : CraftState
    {
        private ObjectProvider _ritualStand;
        private ObjectProvider _doll;
        private ObjectProvider _workshop;
        private CameraHand _cameraHand;

        public RitualCraftState(CraftStateMachine machine, List<ItemProvider> providers, AbstractObjectProvider trigger,
            ObjectProvider ritualStand, ObjectProvider doll) : base(machine, providers, trigger)
        {
            _ritualStand = ritualStand;
            _doll = doll;
            _workshop = Object.FindAnyObjectByType<Workshop>();
            _cameraHand = Object.FindAnyObjectByType<CameraHand>();
        }

        public override void Enter()
        {
            _machine.MoveTo<RitualCraftState>();
            _ritualStand.Activate();
            _cameraHand.PickUp(_doll.transform);
            // move doll to player's hand
            base.Enter();
        }

        public override void Exit()
        {
            _workshop.Deactivate();
            _ritualStand.Deactivate();
            base.Exit();
        }
    }
}