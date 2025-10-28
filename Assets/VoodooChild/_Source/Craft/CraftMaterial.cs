using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft
{
    public class CraftMaterial
    {
        public MaterialCraftSo  Source { get; private set; }

        public CraftMaterial(MaterialCraftSo source)
        {
            Source = source;
        }
    }
}