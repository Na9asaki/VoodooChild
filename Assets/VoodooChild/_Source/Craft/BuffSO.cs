using UnityEngine;

namespace VoodooChild._Source.Craft
{
    [CreateAssetMenu(menuName = "VoodooChild/Buff/Buff", fileName = "Buff")]
    public class BuffSO : ScriptableObject
    {
        [field: SerializeField, Range(-1, 1)] public float Points { get; private set; }
        [field: SerializeField] public BuffCategory Category { get; private set; }
    }
}