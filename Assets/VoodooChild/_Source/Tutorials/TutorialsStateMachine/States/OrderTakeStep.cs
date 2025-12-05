using System;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.Orders;
using VoodooChild._Source.Tutorials.TutorialStepData;
using Object = UnityEngine.Object;

namespace VoodooChild._Source.Tutorials.TutorialsStateMachine.States
{
    [Serializable]
    public class OrderTakeStep : TutorialStep
    {
        public override void Setup(TutorialStateMachine machine, StepData stepData, AbstractObjectProvider target)
        {
            target = Object.FindAnyObjectByType<OrderProvider>();
            base.Setup(machine, stepData, target);
        }
    }
}