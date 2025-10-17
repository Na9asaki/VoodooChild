using System.Collections.Generic;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;

namespace VoodooChild._Source.Tutorials
{
    public class Subtitles : MonoBehaviour
    {
        [SerializeField] private TMP_Text subtitle;
        [SerializeField] private float timeToNextSymbol;
        [SerializeField] private float durationToNextPhrase;

        private Coroutine _typing;
        private Queue<string> _phrases =  new Queue<string>();
        
        private IEnumerator TypingRoutine()
        {
            StringBuilder sbTypingPhrase = new StringBuilder();

            while (_phrases.Count > 0)
            {
                Debug.Log(_phrases.Count);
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
        
        
        public void Show(string phrase)
        {
            _phrases.Enqueue(phrase);
            if (_typing == null)
            {
                _typing = StartCoroutine(TypingRoutine());
            }
        }

        public void Hide()
        {
            if (_typing != null)
            {
                subtitle.text = string.Empty;
                StopCoroutine(_typing);
                _typing = null;
            }
        }
    }
}