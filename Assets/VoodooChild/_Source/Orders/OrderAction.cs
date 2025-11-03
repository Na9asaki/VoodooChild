using System;
using UnityEngine;
using UnityEngine.Events;
using VoodooChild._Source.Craft;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Orders
{
    public class OrderAction : MonoBehaviour
    {
        [SerializeField] private DollView dollView;

        private Vector3 _cachedPosition;
        private Quaternion _cachedRotation;
        private Transform _parent;
        
        private void Awake()
        {
            _cachedPosition = transform.position;
            _cachedRotation = transform.rotation;
            _parent = transform.parent;
        }

        private void OnEnable()
        {
            transform.position = _cachedPosition;
            transform.rotation = _cachedRotation;
            transform.SetParent(_parent);
        }

        public static event Action OnAction;
        public UnityEvent OnActionDownEvent;

        private void OnMouseDown()
        {
            OnActionDownEvent?.Invoke();
            OnAction?.Invoke();
        }
    }
}