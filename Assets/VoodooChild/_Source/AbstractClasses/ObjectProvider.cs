using System;
using TMPro;
using UnityEngine;
using VoodooChild._Source.ItemView;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.AbstractClasses
{
    public abstract class ObjectProvider : AbstractObjectProvider, IFocusable
    {
        private MeshRenderer[] _renderers;
        private CameraFocus _cameraFocus;

        protected override void Awake()
        {
            base.Awake();
            _cameraFocus = FindAnyObjectByType<CameraFocus>();
            _renderers = GetComponentsInChildren<MeshRenderer>();
        }

        private void SetOverlay(GameObject go)
        {
            if (go.GetComponent<TMP_Text>())
                go.layer = LayerMask.NameToLayer("TextOverlay");
            else 
                go.layer = LayerMask.NameToLayer("Overlay");

            foreach (Transform tr in go.transform)
            {
                SetOverlay(tr.gameObject);
            }
        }

        private void SetDefault(GameObject go)
        {
            go.layer = LayerMask.NameToLayer("Default");

            foreach (Transform tr in go.transform)
            {
                SetOverlay(tr.gameObject);
            }
        }

        protected override void OnDestroy()
        {
            _cameraFocus.Remove();
            base.OnDestroy();
        }

        public override void Interact()
        {
            base.Interact();
            _cameraFocus.Place(transform);
            foreach (var renderer in _renderers)
            {
                SetOverlay(renderer.gameObject);
            }
        }

        public override void Cancel()
        {
            base.Cancel();
            _cameraFocus.Remove();
            foreach (var renderer in _renderers)
            {
                SetDefault(renderer.gameObject);
            }
        }
        
        public void OnFocusEnter()
        {
            
        }

        public void OnFocusExit()
        {
            
        }
    }
}