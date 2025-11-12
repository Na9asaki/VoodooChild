using System.Collections.Generic;
using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source.Craft.CraftStates
{
    public class BuffsCraftState : CraftState
    {
        
        public BuffsCraftState(CraftStateMachine machine, List<ItemProvider> providers, AbstractObjectProvider[] trigger)
            : base(machine, providers, trigger)
        {
        }

        public override void Enter()
        {
            _machine.MoveTo<BuffsCraftState>();
            base.Enter();
        }

        public override void Exit()
        {
            base.Exit();
        }
    }
}