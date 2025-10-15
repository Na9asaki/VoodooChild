using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace VoodooChild._Source.PlayerInteractions
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerInteract playerInteract;
        [SerializeField] private GameObject playerModel;
        
        private InputActions _inputActions;
        private bool isBusy = false;

        private void Awake()
        {
            _inputActions = new InputActions();
            _inputActions.Enable();
        }

        private void OnInteract(InputAction.CallbackContext ctx)
        {
            if (playerInteract.EnteredInteractable == null) return;
            if (!isBusy)
            {
                isBusy = true;
                playerInteract.EnteredInteractable.Interact();
                playerModel.SetActive(false);
            }
            else
            {
                isBusy = false;
                playerInteract.EnteredInteractable.Cancel();
                playerModel.SetActive(true);
            }
        }

        private void OnEnable()
        {
            _inputActions.Controlls.Interaction.started += OnInteract;
        }

        private void OnDestroy()
        {
            _inputActions.Dispose();
        }
    }
}