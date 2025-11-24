using UnityEngine;
using VoodooChild._Source.GameUI;

namespace VoodooChild._Source.PlayerInteractions
{
    public class FocusInteraction : Interaction
    {
        private Camera _camera;
        
        public FocusInteraction(LayerMask layerMask, float distance) : base(layerMask,  distance)
        {
            _camera = Camera.main;
        }

        public override void Cast()
        {
            var ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(ray, out RaycastHit hit, Distance, LayerMask))
            {
                HUD.InteractionUI.Show();
                var focusable = hit.collider.GetComponent<IFocusable>();
                if (Owner != focusable)
                {
                    (Owner as IFocusable)?.OnFocusExit();
                    focusable?.OnFocusEnter();
                    Owner = focusable;
                }
            }
            else
            {
                HUD.InteractionUI.Hide();
                (Owner as IFocusable)?.OnFocusExit();
                Owner = null;
            }
        }
    }
}