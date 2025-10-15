using System.Collections.Generic;
using UnityEngine;

namespace VoodooChild._Source.Craft
{
    public class BuffSelection : MonoBehaviour
    {
        [SerializeField] private DollView dollView;
        [SerializeField] private Doll doll;
        
        private Dictionary<BuffCategory, BuffProvider[]> _buffProviders = 
            new Dictionary<BuffCategory, BuffProvider[]>();
        

        private void Awake()
        {
            var providers = FindObjectsByType<BuffProvider>(FindObjectsSortMode.InstanceID);
            foreach (var provider in providers)
            {
                if (!_buffProviders.ContainsKey(provider.Category))
                {
                    _buffProviders.Add(provider.Category, new BuffProvider[] { provider, null });
                }
                else
                {
                    _buffProviders[provider.Category][1] =  provider;
                }
            }
        }

        private void Select(BuffProvider buffProvider)
        {
            var buffs = _buffProviders[buffProvider.Category];
            foreach (var buff in buffs)
            {
                buff.Deactivate();
            }
            var example = Instantiate(buffProvider);
            dollView.Place(example.Category, example.transform);
            doll.Add(new Buff(buffProvider.BuffSo));
        }

        private void OnEnable()
        {
            BuffProvider.OnClick += Select;
        }

        private void OnDisable()
        {
            BuffProvider.OnClick -= Select;
        }
    }
}