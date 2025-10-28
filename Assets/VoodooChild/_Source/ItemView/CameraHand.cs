using UnityEngine;

namespace VoodooChild._Source.ItemView
{
    public class CameraHand : MonoBehaviour
    {
        [SerializeField] private Transform handPoint;

        private Transform _currentItem;

        public void PickUp(Transform item)
        {
            _currentItem = item;
            item.SetParent(handPoint);
            item.localPosition = Vector3.zero;
            item.localRotation = Quaternion.identity;
        }

        public void PickDown(Transform place)
        {
            _currentItem.SetParent(place);
            _currentItem.localPosition = Vector3.zero;
            _currentItem.localRotation = Quaternion.identity;
        }
    }
}