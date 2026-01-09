using System;
using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Playables;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.GameUI;
using VoodooChild._Source.PlayerInteractions;
using VoodooChild._Source.Tutorials.TutorialStepData;
using Object = UnityEngine.Object;

namespace VoodooChild._Source.Tutorials.TutorialsStateMachine.States
{
    [Serializable]
    public class WakeUpStep : TutorialStep
    {
        [SerializeField] private float cinematicDuration = 5f;
        private PlayerController _playerController;

        public override void Setup(TutorialStateMachine machine, StepData stepData, AbstractObjectProvider target)
        {
            base.Setup(machine, stepData, null);
            _playerController = Object.FindAnyObjectByType<PlayerController>();
            _playerController.OnInteracted += Exit;
        }

        private async UniTask WaitCinematicAsync(CancellationToken token)
        {
            //Tutorial.TutorialDirector.Play();
            await UniTask.WaitUntil(() => Tutorial.TutorialDirector.state != PlayState.Playing, cancellationToken: token);
            HUD.InteractionUI.Unlock();
            HUD.InteractionUI.Hide();
            _playerController.SetControllerActive(true);
            base.Exit();
        }

        public override void Enter()
        {
            base.Enter();
            
            _playerController.SetControllerActive(false);
            
            HUD.InteractionUI.Lock();
            HUD.InteractionUI.Show();
            
            //Tutorial.TutorialCamera.enabled = true;
        }

        public async override void Exit()
        {
            _playerController.OnInteracted -= Exit;
            await WaitCinematicAsync(CancellationToken.None);
        }
    }
}