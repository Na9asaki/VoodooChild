using UnityEngine;
using VoodooChild._Source.Tutorials;

namespace VoodooChild._Source.GameUI
{
    public class HUD : MonoBehaviour
    {
        [SerializeField] private TextsUI textsUI;
        public static PopupMessageUI PopupMessageUI { get; private set; }
        public static CornerHintUI CornerHintUI { get; private set; }
        public static TextsUI TextsUI { get; private set; }
        public static InteractionUI InteractionUI { get; private set; }
        public static BlinkingScreen BlinkingScreen { get; private set; }
        public static Subtitles Subtitles { get; private set; }

        private void Awake()
        {
            PopupMessageUI = FindAnyObjectByType<PopupMessageUI>();
            CornerHintUI = FindAnyObjectByType<CornerHintUI>();
            InteractionUI = FindAnyObjectByType<InteractionUI>();
            BlinkingScreen = FindAnyObjectByType<BlinkingScreen>();
            Subtitles = FindAnyObjectByType<Subtitles>();
            TextsUI = textsUI;
        }
        #if UNITY_EDITOR
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                Subtitles.Show("Привет, дорогой друг");
            }
        }
#endif
    }
}