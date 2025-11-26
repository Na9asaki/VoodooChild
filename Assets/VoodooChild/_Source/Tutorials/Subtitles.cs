using System.Collections.Generic;
using System.Collections;
using System.Text;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace VoodooChild._Source.Tutorials
{
    public class Subtitles : MonoBehaviour
    {
        [SerializeField] private TMP_Text subtitle;
        [SerializeField] private float timeToNextSymbol;
        [SerializeField] private float durationToNextPhrase;
        [SerializeField] private float showingDuration = 0.8f;

        private Coroutine _typing;
        private readonly Queue<string> _phrases =  new();
        private bool _isActive;
        
        private IEnumerator TypingRoutine()
        {
            StringBuilder sbTypingPhrase = new StringBuilder();

            while (_phrases.Count > 0)
            {
                StringBuilder sbPhrase = new StringBuilder(_phrases.Dequeue());
                int symbolIndex = 0;
                sbTypingPhrase.Clear();
                while (symbolIndex < sbPhrase.Length)
                {
                    sbTypingPhrase.Append(sbPhrase[symbolIndex]);
                    symbolIndex++;
                    subtitle.text = sbTypingPhrase.ToString();
                    yield return new WaitForSeconds(timeToNextSymbol);
                }
                yield return new WaitForSeconds(durationToNextPhrase);
            }
            Hide();
        }

        private void OnBoxShowed(string phrase)
        {
            _phrases.Enqueue(phrase);
            if (_typing == null)
            {
                _typing = StartCoroutine(TypingRoutine());
            }
        }
        private void Hide()
        {
            if (_typing != null)
            {
                subtitle.text = string.Empty;
                StopCoroutine(_typing);
                _typing = null;
                transform
                    .DOScaleX(0, showingDuration)
                    .From(1)
                    .Play();
                _isActive = false;
            }
        }
        
        public void Show(string phrase)
        {
            if (_isActive)
            {
                OnBoxShowed(phrase);
                return;
            }

            transform
                .DOScaleX(1, showingDuration)
                .From(0)
                .OnComplete(() =>
                {
                    OnBoxShowed(phrase);
                })
                .Play();
            _isActive = true;
        }
    }
}