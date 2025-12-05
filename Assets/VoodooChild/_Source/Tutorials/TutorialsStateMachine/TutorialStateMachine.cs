using System;
using System.Collections.Generic;
using System.Linq;
using VoodooChild._Source.Tutorials.TutorialsStateMachine.States;

namespace VoodooChild._Source.Tutorials.TutorialsStateMachine
{
    public class TutorialStateMachine
    {
        private readonly Dictionary<Type, TutorialStep> _tutorialSteps;
        private readonly List<TutorialStep> _steps = new List<TutorialStep>();
        private TutorialStep Current { get; set; }
        private int _currentIndex = 0;

        public event Action OnComplete;
        
        public TutorialStateMachine(List<TutorialStateProviders> datas)
        {
            foreach (var data in datas)
            {
                _steps.Add(data.Instance(this));
            }
            //_tutorialSteps = _steps.ToDictionary(x => x.GetType(), x => x);
        }

        public void EnterIn<T>() where T : TutorialStep
        {
            Current?.Exit();
            Current = _tutorialSteps[typeof(T)];
            Current?.Enter();
        }

        public void MoveNext()
        {
            if (_currentIndex >= _steps.Count)
            {
                OnComplete?.Invoke();
                return;
            }
            Current = _steps[_currentIndex];
            Current?.Enter();
            _currentIndex++;
        }

        public void Exit()
        {
            Current?.Exit();
        }
    }
}