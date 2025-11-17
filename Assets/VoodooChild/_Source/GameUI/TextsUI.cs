using UnityEngine;

namespace VoodooChild._Source.GameUI
{
    [CreateAssetMenu(menuName = "VoodooChild/GameUI/TextsUI",  fileName = "TextsUI")]
    public class TextsUI : ScriptableObject
    {
        [field: SerializeField] public string SlotNotAvailableText { get; private set; }
    }
}