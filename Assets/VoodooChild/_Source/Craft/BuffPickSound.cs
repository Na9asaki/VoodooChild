using System;
using UnityEngine;
using UnityEngine.Events;

namespace VoodooChild._Source.Craft
{
    public class BuffPickSound : MonoBehaviour
    {
        public UnityEvent OnPickedEvent;

        private void OnEnable()
        {
            BuffProvider.OnClick += Play;
        }

        private void OnDisable()
        {
            BuffProvider.OnClick += Play;
        }

        private void Play(BuffProvider obj)
        {
            OnPickedEvent?.Invoke();
        }
    }
}