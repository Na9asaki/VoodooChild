using System;
using System.Collections.Generic;
using UnityEngine;

namespace VoodooChild._Source.Craft
{
    public class DollView : MonoBehaviour
    {
        private List<GameObject> _views = new List<GameObject>();
        
        [Serializable]
        public struct DollPart
        {
            public Transform part;
            public BuffCategory category;
        }
        
        [SerializeField] private DollPart[] dollParts;
        
        private Dictionary<BuffCategory, Transform> _categories = new Dictionary<BuffCategory, Transform>();

        private void Awake()
        {
            foreach (var dollPart in dollParts)
            {
                _categories.Add(dollPart.category, dollPart.part);
            }
        }

        public void Place(BuffCategory category, Transform obj)
        {
            obj.transform.position = _categories[category].position;
            obj.transform.rotation = _categories[category].rotation;
            Destroy(obj.GetComponent<BuffProvider>());
            _views.Add(obj.gameObject);
        }

        public void Clear()
        {
            foreach (var obj in _views)
            {
                Destroy(obj);
            }
        }
    }
}