using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source._GameIterations
{
    public class Watch : ObjectProvider
    {
        private DaySystem _daySystem;

        protected override void Awake()
        {
            base.Awake();
            _daySystem = FindAnyObjectByType<DaySystem>();
        }

        private void OnMouseDown()
        {
            Deactivate();
            _daySystem.ResetDay();
        }
        
    }
}