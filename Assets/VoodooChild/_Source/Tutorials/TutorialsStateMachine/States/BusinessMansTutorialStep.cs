using System;

namespace VoodooChild._Source.Tutorials.TutorialsStateMachine.States
{
    [Serializable]
    public class BusinessMansTutorialStep : TutorialStep
    {
        private readonly BusinessMan _businessMan = UnityEngine.Object.FindAnyObjectByType<BusinessMan>();

        public override void Enter()
        {
            _businessMan.Walk();
            base.Enter();
        }
    }
}