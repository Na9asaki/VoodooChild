using System.Collections.Generic;
using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft
{
    public class BuffViewBinder
    {
        private Dictionary<ICraftDollPart, BuffProvider> _craftDollsPartProvider =
            new Dictionary<ICraftDollPart, BuffProvider>();

        private void OnAffected(ICraftDollPart buffProvider)
        {
            _craftDollsPartProvider[buffProvider].Affect();
        }

        private void OnDeffected(ICraftDollPart buffProvider)
        {
            _craftDollsPartProvider[buffProvider].Deffect();
        }

        public BuffProvider GetBy(ICraftDollPart craftDollPart)
        {
            if (!_craftDollsPartProvider.TryGetValue(craftDollPart, out var by))
                return null;
            return by;
        }
        
        public void Bind(ICraftDollPart craftDollPart, BuffProvider buffProvider)
        {
            _craftDollsPartProvider.Add(craftDollPart, buffProvider);
            craftDollPart.OnPartRemoved += OnAffected;
            craftDollPart.OnPartAdded += OnDeffected;
        }
        
        public void Unbind(ICraftDollPart craftDollPart)
        {
            _craftDollsPartProvider.Remove(craftDollPart);
            craftDollPart.OnPartRemoved -= OnAffected;
            craftDollPart.OnPartAdded -= OnDeffected;
        }

        public void Dispose()
        {
            foreach (var key in _craftDollsPartProvider.Keys)
            {
                key.OnPartRemoved -= OnAffected;
                key.OnPartAdded -= OnDeffected;
            }
            _craftDollsPartProvider.Clear();
        }
    }
}