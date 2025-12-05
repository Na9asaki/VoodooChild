using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using VoodooChild._Source.Craft.StaticClasses;
using VoodooChild._Source.Tutorials.TutorialsStateMachine;

namespace VoodooChild._Source.Tutorials
{
    public class Tutorial : MonoBehaviour
    {
        [SerializeField] private List<TutorialStateProviders> stateProviders;
        [SerializeField] private CinemachineCamera tutorialCamera;
        [SerializeField] private PlayableDirector tutorialDirector;
        
        private TutorialStateMachine _stateMachine;
        
        public static CinemachineCamera TutorialCamera { get; private set; }
        public static PlayableDirector TutorialDirector { get; private set; }

        private void Awake()
        {
            TutorialCamera = TutorialCamera;
            TutorialDirector = tutorialDirector;
            
            _stateMachine = new TutorialStateMachine(stateProviders);
            _stateMachine.OnComplete += Complete;
        }

        public void Launch()
        {
            tutorialCamera.enabled = true;
            _stateMachine.MoveNext();
        }

        private void Complete()
        {
            _stateMachine.OnComplete -= Complete;
            RuntimeFlagsStorage.StoreInt(RuntimeFlagsStorage.TutorialCompletedKey, RuntimeFlagsStorage.TutorialCompletedValue);
            SceneLoader.RestartCurrent();
        }
    }
}