using UnityEngine;
using VoodooChild._Source.Orders;
using VoodooChild._Source.Tutorials;

namespace VoodooChild._Source._GameIterations
{
    public class Boostrap : MonoBehaviour
    {
        [SerializeField] private OrderSystem orderSystem;
        [SerializeField] private Tutorial tutorial;
        
        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            if (PlayerPrefs.GetInt("Tutorial", 0) == 1)
            {
                tutorial.Complete();
                orderSystem.GiveOrder();
            }
            else
            {
                tutorial.Launch();
            }
        }
    }
}