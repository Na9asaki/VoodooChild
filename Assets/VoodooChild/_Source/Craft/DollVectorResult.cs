using System;
using UnityEngine;

namespace VoodooChild._Source.Craft
{
    public class DollVectorResult
    {
        public float[] CurrentVector { get; private set; }
        
        public event Action<BuffCategory, float> OnValueChanged;
        
        public DollVectorResult()
        {
            CurrentVector = new float[Enum.GetValues(typeof(BuffCategory)).Length];
        }

        public float Get(int coeffitientIndex) => CurrentVector[coeffitientIndex];
        public float Get(BuffCategory category) => CurrentVector[(int)category];
        public void Set(int coeffitientIndex, float value)
        {
            
            CurrentVector[coeffitientIndex] = value;
            //if (value != 0)
                //Print();
            OnValueChanged?.Invoke((BuffCategory) coeffitientIndex, CurrentVector[coeffitientIndex]);
        }

        public void Set(BuffCategory category, float value)
        {
            Set((int)category, value);
        }

        private void Print()
        {
            string view = "";
            foreach (var value in CurrentVector)
            {
                view += $"{value} ";
            }
            Debug.Log(view);
        }
    }
}