using UnityEngine;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft
{
    public class BuffSelection : MonoBehaviour
    {
        [SerializeField] private DollView dollView;
        [SerializeField] private Doll doll;
        private void Select(CraftItemProviderBase craftItemProvider)
        {
            doll.Add(craftItemProvider.CreateCraftPart());
        }

        private void OnEnable()
        {
            CraftItemProviderBase.OnClickEvent += Select;
        }

        private void OnDisable()
        {
            CraftItemProviderBase.OnClickEvent -= Select;
        }
    }
}