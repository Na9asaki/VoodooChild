using UnityEngine;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.Craft;
using VoodooChild._Source.Orders;

namespace VoodooChild._Source.Tutorials
{
    public class Tutorial : MonoBehaviour
    {
        [SerializeField] private Subtitles subtitles;
        [SerializeField] private string[] phrases;

        [SerializeField] private GameObject[] negativeBuffs;
        [SerializeField] private ObjectProvider order;
        [SerializeField] private ObjectProvider workshop;
        [SerializeField] private BuffProvider[] buffs;
        [SerializeField] private ObjectProvider doll;
        [SerializeField] private ObjectProvider importantOrder;
        [SerializeField] private ObjectProvider watch;
        [SerializeField] private ObjectProvider paper;
        
        [SerializeField] private OrderSystem orderSystem;

        private int _phraseIndex = 0;
        private int _currentBuff = 0;

        private void Start()
        {
            order.OnInteract += ActivateOrder;
            workshop.OnInteract += ActivateWorkshop;
            BuffProvider.OnClick += ActivateBuff;
            doll.OnInteract += ActivateDoll;
            importantOrder.OnInteract += ActivateImportantOrder;
            watch.OnInteract += ActivateWatch;
            paper.OnInteract += ActivateNewsPaper;
        }

        public void Launch()
        {
            orderSystem.GiveTestOrder();
            foreach (var negativeBuff in negativeBuffs)
            {
                negativeBuff.SetActive(false);
            }

            foreach (var buff in buffs)
            {
                buff.Deactivate();
            }
            order.Activate();
            workshop.Deactivate();
            doll.Deactivate();
            importantOrder.gameObject.SetActive(false);
            watch.Deactivate();
        }

        public void ActivateOrder()
        {
            workshop.Activate();
            Next();
        }

        public void ActivateWorkshop()
        {
            ActivateBuff();
        }

        public void ActivateBuff(BuffProvider buffProvider = null)
        {
            Debug.Log($"Activate buff {_currentBuff} | {buffs.Length}");
            if (_currentBuff >= buffs.Length)
            {
                foreach (var buff in buffs)
                {
                    buff.Deactivate();
                }
                doll.Activate();
            }
            else
            {
                if (_currentBuff - 1 >= 0)
                {
                    buffs[_currentBuff - 1].Deactivate();
                }
                buffs[_currentBuff].Activate();
                Debug.Log(buffs[_currentBuff].name);
                _currentBuff++;
            }
        }

        public void ActivateDoll()
        {
            paper.gameObject.SetActive(true);
        }

        public void ActivateNewsPaper()
        {
            importantOrder.gameObject.SetActive(true);
        }

        public void ActivateImportantOrder()
        {
            watch.Activate();
        }

        public void ActivateWatch()
        {
            foreach (var negativeBuff in negativeBuffs)
            {
                negativeBuff.SetActive(true);
            }
            Destroy(order.gameObject);
            workshop.Activate();
            doll.Activate();
            Destroy(importantOrder.gameObject);
            watch.Activate();
        }

        public void Next()
        {
            //subtitles.Show(phrases[_phraseIndex]);
            _phraseIndex++;
        }
    }
}