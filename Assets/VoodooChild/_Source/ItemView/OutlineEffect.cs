using UnityEngine;

namespace VoodooChild._Source.ItemView
{
    public class OutlineEffect : MonoBehaviour
    {
        [SerializeField] private MeshRenderer[] meshRenderer;

        private MaterialPropertyBlock _materialPropertyBlock;

        private void Awake()
        {
            _materialPropertyBlock = new MaterialPropertyBlock();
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