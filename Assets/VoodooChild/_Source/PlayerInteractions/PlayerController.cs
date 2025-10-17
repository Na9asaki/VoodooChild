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
        private IInteractable _currentInteractable;

        private void Awake()
        {
            _inputActions = new InputActions();
            _inputActions.Enable();
        }

        private void OnInteract(InputAction.CallbackContext ctx)
        {
            if (_currentInteractable == null)
            {
                Get();
            }
            else
            {
                Set();
            }
        }

        public void Get()
        {
            if (playerInteract.EnteredInteractable == null) return;
            _currentInteractable = playerInteract.EnteredInteractable;
            _currentInteractable.Interact();
            playerModel.SetActive(false);
        }

        public void Set()
        {
            _currentInteractable?.Cancel();
            _currentInteractable = null;
            playerModel.SetActive(true);
        }

        private void OnEnable()
        {
            _inputActions.Controlls.Interaction.started += OnInteract;
            _inputActions.Enable();
        }

        private void OnDisable()
        {
            _inputActions.Controlls.Interaction.started -= OnInteract;
            _inputActions.Disable();
        }

        private void OnDestroy()
        {
            _inputActions.Dispose();
        }
    }
}