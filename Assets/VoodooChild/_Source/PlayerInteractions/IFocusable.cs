namespace VoodooChild._Source.PlayerInteractions
{
    public interface IFocusable : IInteractable
    {
        public void OnFocusEnter();
        public void OnFocusExit();
    }
}