using UnityEngine;

namespace VoodooChild._Source.PlayerInteractions
{
    public abstract class Interaction
    {
        public IInteractable Owner { get; protected set; }
        protected LayerMask LayerMask { get; set; }
        protected float Distance { get; set; }

        public Interaction(LayerMask layerMask, float distance)
        {
            LayerMask = layerMask;
            Distance = distance;
        }
        public abstract void Cast();
    }
}