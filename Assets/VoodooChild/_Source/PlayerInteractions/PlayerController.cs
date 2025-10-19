using System;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace VoodooChild._Source.PlayerInteractions
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerInteract playerInteract;
        [SerializeField] private GameObject playerModel;
        [SerializeField] private PlayerInput playerInput;
        [SerializeField] private StarterAssetsInputs starterAssets;
        [SerializeField] private Image crosshair;
        
        private InputActions _inputActions;
        private IInteractable _currentInteractable;

        private void Awake()
        {
            _inputActions = new InputActions();
            _inputActions.Enable();
        }

        private void FixedUpdate()
        {
            if (_currentInteractable != null)
            {
                crosshair.enabled = false;
            }
            else
            {
                if (playerInteract.EnteredInteractable != null)
                {
                    crosshair.enabled = true;
                }
                else
                {
                    crosshair.enabled = false;
                }
            }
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
            playerInput.enabled = false;
            starterAssets.move = Vector2.zero;
            starterAssets.look = Vector2.zero;
            _currentInteractable = playerInteract.EnteredInteractable;
            _currentInteractable.Interact();
            playerModel.SetActive(false);
            _currentInteractable.OnDestroyed += Set;
        }

        public void Set()
        {
            if (_currentInteractable != null)
            {
                _currentInteractable.OnDestroyed -= Set;
                _currentInteractable.Cancel();
            }
            starterAssets.move = Vector2.zero;
            starterAssets.look = Vector2.zero;
            _currentInteractable = null;
            playerModel.SetActive(true);
            playerInput.enabled = true;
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