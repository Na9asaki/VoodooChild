using UnityEngine;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.Craft
{
    public class BuffSelection : MonoBehaviour
    {
        [SerializeField] private DollView dollView;
        [SerializeField] private Doll doll;
        
        private BuffProvider[] _buffProviders;
        
        private Workshop _workshop;
        

        private void Awake()
        {
            _workshop = FindAnyObjectByType<Workshop>();
            _buffProviders = FindObjectsByType<BuffProvider>(FindObjectsSortMode.InstanceID);

            _workshop.OnInteract += ActivateBuffs;
            _workshop.OnCancel += DeactivateBuffs;
        }

        private void DeactivateBuffs()
        { 
            foreach (var buffProvider in _buffProviders)
            {
                buffProvider.Deactivate();
            }
        }

        private void ActivateBuffs()
        {
            foreach (var buffProvider in _buffProviders)
            {
                buffProvider.Activate();
            }
        }

        private void Select(BuffProvider buffProvider)
        {
            var example = Instantiate(buffProvider);
            dollView.TryPlace(buffProvider, example.transform);
            doll.Add(new Buff(buffProvider.BuffSo));
            buffProvider.OnInteract += () => Remove(buffProvider);
        }

        private void Remove(BuffProvider buffProvider)
        {
            dollView.Remove(buffProvider);
            doll.Remove(buffProvider.BuffSo);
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