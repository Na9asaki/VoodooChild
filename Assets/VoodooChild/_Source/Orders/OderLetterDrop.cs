using UnityEngine;

namespace VoodooChild._Source.Orders
{
    public class OderLetterDrop : MonoBehaviour
    {
        public void Drop()
        {
            GetComponentInChildren<OrderProvider>().transform.SetParent(null);
        }
    }
}