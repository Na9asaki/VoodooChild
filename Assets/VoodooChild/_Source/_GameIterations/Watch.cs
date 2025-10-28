using FMODUnity;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source._GameIterations
{
    public class Watch : ItemProvider
    {
        private DaySystem _daySystem;
        
        [SerializeField]
        private EventReference watchSignalEvent;

        protected override void Awake()
        {
            base.Awake();
            _daySystem = FindAnyObjectByType<DaySystem>();
        }

        public override void OnHoverEnter()
        {
            
        }

        public override void OnHoverExit()
        {
        }

        public override void OnClick()
        {
            RuntimeManager.PlayOneShot(watchSignalEvent, transform.position);
            Deactivate();
            _daySystem.ResetDay();
        }
        
    }
}