using System.Collections.Generic;
using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source.Craft.CraftStates
{
    public class RitualCraftState : CraftState
    {
        private ObjectProvider _ritualStand;
        private ObjectProvider _doll;

        public RitualCraftState(List<ItemProvider> providers, AbstractObjectProvider trigger,
            ObjectProvider ritualStand, ObjectProvider doll) : base(providers, trigger)
        {
            _ritualStand = ritualStand;
            _doll = doll;
        }

        public override void Enter()
        {
            _ritualStand.Activate();
            // move doll to player's hand
            base.Enter();
        }

        public override void Exit()
        {
            _ritualStand.Deactivate();
            base.Exit();
        }
    }
}