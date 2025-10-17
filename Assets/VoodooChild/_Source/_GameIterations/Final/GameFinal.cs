using UnityEngine;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source._GameIterations.Final
{
    public abstract class GameFinal : MonoBehaviour
    {
        [SerializeField] private PlayerController playerController;
        [SerializeField] protected KarmaSystem karmaSystem;

        public void Release()
        {
            playerController.Set();
            playerController.enabled = false;
            Show();
        }

        protected abstract void Show();
    }
}