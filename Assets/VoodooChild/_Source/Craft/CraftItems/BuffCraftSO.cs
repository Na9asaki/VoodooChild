using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft
{
    [CreateAssetMenu(menuName = "VoodooChild/Buff/Buff", fileName = "Buff")]
    public class BuffCraftSo : AbstractCraftItem<BuffAffectScriptableObject>
    {
        [field: SerializeField] public BuffPlacement Placement { get; private set; }
        [field: SerializeField, Min(0)] public int Priority { get; private set; }
    }
}