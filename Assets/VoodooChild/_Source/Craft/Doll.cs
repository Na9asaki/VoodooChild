using System;
using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.Orders;

namespace VoodooChild._Source.Craft
{
    public class Doll : ObjectProvider
    {
        [SerializeField] private GameObject[] actions;
        public Dictionary<BuffCategory, Buff> Buffs { get; private set; } = new Dictionary<BuffCategory, Buff>();

        public event Action OnBuffAdded;

        private void OnEnable()
        {
            OrderAction.OnAction += DeactivateActions;
        }

        private void DeactivateActions(ActionModifier modifier)
        {
            foreach (var action in actions)
            {
                action.GetComponent<Collider>().enabled = false;
            }
        }

        public void Add(Buff buff)
        {
            Buffs.Add(buff.Category, buff);
            OnBuffAdded?.Invoke();
        }

        public void Dispose()
        {
            Deactivate();
            Buffs.Clear();
        }

        public override void Interact()
        {
            foreach (var action in actions)
            {
                action.SetActive(true);
                action.GetComponent<Collider>().enabled = true;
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