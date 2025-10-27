using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.Orders;

namespace VoodooChild._Source.Craft
{
    public class Doll : ObjectProvider
    {
        [SerializeField] private GameObject[] actions;
        public Dictionary<BuffCategory, List<Buff>> Buffs { get; private set; } = new Dictionary<BuffCategory, List<Buff>>();

        private DollContext _ctx;

        public event Action OnBuffAdded;
        public event Action OnBuffRemoved;

        private void OnEnable()
        {
            OrderAction.OnAction += DeactivateActions;
        }

        private void DeactivateActions()
        {
        }

        public void Add(Buff buff)
        {
            if (!Buffs.ContainsKey(buff.Category))
            {
                Buffs[buff.Category] = new List<Buff>();
            }
            Buffs[buff.Category].Add(buff);
            buff.Affect?.Affect(_ctx);
            OnBuffAdded?.Invoke();
        }

        public void Remove(BuffSO so)
        {
            var element = Buffs[so.Category].FirstOrDefault(x => x.Source == so);
            Buffs[so.Category].Remove(element);
            OnBuffRemoved?.Invoke();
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