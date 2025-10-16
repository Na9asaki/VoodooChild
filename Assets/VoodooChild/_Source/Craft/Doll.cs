using System;
using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source.Craft
{
    public class Doll : ObjectProvider
    {
        [SerializeField] private GameObject[] actions;
        public Dictionary<BuffCategory, Buff> Buffs { get; private set; } = new Dictionary<BuffCategory, Buff>();

        public event Action OnBuffAdded; 

        public void Add(Buff buff)
        {
            Buffs.Add(buff.Category, buff);
            OnBuffAdded?.Invoke();
        }

        public void Dispose()
        {
            Buffs.Clear();
        }

        public override void Interact()
        {
            foreach (var action in actions)
            {
                action.SetActive(true);
            }
            base.Interact();
        }

        public override void Cancel()
        {
            foreach (var action in actions)
            {
                action.SetActive(false);
            }
            base.Cancel();
        }
    }
}