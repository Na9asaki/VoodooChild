using UnityEngine;
using VoodooChild._Source.Craft.StaticClasses;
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
            
            if (RuntimeFlagsStorage.GetIntBy(RuntimeFlagsStorage.TutorialCompletedKey) == RuntimeFlagsStorage.TutorialCompletedValue)
            {
                orderSystem.GiveOrder();
            }
            else
            {
                orderSystem.PlayTest();
                orderSystem.GiveOrder();
                tutorial.Launch();
            }
            
        }
    }
}