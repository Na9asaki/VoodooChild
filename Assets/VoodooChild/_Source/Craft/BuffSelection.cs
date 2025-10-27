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
            dollView.TryPlace(example, example.transform);
            doll.Add(new Buff(example.BuffSo));
            example.Place();
            example.OnInteract += () => Remove(example);
        }

        private void Remove(BuffProvider buffProvider)
        {
            Debug.Log(buffProvider.name);
            doll.Remove(buffProvider.BuffSo);
            dollView.Remove(buffProvider);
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