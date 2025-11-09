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
        
        public static event Action OnRitualCompleted;

        protected override void Awake()
        {
            base.Awake();
            _dollView = FindAnyObjectByType<DollView>();
            _cameraHand = FindAnyObjectByType<CameraHand>();
        }

        public override void Interact()
        {
            InteractTriggered();
            _cameraHand.PickDown(mountingPoint);
            Deactivate();
            _dollView.Hide();
            OnRitualCompleted?.Invoke();
        }
    }
}