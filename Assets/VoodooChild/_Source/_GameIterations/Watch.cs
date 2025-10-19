using FMODUnity;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source._GameIterations
{
    public class Watch : ObjectProvider
    {
        private DaySystem _daySystem;
        
        [SerializeField]
        private EventReference watchSignalEvent;

        protected override void Awake()
        {
            base.Awake();
            _daySystem = FindAnyObjectByType<DaySystem>();
        }

        private void OnMouseDown()
        {
            RuntimeManager.PlayOneShot(watchSignalEvent, transform.position);
            Deactivate();
            _daySystem.ResetDay();
        }
        
    }
}