using TMPro;
using UnityEngine;

namespace VoodooChild._Source.GameUI
{
    public class CornerHintUI : MonoBehaviour
    {
        [SerializeField] private GameObject cornerHint;
        [SerializeField] private TMP_Text cornerHintText;

        public void Show(string message)
        {
            cornerHint.SetActive(true);
            cornerHintText.text = message;
        }

        public void Hide()
        {
            cornerHint.SetActive(false);
        }
    }
}