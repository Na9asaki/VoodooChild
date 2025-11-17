using System.Collections;
using TMPro;
using UnityEngine;

namespace VoodooChild._Source.GameUI
{
    public class PopupMessageUI : MonoBehaviour
    {
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private TMP_Text popupText;
        [SerializeField] private float duration = 1f;
        
        private Coroutine _fadeCoroutine;

        private IEnumerator FadeRoutine()
        {
            yield return new WaitForSeconds(duration);
            Hide();
            _fadeCoroutine = null;
        }

        public void Show(string message)
        {
            popupPanel.SetActive(true);
            popupText.text = message;
            if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);
            _fadeCoroutine = StartCoroutine(FadeRoutine());
        }

        private void Hide()
        {
            popupPanel.SetActive(false);
        }

    }
}