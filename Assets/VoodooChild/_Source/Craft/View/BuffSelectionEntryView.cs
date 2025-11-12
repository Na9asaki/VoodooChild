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
        private Material _fogPlanes;

        private void Awake()
        {
            var planes = GetComponentsInChildren<MeshRenderer>();
            _fogPlanes = new Material(planes[0].sharedMaterial);

            foreach (var plane in planes)
            {
                plane.material = _fogPlanes;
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
            
            float startFadeValue = _fogPlanes.GetFloat(shaderParameterName);
            Vector3 startPosition = drawerRoot.position;

            while (fogT < fadeDuration || drawerT < moveDuration)
            {
                fogT += Time.deltaTime;
                drawerT += Time.deltaTime;
                
                _fogPlanes.SetFloat(shaderParameterName, Mathf.Lerp(startFadeValue, fadeTarget, fogT /  fadeDuration));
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