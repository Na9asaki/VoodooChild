using System;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.GameUI;
using VoodooChild._Source.ItemView;
using VoodooChild._Source.Tutorials.TutorialStepData;

namespace VoodooChild._Source.Tutorials.TutorialsStateMachine.States
{
    [Serializable]
    public abstract class TutorialStep
    {
        public event Action OnEntered;
        public event Action OnExited;

        protected StepData _stepData;
        protected AbstractObjectProvider _target;
        protected TutorialStateMachine _stateMachine; 
        
        public TutorialStep() {}

        public virtual void Setup(TutorialStateMachine machine, StepData stepData, AbstractObjectProvider target)
        {
            _stepData = stepData;
            _target = target;
            _stateMachine = machine;
        }

        protected void EnterTriggered()
        {
            OnEntered?.Invoke();
        }
        protected void ExitTriggered()
        {
            OnExited?.Invoke();
        }

        public virtual void Enter()
        {
            EnterTriggered();
            HUD.CornerHintUI.Show(_stepData.HintMessage);
            HUD.Subtitles.Show(_stepData.Subtitle);
            if (_target != null)
                _target.OnInteract += Exit;
        }

        public virtual void Exit()
        {
            ExitTriggered();
            if (_target != null)
            {
                _target.GetComponent<OutlineEffect>()?.Hide();
                _target.OnInteract -= Enter;
            }
            _stateMachine.MoveNext();
        }
    }
}