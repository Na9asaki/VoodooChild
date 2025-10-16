using System;
using UnityEngine;
using VoodooChild._Source.Craft;

namespace VoodooChild._Source.Orders
{
    public class OrderAction : MonoBehaviour
    {
        [field: SerializeField] public ActionModifier Modifier { get; private set; }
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

        public static event Action<ActionModifier> OnAction;

        private void OnMouseDown()
        {
            dollView.PlaceAction(Modifier, transform);
            OnAction?.Invoke(Modifier);
        }
    }
}

public enum ActionModifier
{
    Pin = -1,
    Bow = 1
}