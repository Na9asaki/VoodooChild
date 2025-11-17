using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using VoodooChild._Source.ItemView;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.AbstractClasses
{
    public abstract class ObjectProvider : AbstractObjectProvider, IFocusable
    {
        [SerializeField] private Renderer[] renderers;
        private CameraFocus _cameraFocus;

        protected override void Awake()
        {
            base.Awake();
            _cameraFocus = FindAnyObjectByType<CameraFocus>();
        }

        public void SetOverlay()
        {
            foreach (var renderer in renderers)
            {
                if (renderer.GetComponent<TMP_Text>())
                    renderer.gameObject.layer = LayerMask.NameToLayer("TextOverlay");
                else 
                    renderer.gameObject.layer = LayerMask.NameToLayer("Overlay");
            }
            
        }

        public void SetDefault()
        {
            foreach (var renderer in renderers)
            {
                renderer.gameObject.layer = LayerMask.NameToLayer("Default");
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
            if (renderers == null) return;
            SetOverlay();
        }

        public override void Cancel()
        {
            base.Cancel();
            _cameraFocus.Remove();
            if (renderers == null) return;
            SetDefault();
        }
        
        public void OnFocusEnter()
        {
            
        }

        public void OnFocusExit()
        {
            
        }
    }
}