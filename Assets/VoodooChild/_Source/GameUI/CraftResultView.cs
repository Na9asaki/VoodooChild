using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.Craft;
using VoodooChild._Source.Craft.Dolls;
using VoodooChild._Source.Craft.StaticClasses;

namespace VoodooChild._Source.GameUI
{
    public class CraftResultView : MonoBehaviour
    {
        [SerializeField] private Doll doll;
        [SerializeField] private PentagonUI pentagon;
        [SerializeField] private float timeToChange = 1f;
        
        private Dictionary<BuffCategory, Coroutine> _categoriesCoroutines =
                new Dictionary<BuffCategory, Coroutine>();

        private IEnumerator ChangeRoutine(float start, float end, BuffCategory category)
        {
            float t = 0;
            while (t <= timeToChange)
            {
                t += Time.deltaTime;
                pentagon.values[(int)category] = Mathf.Lerp(start, end, t / timeToChange);
                yield return null;
            }
            pentagon.values[(int)category] = end;

            _categoriesCoroutines[category] = null;
        }
        
        private void Start()
        {
            doll.Model._ctx.VectorResult.OnValueChanged += OnChangeView;
            for (int i = 0; i < Enum.GetValues(typeof(BuffCategory)).Length; i++)
            {
                _categoriesCoroutines[(BuffCategory)i] = null;
            }
        }

        private void OnChangeView(BuffCategory category, float value)
        {
            if (_categoriesCoroutines[category] != null)
            {
                StopCoroutine(_categoriesCoroutines[category]);
            }

            _categoriesCoroutines[category] = StartCoroutine(ChangeRoutine(
                pentagon.values[(int)category], value, category));
        }

        private void OnDestroy()
        {
            StopAllCoroutines();
        }
    }
}