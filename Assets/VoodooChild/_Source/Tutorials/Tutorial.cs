using UnityEngine;
using UnityEngine.Events;
using VoodooChild._Source._GameIterations;
using VoodooChild._Source.AbstractClasses;
using VoodooChild._Source.Craft;
using VoodooChild._Source.Orders;
using VoodooChild._Source.PlayerInteractions;

namespace VoodooChild._Source.Tutorials
{
    public class Tutorial : MonoBehaviour
    {
        [SerializeField] private Subtitles subtitles;
        [SerializeField] private string[] phrases;
        [SerializeField] private PlayerController player;

        [SerializeField] private GameObject[] negativeBuffs;
        [SerializeField] private ObjectProvider order;
        [SerializeField] private ObjectProvider workshop;
        [SerializeField] private BuffProvider[] buffs;
        [SerializeField] private ObjectProvider doll;
        [SerializeField] private ObjectProvider importantOrder;
        [SerializeField] private ObjectProvider watch;
        [SerializeField] private ObjectProvider paper;
        
        [SerializeField] private OrderSystem orderSystem;

        private int _currentBuff = 0;
        
        public UnityEvent OnOrdersCompleted;
        public UnityEvent OnTutorialCompleted;
        public UnityEvent OnNewsPaperShowed;

        private void Subscribe()
        {
            order.OnInteract += ActivateOrder;
            workshop.OnInteract += ActivateWorkshop;
            BuffProvider.OnClickEvent += ActivateBuff;
            OrderResult.OnComplete += ActivateDoll;
            importantOrder.OnInteract += ActivateImportantOrder;
            watch.OnInteract += ActivateWatch;
            paper.OnInteract += ActivateNewsPaper;
        }

        private void Unsubscribe()
        {
            order.OnInteract -= ActivateOrder;
            workshop.OnInteract -= ActivateWorkshop;
            BuffProvider.OnClickEvent -= ActivateBuff;
            OrderResult.OnComplete -= ActivateDoll;
            importantOrder.OnInteract -= ActivateImportantOrder;
            watch.OnInteract -= ActivateWatch;
            paper.OnInteract -= ActivateNewsPaper;
        }

        public void Complete()
        {
            Destroy(order.gameObject);
            Destroy(importantOrder.gameObject);
            Destroy(paper.gameObject);
        }

        public void Launch()
        {
            PlayerPrefs.SetInt("Tutorial", 1);
            PlayerPrefs.Save();
            
            Subscribe();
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
            paper.Deactivate();
            Next(0);
        }

        public void ActivateOrder()
        {
            order.Deactivate();
            workshop.Activate();
            Next(1);
        }

        public void ActivateWorkshop()
        {
            player.enabled = false;
            foreach (var buff in buffs)
            {
                buff.Activate();
            }
            Next(2);
        }

        public void ActivateBuff(BuffProvider buffProvider = null)
        {
            _currentBuff++;
            if (_currentBuff >= buffs.Length)
            {
                foreach (var buff in buffs)
                {
                    buff.Deactivate();
                }
                player.enabled = true;
                workshop.Deactivate();
                doll.Activate();
                Next(3);
            }
        }

        public void ActivateDoll(OrderResultSO orderResult)
        {
            doll.Deactivate();
            OnOrdersCompleted?.Invoke();
            (paper as NewsPaperProvider)?.Set(new string[] {orderResult.Description});
            paper.gameObject.SetActive(true);
            paper.Activate();
            Next(4);
        }

        public void ActivateNewsPaper()
        {
            paper.Deactivate();
            importantOrder.gameObject.SetActive(true);
            OnNewsPaperShowed?.Invoke();
            Next(5);
        }

        public void ActivateImportantOrder()
        {
            importantOrder.Deactivate();
            watch.Activate();
            Next(6);
        }

        public void ActivateWatch()
        {
            OnTutorialCompleted?.Invoke();
            foreach (var negativeBuff in negativeBuffs)
            {
                negativeBuff.SetActive(true);
            }
            Destroy(order.gameObject);
            workshop.Deactivate();
            doll.Deactivate();
            Destroy(importantOrder.gameObject);
            Destroy(paper.gameObject);
            watch.Activate();
            Next(7);
            Next(8);
            Unsubscribe();
        }

        public void Next(int index)
        {
            subtitles.Show(phrases[index]);
        }
    }
}