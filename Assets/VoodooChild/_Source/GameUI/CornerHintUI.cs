using System;
using TMPro;
using UnityEngine;

namespace VoodooChild._Source.GameUI
{
    public class CornerHintUI : BasePopup
    {
        [SerializeField] private GameObject cornerHint;
        [SerializeField] private TMP_Text cornerHintText;

        private void Awake()
        {
            Initialize(cornerHint.GetComponent<CanvasGroup>());
        }

        public void Show(string message)
        {
            cornerHintText.text = message;
            Fade(1);
        }

        public void Hide()
        {
            cornerHint.SetActive(false);
        }
    }
}