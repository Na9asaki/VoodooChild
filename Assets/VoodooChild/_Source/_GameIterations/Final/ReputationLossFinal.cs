using UnityEngine.Events;

namespace VoodooChild._Source._GameIterations.Final
{
    public class ReputationLossFinal : GameFinal
    {
        public UnityEvent OnReputationLoss;

        private void OnEnable()
        {
            karmaSystem.OnReputationCritical.AddListener(Release);
        }

        protected override void Show()
        {
            OnReputationLoss.Invoke();
        }
    }
}