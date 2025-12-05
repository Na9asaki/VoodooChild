using System;
using UnityEngine;

namespace VoodooChild._Source.GameUI
{
    public class InteractionUI : BasePopup
    {
        [SerializeField] private GameObject interactionPanel;

        private bool _isShowing = false;
        private bool _isLocked = false;

        private void Awake()
        {
            Initialize(interactionPanel.GetComponent<CanvasGroup>());
        }

        public void Show()
        {
            if (!_isShowing)
            {
                _isShowing = true;
                Fade(1);
            }
        }

        public void Hide()
        {
            if (_isLocked) return;
            _isShowing = false;
            interactionPanel.SetActive(false);
        }

        public void Lock()
        {
            _isLocked = true;
        }

        public void Unlock()
        {
            _isLocked = false;
        }
    }
}