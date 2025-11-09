using System;
using UnityEngine;

namespace VoodooChild._Source.FX.Doll
{
    public class RagdollView : MonoBehaviour
    {
        [SerializeField] private Transform body;
        private Rigidbody[] _rigidbodies;
        
        private Vector3[] _localBonesPositions;
        private Quaternion[] _localBonesRotations;

        private void Awake()
        { 
            _rigidbodies = body.GetComponentsInChildren<Rigidbody>();
            
            _localBonesPositions = new Vector3[_rigidbodies.Length];
            _localBonesRotations = new Quaternion[_rigidbodies.Length];

            for (int i = 0; i < _rigidbodies.Length; i++)
            {
                _localBonesPositions[i] = _rigidbodies[i].transform.localPosition;
                _localBonesRotations[i] = _rigidbodies[i].transform.localRotation;
            }
            
            SetActive(false);
        }

        public void SetActive(bool active)
        {
            for (int i = 0; i < _rigidbodies.Length; i++)
            {
                if (_rigidbodies[i].transform == body) continue;
                _rigidbodies[i].isKinematic = !active;

                if (!active)
                {
                    _rigidbodies[i].transform.localPosition = _localBonesPositions[i];
                    _rigidbodies[i].transform.localRotation = _localBonesRotations[i];
                }
            }
        }
    }
}