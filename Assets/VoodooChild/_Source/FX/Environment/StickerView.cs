using UnityEngine;
using Random = UnityEngine.Random;

namespace VoodooChild._Source.FX.Environment
{
    public class StickerView : MonoBehaviour
    {
        [SerializeField] private int maxTextureIndex;
        [SerializeField] private int maxStickerTypeIndex;
        [SerializeField] private string textureIndexName;
        [SerializeField] private string stickerTypeName;
        
        private MeshRenderer _meshRenderer;
        private MaterialPropertyBlock _materialPropertyBlock;
        
        private void Awake()
        {
            _meshRenderer = GetComponentInChildren<MeshRenderer>();
            _materialPropertyBlock = new MaterialPropertyBlock();
            
            _meshRenderer.GetPropertyBlock(_materialPropertyBlock);
            _materialPropertyBlock.SetInt(textureIndexName, Random.Range(0, maxTextureIndex));
            _materialPropertyBlock.SetInt(stickerTypeName, Random.Range(0, maxStickerTypeIndex));
            _meshRenderer.SetPropertyBlock(_materialPropertyBlock);
        }
    }
}