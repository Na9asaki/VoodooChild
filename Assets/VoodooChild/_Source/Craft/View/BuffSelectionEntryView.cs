using System;
using System.Collections;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source.Craft.View
{
    public class BuffSelectionEntryView : MonoBehaviour
    {
        [SerializeField] private ConcreteItemProvider trigger;
        [Header("Fogs")]
        [SerializeField] private float fadeDuration = 0.3f;
        [SerializeField] private Vector2 limitValues;
        [SerializeField] private string shaderParameterName;
        [Header("Drawers")]
        [SerializeField] private Transform drawerRoot;
        [SerializeField] private float moveDuration = 0.5f;
        [SerializeField] private float delta = 1f;
        
        private Renderer[] _renderers;
        private MaterialPropertyBlock _fogProperties;

        private void Awake()
        {
            _renderers = GetComponentsInChildren<MeshRenderer>();

            _fogProperties = new MaterialPropertyBlock();
            foreach (var renderer in _renderers)
            {
                renderer.GetPropertyBlock(_fogProperties);
                _fogProperties.SetFloat(shaderParameterName, 1);
                renderer.SetPropertyBlock(_fogProperties);
            }
            
            trigger.OnInteract += Show;
        }

        private void OnDestroy()
        {
            StopAllCoroutines();
            trigger.OnInteract -= Show;
        }

        private IEnumerator ShowingRoutine(bool isShow)
        {
            float fogT = 0;
            float drawerT = 0;
            
            float fadeTarget = isShow ? limitValues.x : limitValues.y;
            float moveDirection = isShow ? 1f : -1f;
            Vector3 endPosition = drawerRoot.position + drawerRoot.right * moveDirection * delta;
            _renderers[0].GetPropertyBlock(_fogProperties);
            float startFadeValue = _fogProperties.GetFloat(shaderParameterName);
            Debug.Log($"startFadeValue: {startFadeValue}  endFade: {fadeTarget}");
            Vector3 startPosition = drawerRoot.position;

            while (fogT < fadeDuration || drawerT < moveDuration)
            {
                fogT += Time.deltaTime;
                drawerT += Time.deltaTime;

                foreach (var renderer in _renderers)
                {
                    renderer.GetPropertyBlock(_fogProperties);
                    _fogProperties.SetFloat(shaderParameterName, Mathf.Lerp(startFadeValue, fadeTarget, fogT /  fadeDuration));
                    renderer.SetPropertyBlock(_fogProperties);
                }
                drawerRoot.position = Vector3.Lerp(startPosition, endPosition, drawerT / moveDuration);
                
                yield return null;
            }
        }

        public void Show()
        {
            StartCoroutine(ShowingRoutine(true));
        }

        public void Hide()
        {
            StartCoroutine(ShowingRoutine(false));
        }
    }
}