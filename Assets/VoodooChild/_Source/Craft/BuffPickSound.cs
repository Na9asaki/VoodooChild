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
            BuffProvider.OnClickEvent += Play;
        }

        private void OnDisable()
        {
            BuffProvider.OnClickEvent += Play;
        }

        private void Play(CraftItemProviderBase obj)
        {
            OnPickedEvent?.Invoke();
        }
    }
}