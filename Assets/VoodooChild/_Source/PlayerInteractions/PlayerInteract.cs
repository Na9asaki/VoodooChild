using System;
using UnityEngine;

namespace VoodooChild._Source.PlayerInteractions
{
    public class PlayerInteract : MonoBehaviour
    {
        [SerializeField] private LayerMask focusLayer;
        [SerializeField] private LayerMask clickLayer;
        [SerializeField] private float distance;
        
        private FocusInteraction _focusInteraction;
        private ClickInteraction _clickInteraction;
        
        private Interaction Interaction { get; set; }
        public IInteractable EnteredInteractable => Interaction.Owner;
        private Camera _camera;

        private void Awake()
        {
            _focusInteraction = new FocusInteraction(focusLayer, distance);
            _clickInteraction = new ClickInteraction(clickLayer, distance);
        }

        public void SetFocus()
        {
            Interaction = _focusInteraction;
        }

        public void SetClick()
        {
            Interaction = _clickInteraction;
        }

        private void FixedUpdate()
        {
            Interaction.Cast();
        }
    }
}