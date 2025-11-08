using UnityEngine;
using UnityEngine.Rendering;

namespace VoodooChild._Source.ItemView
{
    public class CameraFocus : MonoBehaviour
    {
        [SerializeField] private Transform focusPoint;
        [SerializeField] private RenderQueue placedQueue;

        private Transform _current;
        
        private Vector3 _lastPosition;
        private Quaternion _lastRotation;
        
        private MeshRenderer _meshRenderer;
        private RenderQueue _lastMaterialRenderQueue;

        public void Place(Transform obj)
        {
            _current = obj;
            _meshRenderer = _current.GetComponentInChildren<MeshRenderer>();
            _lastMaterialRenderQueue = (RenderQueue)_meshRenderer.material.renderQueue;
            _meshRenderer.material.renderQueue = (int)placedQueue;
            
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
            _meshRenderer.material.renderQueue = (int)_lastMaterialRenderQueue;
            _current.position = _lastPosition;
            _current.rotation = _lastRotation;
            
            _current = null;
            
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}