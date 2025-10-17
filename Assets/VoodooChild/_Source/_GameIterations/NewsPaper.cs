using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VoodooChild._Source.Orders;

namespace VoodooChild._Source._GameIterations
{
    public class NewsPaper : MonoBehaviour
    {
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private NewsPaperProvider providerPrefab;
        
        private LinkedList<string> results = new LinkedList<string>();

        private void OnEnable()
        {
            OrderResult.OnComplete += Add;
        }

        private void OnDisable()
        {
            OrderResult.OnComplete -= Add;
        }

        public void Add(OrderResultSO result)
        {
            results.AddLast(result.Description);
        }

        public void GenerateNewsPaper()
        {
            var newsPaper = Instantiate(providerPrefab, spawnPoint.position, spawnPoint.rotation);
            newsPaper.Set(results.ToArray());
            results.Clear();
        }
    }
}