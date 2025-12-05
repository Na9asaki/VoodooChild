using System;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.Craft;
using VoodooChild._Source.Tutorials.TutorialStepData;
using Object = UnityEngine.Object;

namespace VoodooChild._Source.Tutorials.TutorialsStateMachine.States
{
    [Serializable]
    public class MaterialSelectionStep : TutorialStep
    {
        private MaterialProvider[]  _materialProviders;
        
        public override void Setup(TutorialStateMachine machine, StepData stepData, AbstractObjectProvider target)
        {
            base.Setup(machine, stepData, target);
            _materialProviders = Object.FindObjectsByType<MaterialProvider>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID);
        }

        public override void Enter()
        {
            base.Enter();
            foreach (var material in _materialProviders)
            {
                if (material != _target) material.Deactivate();
            }
        }
    }
}