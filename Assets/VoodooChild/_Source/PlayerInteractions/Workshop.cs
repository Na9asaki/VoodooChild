using Unity.Cinemachine;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source.PlayerInteractions
{
    public class Workshop : ObjectProvider
    {
        [SerializeField] private CinemachineVirtualCameraBase vCamera;
        [SerializeField] private Collider dollCollider;
        
        public void ActivateShop()
        {
            //dollCollider.enabled = false;
            vCamera.enabled = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void DeactivateShop()
        {
            //dollCollider.enabled = true;
            vCamera.enabled = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public override void Deactivate()
        {
            base.Deactivate();
            DeactivateShop();
        }

        public override void Interact()
        {
            InteractTriggered();
            ActivateShop();
        }

        public override void Cancel()
        {
            CancelTriggered();
            DeactivateShop();
        }
    }
}