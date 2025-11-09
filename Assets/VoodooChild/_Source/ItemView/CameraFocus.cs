using UnityEngine;
using UnityEngine.Rendering;

namespace VoodooChild._Source.ItemView
{
    public class CameraFocus : MonoBehaviour
    {
        [SerializeField] private Transform focusPoint;

        private Transform _current;
        
        private Vector3 _lastPosition;
        private Quaternion _lastRotation;

        public void Place(Transform obj)
        {
            _current = obj;
            
            _lastPosition = obj.position;
            _lastRotation = obj.rotation;
            
            obj.position = focusPoint.position;
            obj.rotation = focusPoint.rotation;
            
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Remove()
        {
            if (_current == null) return;
            _current.position = _lastPosition;
            _current.rotation = _lastRotation;
            
            _current = null;
            
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}