using UnityEngine;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft
{
    public class BuffSelection : MonoBehaviour
    {
        [SerializeField] private DollView dollView;
        [SerializeField] private Doll doll;
        
        private BuffViewBinder _buffViewBinder;

        public BuffViewBinder BuffViewBinder
        {
            get
            {
                if (_buffViewBinder == null)
                {
                    _buffViewBinder = new BuffViewBinder();
                }
                return _buffViewBinder;
            }
            private set
            {
                if (_buffViewBinder == null)
                {
                    _buffViewBinder = value;
                }
            }
        }

        private void Awake()
        {
            BuffViewBinder = new BuffViewBinder();
        }

        private void Select(CraftItemProviderBase craftItemProvider)
        {
            var craftPart = craftItemProvider.CreateCraftPart();
            if (craftItemProvider is BuffProvider buffProvider)
            {
                BuffViewBinder.Bind(craftPart, buffProvider);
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