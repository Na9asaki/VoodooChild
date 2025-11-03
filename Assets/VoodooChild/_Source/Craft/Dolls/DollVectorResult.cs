using System;
using UnityEngine;
using VoodooChild._Source.Craft.StaticClasses;

namespace VoodooChild._Source.Craft.Dolls
{
    public class DollVectorResult
    {
        public ReactiveProperty<float>[] CurrentVector { get; private set; }
        
        public event Action<BuffCategory, float> OnValueChanged;
        
        public DollVectorResult()
        {
            CurrentVector = new ReactiveProperty<float>[Enum.GetValues(typeof(BuffCategory)).Length];
            for (var i = 0; i < CurrentVector.Length; i++)
            {
                CurrentVector[i] = new ReactiveProperty<float>(0, 0);
            }
        }

        public float[] ToArray()
        {
            var result = new float[CurrentVector.Length];
            for (var i = 0; i < CurrentVector.Length; i++)
            {
                result[i] = CurrentVector[i].Value;
            }
            return result;
        }

        public float Get(int coeffitientIndex) => CurrentVector[coeffitientIndex].Value;
        public float Get(BuffCategory category) => CurrentVector[(int)category].Value;
        public void Set(int coeffitientIndex, float value)
        {
            CurrentVector[coeffitientIndex].Set((value - CraftPointsConstraints.CategoryMinValues) 
                / (CraftPointsConstraints.CategoryMaxValues - CraftPointsConstraints.CategoryMinValues));
            OnValueChanged?.Invoke((BuffCategory) coeffitientIndex, CurrentVector[coeffitientIndex].Value);
        }

        public void Set(BuffCategory category, float value)
        {
            Set((int)category, value);
        }

        public void Reset()
        {
            for (int i = 0; i < CurrentVector.Length; i++)
            {
                CurrentVector[i].Set((-CraftPointsConstraints.CategoryMinValues) 
                                     / (CraftPointsConstraints.CategoryMaxValues - CraftPointsConstraints.CategoryMinValues));
                OnValueChanged?.Invoke((BuffCategory) i, CurrentVector[i].Value);
            }
        }
    }
}