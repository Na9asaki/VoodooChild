using UnityEngine;
using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft
{
    [CreateAssetMenu(menuName = "VoodooChild/Buff/Buff", fileName = "Buff")]
    public class BuffCraftSo : AbstractCraftItem
    {
        [field: SerializeField] public BuffPlacement Placement { get; private set; }
    }
}