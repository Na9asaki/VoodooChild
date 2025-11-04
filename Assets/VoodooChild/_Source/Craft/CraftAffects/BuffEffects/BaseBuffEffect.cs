using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.CraftAffects.BuffEffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Category/Buff/Base",  fileName = "Base")]
    public class BaseBuffEffect : BuffAffectScriptableObject
    {
        [SerializeField] protected float points;
        [SerializeField] protected BuffCategory category;
        [SerializeField] protected float heatPoints;
        public override void Affect(CraftBuff ctx)
        {
        }
    }
}