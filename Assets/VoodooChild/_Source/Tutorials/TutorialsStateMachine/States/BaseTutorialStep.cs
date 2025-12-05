using System;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.Tutorials.TutorialStepData;

namespace VoodooChild._Source.Tutorials.TutorialsStateMachine.States
{
    [Serializable]
    public class BaseTutorialStep :  TutorialStep
    {
        public override void Setup(TutorialStateMachine machine, StepData stepData, AbstractObjectProvider target)
        {
            base.Setup(machine, stepData, target);
        }
    }
}