using System;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.Craft;
using VoodooChild._Source.Craft.Dolls;
using VoodooChild._Source.Tutorials.TutorialStepData;
using Object = UnityEngine.Object;

namespace VoodooChild._Source.Tutorials.TutorialsStateMachine.States
{
    [Serializable]
    public class BuffRemoveStep : TutorialStep
    {
        private DollView _dollView;
        
        public override void Setup(TutorialStateMachine machine, StepData stepData, AbstractObjectProvider target)
        {
            base.Setup(machine, stepData, target);
            _dollView = Object.FindAnyObjectByType<DollView>();
        }

        public override void Enter()
        {
            base.Enter();
            _target = _dollView.Views[0].GetComponent<BuffProvider>();
            _target.OnInteract += Exit;
        }
    }
}