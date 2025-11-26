using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace VoodooChild._Source.GameUI
{
    public class BlinkingScreen : MonoBehaviour
    {
        [SerializeField] private float baseBlinkDuration;
        private Image _blinkingScreen;

        private void Awake()
        {
            _blinkingScreen = GetComponent<Image>();
        }

        public void Blink(float duration)
        {
            _blinkingScreen
                .DOFade(0, duration / 2)
                .From(0)
                .SetLoops(2, LoopType.Yoyo)
                .Play();
        }

        public void Blink()
        {
            Blink(baseBlinkDuration);
        }
    }
}