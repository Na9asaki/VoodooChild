using TMPro;
using UnityEngine;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source._GameIterations.Final
{
    public abstract class GameFinal : MonoBehaviour
    {
        [SerializeField] private PlayerController playerController;
        [SerializeField] protected KarmaSystem karmaSystem;
        [SerializeField] private Animator newsPaper;
        [SerializeField] protected TMP_Text resultText;
        [SerializeField] protected GameObject BlackScreen;

        protected bool _canActivated;

        public void Release()
        {
            Debug.Log("Final Release");
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            BlackScreen.SetActive(false);
            playerController.Set();
            playerController.enabled = false;
            newsPaper.SetTrigger("Show");
        }

        protected abstract void Show();
    }
}