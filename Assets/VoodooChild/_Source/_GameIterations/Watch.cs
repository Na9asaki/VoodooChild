using FMODUnity;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source._GameIterations
{
    public class Watch : ObjectProvider
    {
        private DaySystem _daySystem;
        
        [SerializeField]
        private EventReference activationEvent;  // FMOD событие при активации

        protected override void Awake()
        {
            base.Awake();
            _daySystem = FindAnyObjectByType<DaySystem>();
        }

        private void OnMouseDown()
        {
            PlayActivationSound();
            Deactivate();
            _daySystem.ResetDay();
        }
        
        private void PlayActivationSound()
        {
            if (!activationEvent.IsNull)
            {
                RuntimeManager.PlayOneShot(activationEvent, transform.position);
            }
        }
    }
}