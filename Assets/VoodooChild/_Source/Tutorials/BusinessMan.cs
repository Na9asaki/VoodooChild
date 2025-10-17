using System;
using UnityEngine;

namespace VoodooChild._Source.Tutorials
{
    public class BusinessMan : MonoBehaviour
    {
        [SerializeField] private Transform endPoint1;
        [SerializeField] private Transform endPoint2;
        
        [SerializeField] private Transform businessMan1;
        [SerializeField] private Transform businessMan2;

        [SerializeField] private Animator man1;
        [SerializeField] private Animator man2;
        [SerializeField] private float speed;

        private bool _isActive = false;
        
        public void Walk()
        {
            _isActive = true;
            man1.SetTrigger("Walk");
            man2.SetTrigger("Walk");
        }

        private void Update()
        {
            if (!_isActive) return;
            
            businessMan1.position = Vector3.MoveTowards(businessMan1.position, endPoint1.position, speed * Time.deltaTime);
            businessMan2.position = Vector3.MoveTowards(businessMan2.position, endPoint2.position, speed * Time.deltaTime);
            if (businessMan1.position == endPoint1.position &&  businessMan2.position == endPoint2.position)
            {
                man1.SetTrigger("Idle");
                man2.SetTrigger("Idle");
                _isActive = false;
            }
        }
    }
}