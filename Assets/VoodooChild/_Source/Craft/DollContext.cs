using System.Collections.Generic;
using UnityEngine;

namespace VoodooChild._Source.Craft
{
    public class DollContext
    {
        public List<CraftBuff> Buffs { get; set; }
        public DollVectorResult VectorResult { get; set; }
        public float HeatPoints { get; set; }
        public DollCraftModel Doll { get; set; }

        public void Reset()
        {
            for (int i = 0; i < VectorResult.CurrentVector.Length; i++)
            {
                VectorResult.Set(i, 0);
            }
        }

        public void View()
        {
            string str = "";
            foreach (var value in VectorResult.CurrentVector)
            {
                str += value.ToString() + " ";
            }
            Debug.Log(str);
        }
    }
}