using TMPro;
using UnityEngine;

namespace VoodooChild._Source.GameUI
{
    public class PopupMessageUI : BasePopup
    {
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private TMP_Text popupText;
        private void Awake()
        {
            Initialize(popupPanel.GetComponent<CanvasGroup>());
            autoHide = true;
        }
        
        public void Show(string message)
        {
            popupText.text = message;
            Fade(1);
        }
    }
}