using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.Craft.Dolls;
using VoodooChild._Source.Craft.View;
using VoodooChild._Source.FX.BuffsEffects;
using VoodooChild._Source.FX.Doll;
using VoodooChild._Source.ItemView;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.Craft.CraftStates
{
    public class RitualCraftState : CraftState
    {
        private readonly ObjectProvider _ritualStand;
        private readonly ObjectProvider _doll;
        private readonly ObjectProvider _workshop;
        private readonly CameraHand _cameraHand;
        private readonly RagdollView _ragdoll;
        private readonly BuffSelectionEntryView  _view;
        private readonly BuffFXGenerator _generator;
        
        public RitualCraftState(CraftStateMachine machine, List<ItemProvider> providers, AbstractObjectProvider[] trigger,
            ObjectProvider ritualStand, ObjectProvider doll) : base(machine, providers, trigger)
        {
            _ritualStand = ritualStand;
            _doll = doll;
            _ragdoll = _doll.GetComponent<RagdollView>();
            _workshop = Object.FindAnyObjectByType<Workshop>();
            _cameraHand = Object.FindAnyObjectByType<CameraHand>();
            _generator = Object.FindAnyObjectByType<BuffFXGenerator>();
            _view = Object.FindAnyObjectByType<BuffSelectionEntryView>();
        }

        public override void Enter()
        {
            foreach (var provider in providers)
            {
                provider.Deactivate();
            }
            _generator.Clear();
            _workshop.Deactivate();
            _view.Hide();
            _machine.MoveTo<RitualCraftState>();
            _ritualStand.Activate();
            _cameraHand.PickUp(_doll.transform);
            _ragdoll.SetActive(true);
            _doll.SetOverlay();
            _doll.GetComponent<DollView>().SetOverlay();
        }
    }
}