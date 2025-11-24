using DG.Tweening;
using UnityEngine;

namespace VoodooChild._Source.GameUI
{
    public abstract class BasePopup : MonoBehaviour
    {
        [SerializeField] private float duration = 0.5f;
        [SerializeField] private float activeInterval = .8f;
        [SerializeField] protected bool autoHide = false;
        
        private CanvasGroup _canvasGroup;
        private Sequence _animationSequence;
        
        protected void Initialize(CanvasGroup canvasGroup)
        {
            _canvasGroup = canvasGroup;
        }
        
        private bool IsAnimating => _animationSequence != null &&  _animationSequence.IsActive();
        private void KillAnimation() => _animationSequence.Kill();

        protected virtual void OnDestroy()
        {
            KillAnimation();
        }

        protected void Fade(float endValue)
        {
            _canvasGroup.gameObject.SetActive(true);
            if (IsAnimating) KillAnimation();
            _animationSequence = DOTween.Sequence();
            _animationSequence
                .Append(_canvasGroup
                    .DOFade(endValue, duration)
                    .From(0))
                .AppendInterval(activeInterval);
            if (autoHide)
            {
                _animationSequence.OnComplete(() => _canvasGroup.gameObject.SetActive(false));
            }

            _animationSequence.Play();
        }
    }
}