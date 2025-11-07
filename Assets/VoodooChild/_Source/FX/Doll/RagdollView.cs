using System;
using UnityEngine;

namespace VoodooChild._Source.FX.Doll
{
    public class RagdollView : MonoBehaviour
    {
        [SerializeField] private Transform body;
        private Rigidbody[] _rigidbodies;

        private void Awake()
        {
            _rigidbodies = body.GetComponentsInChildren<Rigidbody>();
            SetActive(false);
        }

        public void SetActive(bool active)
        {
            foreach (var rb in _rigidbodies)
            {
                if (rb.transform == body) continue;
                rb.isKinematic = !active;
            }
        }
    }
}