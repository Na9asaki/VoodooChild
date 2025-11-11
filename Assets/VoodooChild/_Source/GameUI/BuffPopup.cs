using System;
using System.Text;
using TMPro;
using UnityEngine;
using VoodooChild._Source.Craft;

namespace VoodooChild._Source.GameUI
{
    public class BuffPopup : MonoBehaviour
    {
        [SerializeField] private TMP_Text text;
        [SerializeField] private string popupTemplate;

        private StringBuilder _stringBuilder;
        private StringBuilder _temporaryStringBuilder;

        private void Awake()
        {
            _stringBuilder = new StringBuilder(popupTemplate);
            _temporaryStringBuilder = new StringBuilder();
        }

        private void Show(IDescribable describable)
        {
            _temporaryStringBuilder.Append(_stringBuilder);
            
        }

        private void Hide()
        {
            text.SetText(string.Empty);
        }
    }
}