using UnityEngine;

namespace VoodooChild._Source.Craft.View
{
    public class BuffProviderView : MonoBehaviour
    {
        [SerializeField] private string activateParameter = "_IsActive";
        [SerializeField] private float turnOnValue = 1;
        [SerializeField] private float turnOffValue = 0;
        private MeshRenderer _meshRenderer;

        private void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
        }

        public void Show()
        {
            _meshRenderer.material.SetFloat(activateParameter, turnOnValue);
        }

        public void Hide()
        {
            _meshRenderer.material.SetFloat(activateParameter, turnOffValue);
        }
    }
}