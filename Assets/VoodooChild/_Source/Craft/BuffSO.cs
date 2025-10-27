using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft
{
    [CreateAssetMenu(menuName = "VoodooChild/Buff/Buff", fileName = "Buff")]
    public class BuffSO : ScriptableObject
    {
        [field: SerializeField] public BuffCategory Category { get; private set; }
        [field: SerializeField] public float Points { get; private set; }
        [field: SerializeField] public AffectScriptableObject Affect { get; private set; }
        [field: SerializeField] public BuffPlacement Placement { get; private set; }
    }
}