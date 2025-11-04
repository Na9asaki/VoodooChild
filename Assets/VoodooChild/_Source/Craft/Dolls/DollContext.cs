using System.Collections.Generic;
using UnityEngine;

namespace VoodooChild._Source.Craft.Dolls
{
    public class DollContext
    {
        public LinkedList<CraftBuff> Buffs { get; set; }
        public DollVectorResult VectorResult { get; set; }
        public float HeatPoints { get; set; }
        public DollCraftModel Doll { get; set; }

        public void Reset()
        {
            VectorResult.Reset();
        }

        public void Dispose()
        {
            Reset();
            Buffs.Clear();
            HeatPoints = 0;
        }
#if UNITY_EDITOR
        public void View()
        {
            string str = "";
            foreach (var value in VectorResult.SnapshotVector)
            {
                str += value.Value + " ";
            }
            Debug.Log(str);
        }
    }
#endif
}