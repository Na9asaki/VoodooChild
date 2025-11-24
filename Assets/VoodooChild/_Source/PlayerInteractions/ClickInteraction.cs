using UnityEngine;
using UnityEngine.InputSystem;
using VoodooChild._Source.GameUI;

namespace VoodooChild._Source.PlayerInteractions
{
    public class ClickInteraction : Interaction
    {
        private readonly Camera _camera;
        
        public ClickInteraction(LayerMask layerMask, float distance) : base(layerMask, distance)
        {
            _camera = Camera.main;
        }

        public override void Cast()
        {
            var ray =  _camera.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit, Distance, LayerMask))
            {
                var clickable = hit.collider.GetComponent<IClickable>();
                if (Owner != clickable)
                {
                    (Owner as IClickable)?.OnHoverExit();
                    clickable?.OnHoverEnter();
                    Owner = clickable;
                }
            }
            else
            {
                (Owner as IClickable)?.OnHoverExit();
                Owner = null;
            }
        }
    }
}