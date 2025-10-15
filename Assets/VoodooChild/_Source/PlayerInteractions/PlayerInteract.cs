using System;
using UnityEngine;

namespace VoodooChild._Source.PlayerInteractions
{
    public class PlayerInteract : MonoBehaviour
    {
        [SerializeField] private LayerMask layerMask;
        [SerializeField] private float distance;

        public IInteractable EnteredInteractable { get; private set; }
        private Camera _camera;

        private void Awake()
        {
            _camera = Camera.main;
        }

        private void FixedUpdate()
        {
            Cast();
        }

        private void Cast()
        {
            var ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(ray, out RaycastHit hit, distance, layerMask))
            {
                EnteredInteractable = hit.collider.GetComponent<IInteractable>();
            }
            else
            {
                EnteredInteractable = null;
            }
        }
    }
}