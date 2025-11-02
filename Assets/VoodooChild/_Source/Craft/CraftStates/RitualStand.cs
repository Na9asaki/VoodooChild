using System;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.ItemView;

namespace VoodooChild._Source.Craft.CraftStates
{
    public class RitualStand : ObjectProvider
    {
        [SerializeField] private Transform mountingPoint;
        private CameraHand _cameraHand;
        
        public static event Action OnRitualCompleted;

        protected override void Awake()
        {
            base.Awake();
            _cameraHand = FindAnyObjectByType<CameraHand>();
        }

        public override void Interact()
        {
            InteractTriggered();
            _cameraHand.PickDown(mountingPoint);
            Deactivate();
            // start FX
            OnRitualCompleted?.Invoke();
        }
    }
}