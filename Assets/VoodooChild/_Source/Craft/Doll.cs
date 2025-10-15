using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.ItemView;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.Craft
{
    public class Doll : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameObject[] actions;
        
        private CameraFocus _cameraFocus;
        public Dictionary<BuffCategory, Buff> Buffs { get; private set; } = new Dictionary<BuffCategory, Buff>();

        private void Awake()
        {
            _cameraFocus = FindAnyObjectByType<CameraFocus>();
        }

        public void Add(Buff buff)
        {
            Buffs.Add(buff.Category, buff);
        }

        public void Dispose()
        {
            Buffs.Clear();
        }

        public void Interact()
        {
            foreach (var action in actions)
            {
                action.SetActive(true);
            }
            _cameraFocus.Place(transform);
        }

        public void Cancel()
        {
            foreach (var action in actions)
            {
                action.SetActive(false);
            }
            _cameraFocus.Remove();
        }
    }
}