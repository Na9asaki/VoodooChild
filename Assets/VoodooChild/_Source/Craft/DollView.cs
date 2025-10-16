using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VoodooChild._Source.Craft
{
    public class DollView : MonoBehaviour
    {
        [SerializeField] private float timeToSet = 0.5f;
        [SerializeField] private float placeDelta = 1f;

        [SerializeField] private Transform bowRoot;
        [SerializeField] private Transform pinRoot;
        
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

        private IEnumerator PlaceRoutine(Transform obj, Transform target)
        {
            float t = 0;
            obj.rotation = target.rotation;
            Vector3 startPos = target.position - target.forward * placeDelta;
            while (t <= timeToSet)
            {
                obj.position = Vector3.Lerp(startPos, target.position, t / timeToSet);
                t += Time.deltaTime;
                yield return null;
            }
            obj.SetParent(target);
        }

        public void PlaceAction(ActionModifier modifier, Transform action)
        {
            if (modifier == ActionModifier.Bow)
            {
                StartCoroutine(PlaceRoutine(action, bowRoot));
            }
            else
            {
                StartCoroutine(PlaceRoutine(action, pinRoot));
            }
            
        }

        public void Place(BuffCategory category, Transform obj)
        {
            StartCoroutine(PlaceRoutine(obj, _categories[category]));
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