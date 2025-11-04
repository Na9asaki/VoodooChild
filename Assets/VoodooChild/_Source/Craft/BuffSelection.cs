using UnityEngine;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft
{
    public class BuffSelection : MonoBehaviour
    {
        [SerializeField] private DollView dollView;
        [SerializeField] private Doll doll;

        private BuffViewBinder _buffViewBinder;

        private void Awake()
        {
            _buffViewBinder = new BuffViewBinder();
        }

        private void Select(CraftItemProviderBase craftItemProvider)
        {
            var craftPart = craftItemProvider.CreateCraftPart();
            if (craftItemProvider is BuffProvider buffProvider)
            {
                _buffViewBinder.Bind(craftPart, buffProvider);
            }
            doll.Add(craftPart);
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