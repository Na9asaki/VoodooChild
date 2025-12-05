using System;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.Craft;
using VoodooChild._Source.Tutorials.TutorialStepData;
using Object = UnityEngine.Object;

namespace VoodooChild._Source.Tutorials.TutorialsStateMachine.States
{
    [Serializable]
    public class BuffsSelectionStep : TutorialStep
    {
        private BuffProvider[] _buffProvider;
        
        public override void Setup(TutorialStateMachine machine, StepData stepData, AbstractObjectProvider target)
        {
            base.Setup(machine, stepData, target);
            _buffProvider = Object.FindObjectsByType<BuffProvider>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID);
        }

        public override void Enter()
        {
            base.Enter();
            foreach (var buffProvider in _buffProvider)
            {
                if (buffProvider != _target)  buffProvider.Deactivate();
            }
        }
    }
}