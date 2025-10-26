using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.Craft
{
    public class BuffSelection : MonoBehaviour
    {
        [SerializeField] private DollView dollView;
        [SerializeField] private Doll doll;
        
        private Dictionary<BuffCategory, BuffProvider[]> _buffProviders = 
            new Dictionary<BuffCategory, BuffProvider[]>();
        
        private Workshop _workshop;
        

        private void Awake()
        {
            _workshop = FindAnyObjectByType<Workshop>();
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

            _workshop.OnInteract += ActivateBuffs;
            _workshop.OnCancel += DeactivateBuffs;
        }

        private void DeactivateBuffs()
        { 
            foreach (var buffProvider in _buffProviders)
            {
                foreach (var buff in buffProvider.Value)
                {
                    buff.Deactivate();
                }
            }
        }

        private void ActivateBuffs()
        {
            foreach (var buffProvider in _buffProviders)
            {
                if (!doll.Buffs.ContainsKey(buffProvider.Key))
                {
                    foreach (var buff in buffProvider.Value)
                    {
                        buff.Activate();
                    }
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
            BuffProvider.OnClickEvent += Select;
        }

        private void OnDisable()
        {
            BuffProvider.OnClickEvent -= Select;
        }
    }
}