using System;
using System.Linq;
using UnityEngine;
using VoodooChild._Source.AbstractClasses;

namespace VoodooChild._Source.ItemView
{
    [RequireComponent(typeof(AbstractObjectProvider))]
    public class OutlineEffect : MonoBehaviour
    {
        [SerializeField] private MeshRenderer[] meshRenderer;
        [SerializeField] private bool canFindRenderersInChildrenAndParent = false;

        private AbstractObjectProvider _abstractObjectProvider;
        private MaterialPropertyBlock _materialPropertyBlock;

        private void Awake()
        {
            _abstractObjectProvider = GetComponent<AbstractObjectProvider>();
            _materialPropertyBlock = new MaterialPropertyBlock();
        }

        private void Start()
        {
            _abstractObjectProvider.OnEntered += Show;
            _abstractObjectProvider.OnExited += Hide;
            if (canFindRenderersInChildrenAndParent)
            {
                var result = GetComponentsInChildren<MeshRenderer>();
                MeshRenderer[] parentResult = null;
                if (transform.parent != null)
                {
                    Debug.Log("parent is null");
                    parentResult = transform.parent.GetComponentsInChildren<MeshRenderer>();
                }
                if (parentResult != null) meshRenderer = result.Concat(parentResult).ToArray();
            }
        }

        private void OnDisable()
        {
            _abstractObjectProvider.OnEntered -= Show;
            _abstractObjectProvider.OnExited -= Hide;
        }

        public void Show()
        {
            for (int i = 0; i < meshRenderer.Length; i++)
            {
                meshRenderer[i].GetPropertyBlock(_materialPropertyBlock);
                _materialPropertyBlock.SetFloat("_Fresnel_Multiplier", 1);
                meshRenderer[i].SetPropertyBlock(_materialPropertyBlock);
            }
        }

        public void Hide()
        {
            for (int i = 0; i < meshRenderer.Length; i++)
            {
                meshRenderer[i].GetPropertyBlock(_materialPropertyBlock);
                _materialPropertyBlock.SetFloat("_Fresnel_Multiplier", 0);
                meshRenderer[i].SetPropertyBlock(_materialPropertyBlock);
            }
        }
    }
}