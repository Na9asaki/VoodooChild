using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source.Craft
{
    public class OpenBoxButton : ItemProvider
    {
        private MaterialProvider[] _materialProviders;

        protected override void Awake()
        {
            base.Awake();
            _materialProviders = FindObjectsOfType<MaterialProvider>();
            foreach (var material in _materialProviders)
            {
                material.OnInteract += Activate;
            }
        }

        public override void OnClick()
        {
            Deactivate();
        }
    }
}