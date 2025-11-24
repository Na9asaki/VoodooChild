using UnityEngine;

namespace VoodooChild._Source.GameUI
{
    public class HUD : MonoBehaviour
    {
        [SerializeField] private TextsUI textsUI;
        
        public static PopupMessageUI PopupMessageUI { get; private set; }
        public static CornerHintUI CornerHintUI { get; private set; }
        public static TextsUI TextsUI { get; private set; }
        public static InteractionUI InteractionUI { get; private set; }

        private void Awake()
        {
            PopupMessageUI = FindAnyObjectByType<PopupMessageUI>();
            CornerHintUI = FindAnyObjectByType<CornerHintUI>();
            InteractionUI = FindAnyObjectByType<InteractionUI>();
            TextsUI = textsUI;
        }
    }
}