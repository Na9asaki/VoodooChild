using System;
using VoodooChild._Source.ItemView;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.AbstractClasses
{
    public abstract class ObjectProvider : AbstractObjectProvider, IFocusable
    {
        private CameraFocus _cameraFocus;

        protected override void Awake()
        {
            base.Awake();
            _cameraFocus = FindAnyObjectByType<CameraFocus>();
        }

        protected override void OnDestroy()
        {
            _cameraFocus.Remove();
            base.OnDestroy();
        }

        public override void Interact()
        {
            base.Interact();
            _cameraFocus.Place(transform);
        }

        public override void Cancel()
        {
            base.Cancel();
            _cameraFocus.Remove();
        }
        
        public void OnFocusEnter()
        {
            
        }

        public void OnFocusExit()
        {
            
        }
    }
}