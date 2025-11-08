using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.FX.Doll;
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
        private RagdollView _ragdoll;
        
        public RitualCraftState(CraftStateMachine machine, List<ItemProvider> providers, AbstractObjectProvider[] trigger,
            ObjectProvider ritualStand, ObjectProvider doll) : base(machine, providers, trigger)
        {
            _ritualStand = ritualStand;
            _doll = doll;
            _ragdoll = _doll.GetComponent<RagdollView>();
            _workshop = Object.FindAnyObjectByType<Workshop>();
            _cameraHand = Object.FindAnyObjectByType<CameraHand>();
        }

        public override void Enter()
        {
            foreach (var provider in providers)
            {
                provider.Deactivate();
            }
            
            _machine.MoveTo<RitualCraftState>();
            _ritualStand.Activate();
            _cameraHand.PickUp(_doll.transform);
            _ragdoll.SetActive(true);
        }

        public override void Exit()
        {
            _workshop.Deactivate();
            base.Exit();
        }
    }
}