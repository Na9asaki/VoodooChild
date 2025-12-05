using System;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.Tutorials.TutorialsStateMachine;
using VoodooChild._Source.Tutorials.TutorialsStateMachine.States;
using VoodooChild._Source.Tutorials.TutorialStepData;

namespace VoodooChild._Source.Tutorials
{
    [Serializable]
    public struct TutorialStateProviders
    {
        public StepData stepData;
        public AbstractObjectProvider abstractObjectProvider;

        public TutorialStep Instance(TutorialStateMachine machine)
        {
            var type = stepData.Step.GetType();
            var step = (TutorialStep)Activator.CreateInstance(type);
            step.Setup(machine, stepData, abstractObjectProvider);
            return step;
        }
    }
}