using System;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.Craft.Dolls;
using VoodooChild._Source.ItemView;

namespace VoodooChild._Source.Craft.CraftStates
{
    public class RitualStand : ObjectProvider
    {
        [SerializeField] private Transform mountingPoint;
        private CameraHand _cameraHand;
        
        private DollView _dollView;
        private Transform _player;
        
        public static event Action OnRitualCompleted;

        protected override void Awake()
        {
            base.Awake();
            _player = FindAnyObjectByType<CharacterController>().transform;
            _dollView = FindAnyObjectByType<DollView>();
            _cameraHand = FindAnyObjectByType<CameraHand>();
        }

        public override void Interact()
        {
            InteractTriggered();
            Vector3 direction = (mountingPoint.position - _player.position);
            direction.y = 0;
            mountingPoint.forward = -direction;
            _cameraHand.PickDown(mountingPoint);
            Deactivate();
            _dollView.Hide();
            _dollView.SetDefault();
            _dollView.GetComponent<Doll>().SetDefault();
            OnRitualCompleted?.Invoke();
        }
    }
}