using UnityEngine.Events;

namespace VoodooChild._Source._GameIterations.Final
{
    public class KarmaLossFinal : GameFinal
    {
        public UnityEvent OnKarmaLoss;

        private void OnEnable()
        {
            karmaSystem.OnKarmaCritical.AddListener(Release);
        }

        protected override void Show()
        {
            OnKarmaLoss.Invoke();
        }
    }
}