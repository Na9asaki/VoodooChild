using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.Craft;
using VoodooChild._Source.Craft.Dolls;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.GameUI
{
    public class CraftResultView : MonoBehaviour
    {
        [SerializeField] private Canvas workshopUI;
        [SerializeField] private Doll doll;
        [SerializeField] private PentagonUI pentagon;
        [SerializeField] private float timeToChange = 1f;
        
        private Workshop _workshop;
        
        private Dictionary<BuffCategory, Coroutine> _categoriesCoroutines =
                new Dictionary<BuffCategory, Coroutine>();

        private void Show()
        {
            workshopUI.gameObject.SetActive(true);
        }

        private void Hide()
        {
            workshopUI.gameObject.SetActive(false);
        }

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

            _workshop = FindAnyObjectByType<Workshop>();
            _workshop.OnInteract += Show;
            _workshop.OnCancel += Hide;
            Hide();
        }

        private void OnChangeView(BuffCategory category, float value)
        {
            if (!gameObject.activeSelf)
            {
                pentagon.values[(int)category] = value;
                return;
            }
            
            if (_categoriesCoroutines[category] != null)
            {
                StopCoroutine(_categoriesCoroutines[category]);
            }

            _categoriesCoroutines[category] = StartCoroutine(ChangeRoutine(
                pentagon.values[(int)category], value, category));
        }

        public void Reset()
        {
            for (int i = 0; i < Enum.GetValues(typeof(BuffCategory)).Length; i++)
            {
                pentagon.values[(int)(BuffCategory)i] = 0.5f;
            }
        }

        private void OnDestroy()
        {
            _workshop.OnInteract -= Show;
            _workshop.OnCancel -= Hide;
            StopAllCoroutines();
        }
    }
}