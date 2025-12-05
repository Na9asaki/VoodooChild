using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.Orders;

namespace VoodooChild._Source.Craft.Dolls
{
    public class DollView : MonoBehaviour
    {
        [Serializable]
        public struct DollPart
        {
            public Transform mountingPoint;
            public BuffPlacement placement;
        }
        [SerializeField] private float timeToSet = 0.5f;
        [SerializeField] private float placeDelta = 1f;
        [SerializeField] private List<DollPart> dollParts;
        [SerializeField] private Renderer[] meshRenderers;
        [SerializeField] private string shaderDissolveProgressParameter;
        [SerializeField] private float dissolveDuration = 1f;
        
        private List<GameObject> _views = new List<GameObject>();
        
        public IReadOnlyList<GameObject> Views => _views;
        
        private Dictionary<BuffPlacement, Dictionary<Transform, BuffProvider>> _buffProviders = 
            new Dictionary<BuffPlacement, Dictionary<Transform, BuffProvider>>();
        
        private Material _dissolveMaterial;
        private MaterialPropertyBlock _materialPropertyBlock;

        private void Awake()
        {
            foreach (var dollPart in dollParts)
            {
                if (!_buffProviders.ContainsKey(dollPart.placement))
                {
                    _buffProviders[dollPart.placement] = new Dictionary<Transform, BuffProvider>();
                }
                _buffProviders[dollPart.placement][dollPart.mountingPoint] = null;
                
                _materialPropertyBlock = new MaterialPropertyBlock();
            }
        }

        public void SetOverlay()
        {
            foreach (var view in _views)
            {
                Debug.Log(view.name);
                view.GetComponentInChildren<Renderer>().gameObject.layer = LayerMask.NameToLayer("BuffOverlay");
            }
        }

        public void SetDefault()
        {
            foreach (var view in _views)
            {
                view.GetComponentInChildren<MeshRenderer>().gameObject.layer = LayerMask.NameToLayer("Default");
            }
        }

        private IEnumerator PlaceRoutine(Transform obj, Transform target)
        {
            float t = 0;
            obj.rotation = target.rotation;
            Vector3 startPos = target.position - target.forward * placeDelta;
            while (t <= timeToSet)
            {
                if (obj == null) yield break;
                obj.position = Vector3.Lerp(startPos, target.position, t / timeToSet);
                t += Time.deltaTime;
                yield return null;
            }
            obj.SetParent(target);
            obj.localPosition = Vector3.zero;
            obj.localRotation = Quaternion.identity;
        }

        private Transform GetFreeTransform(BuffPlacement placement, BuffProvider provider)
        {
            foreach (var value in _buffProviders[placement].Values)
            {
                if (value != null && value.CraftItemSO == provider.CraftItemSO) return null;
            }
            foreach (var mountings in _buffProviders[placement])
            {
                if (mountings.Value == null)
                {
                    return mountings.Key;
                }
            }
            return null;
        }

        public void Repaint(Color color)
        {
            foreach (var renderer in meshRenderers)
            {
                renderer.GetPropertyBlock(_materialPropertyBlock);
                _materialPropertyBlock.SetColor("_Color", color);
                renderer.SetPropertyBlock(_materialPropertyBlock);
            }
        }

        public void Place(BuffPlacement placement, BuffProvider provider)
        {
            var key = GetFreeTransform(placement, provider);
            _buffProviders[placement][key] = provider;
            StartCoroutine(PlaceRoutine(provider.transform, key));
            _views.Add(provider.gameObject);
        }

        public bool CanPlace(BuffProvider provider)
        {
            var freePlace = GetFreeTransform((provider.CraftItemSO).Placement, provider);
            if (freePlace == null) return false;
            return true;
        }

        public void Remove(BuffProvider provider)
        {
            foreach (var buffProvider in _buffProviders[(provider.CraftItemSO).Placement])
            {
                if (buffProvider.Value == provider)
                {
                    _views.Remove(provider.gameObject);
                    _buffProviders[(provider.CraftItemSO).Placement][buffProvider.Key] = null;
                    Destroy(provider.gameObject);
                    return;
                }
            }
        }

        private IEnumerator DissolveRoutine(float targetValue)
        {
            meshRenderers[0].GetPropertyBlock(_materialPropertyBlock);
            float startValue = _materialPropertyBlock.GetFloat(shaderDissolveProgressParameter);
            float t = 0;
            while (t < dissolveDuration)
            {
                float value =  Mathf.Lerp(startValue, targetValue, t / dissolveDuration);

                foreach (var renderer in meshRenderers)
                {
                    renderer.GetPropertyBlock(_materialPropertyBlock);
                    _materialPropertyBlock.SetFloat(shaderDissolveProgressParameter, value);
                    renderer.SetPropertyBlock(_materialPropertyBlock);
                }
                
                t += Time.deltaTime;
                yield return null;
            } 
        }

        private void ProgressDissolve(float value)
        {
            StartCoroutine(DissolveRoutine(value));
        }
        
        public void Show()
        {
            ProgressDissolve(-1);
        }

        public void Hide()
        {
            ProgressDissolve(1);
        }

        private void Dispose()
        {
            foreach (var obj in _views)
            {
                Destroy(obj);
            }
            _views.Clear();
        }

        private void OnEnable()
        {
            OrderResult.OnComplete += Dispose;
        }

        private void OnDisable()
        {
            OrderResult.OnComplete -= Dispose;
        }
    }
}