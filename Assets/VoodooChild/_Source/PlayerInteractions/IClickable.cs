namespace VoodooChild._Source.PlayerInteractions
{
    public interface IClickable : IInteractable
    {
        public void OnHoverEnter();
        public void OnHoverExit();
        public void OnClick();
    }
}