using System;
using UnityEngine;

namespace VoodooChild._Source.ItemView
{
    public class OutlineEffect : MonoBehaviour
    {
        [SerializeField] private MeshRenderer[] _meshRenderer;

        private Material[] _material;

        private void Awake()
        {
            _material = new  Material[_meshRenderer.Length];
            for (int i = 0; i < _meshRenderer.Length; i++)
            {
                _material[i] = _meshRenderer[i].material;
            }
        }

        public void Show()
        {
            for (int i = 0; i < _material.Length; i++)
            {
                _material[i].SetFloat("_Fresnel_Multiplier", 1);
            }
        }

        public void Hide()
        {
            for (int i = 0; i < _material.Length; i++)
            {
                _material[i].SetFloat("_Fresnel_Multiplier", 0);
            }
        }
    }
}