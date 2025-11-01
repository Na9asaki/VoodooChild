using System;
using UnityEngine;
using VoodooChild._Source.Craft;

namespace VoodooChild._Source.GameUI
{
    public class CraftResultView : MonoBehaviour
    {
        [SerializeField] private Doll doll;
        [SerializeField] private PentagonUI pentagon;

        private void Start()
        {
            doll.Model._ctx.VectorResult.OnValueChanged += OnChangeView;
        }

        private void OnChangeView(BuffCategory category, float value)
        {
            pentagon.values[(int)category] = value;
        }
    }
}