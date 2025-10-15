using Unity.Cinemachine;
using UnityEngine;

namespace VoodooChild._Source.PlayerInteractions
{
    public class Workshop : MonoBehaviour, IInteractable
    {
        [SerializeField] private CinemachineVirtualCameraBase vCamera;
        [SerializeField] private Collider dollCollider;

        public void Activate()
        {
            dollCollider.enabled = false;
            vCamera.enabled = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Deactivate()
        {
            dollCollider.enabled = true;
            vCamera.enabled = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void Interact()
        {
            Activate();
        }

        public void Cancel()
        {
            Deactivate();
        }
    }
}