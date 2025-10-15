using System;
using UnityEngine;

namespace VoodooChild._Source.Craft
{
    public class BuffProvider : MonoBehaviour
    {
        [field: SerializeField] public BuffCategory Category { get; private set; }
        [field: SerializeField] public BuffSO BuffSo { get; private set; }

        public static event Action<BuffProvider> OnClick;
        private Collider _collider;

        private void Awake()
        {
            _collider = GetComponent<Collider>();
        }

        private void OnMouseDown()
        {
            OnClick?.Invoke(this);
        }

        public void Deactivate()
        {
            _collider.enabled = false;
        }

        public void Activate()
        {
            _collider.enabled = true;
        }

        private void OnMouseEnter()
        {
            // для обводки
        }

        private void OnMouseExit()
        {
            
        }
    }
}