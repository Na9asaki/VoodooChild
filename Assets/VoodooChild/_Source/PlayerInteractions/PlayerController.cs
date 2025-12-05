using System;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;
using VoodooChild._Source._GameIterations;
using VoodooChild._Source.GameUI;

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

        public event Action OnInteracted; 

        private void Awake()
        {
            _inputActions = new InputActions();
            _inputActions.Enable();
            playerInteract.SetFocus();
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

        private void OnClick(InputAction.CallbackContext context)
        {
            playerInteract.EnteredInteractable?.Interact();
        }

        public void Get()
        {
            OnInteracted?.Invoke();
            if (playerInteract.EnteredInteractable is IClickable || playerInteract.EnteredInteractable == null) return;
            playerInteract.EnteredInteractable.Interact();
            if (playerInteract.EnteredInteractable.CanControlBlockRequired)
            {
                HUD.InteractionUI.Hide();
                SetControllerActive(false);
                _currentInteractable = playerInteract.EnteredInteractable;
                _currentInteractable.OnDestroyed += Set;
                _currentInteractable.OnDeactivated += Set;
                playerInteract.SetClick();
                _inputActions.Controlls.Click.started += OnClick;
            }
        }

        public void Set()
        {
            if (_currentInteractable != null)
            {
                _currentInteractable.OnDestroyed -= Set;
                _currentInteractable.OnDeactivated -= Set;
                _currentInteractable.Cancel();
            }
            _currentInteractable = null;
            SetControllerActive(true);
            playerInteract.SetFocus();
            _inputActions.Controlls.Click.started -= OnClick;
        }

        public void SetControllerActive(bool active)
        {
            playerInput.enabled = active;
            starterAssets.move = Vector2.zero;
            starterAssets.look = Vector2.zero;
            playerModel.SetActive(active);
        }

        private void OnEnable()
        {
            _inputActions.Controlls.Interaction.started += OnInteract;
            DaySystem.OnDayReseted += Set;
            _inputActions.Enable();
        }

        private void OnDisable()
        {
            _inputActions.Controlls.Interaction.started -= OnInteract;
            DaySystem.OnDayReseted -= Set;
            _inputActions.Disable();
        }

        private void OnDestroy()
        {
            _inputActions.Dispose();
        }
    }
}