using System;
using UnityEngine;
using VoodooChild._Source.Craft.StaticClasses;

namespace VoodooChild._Source.Craft.Dolls
{
    public class DollVectorResult
    {
        public ReactiveProperty<float>[] CurrentVector { get; private set; }
        public ReactiveProperty<float>[] SnapshotVector { get; private set; }

        
        public event Action<BuffCategory, float> OnValueChanged;
        
        public DollVectorResult()
        {
            CurrentVector = new ReactiveProperty<float>[Enum.GetValues(typeof(BuffCategory)).Length];
            SnapshotVector = new ReactiveProperty<float>[Enum.GetValues(typeof(BuffCategory)).Length];
            for (var i = 0; i < CurrentVector.Length; i++)
            {
                CurrentVector[i] = new ReactiveProperty<float>(0, 0);
            }
            for (var i = 0; i < SnapshotVector.Length; i++)
            {
                SnapshotVector[i] = new ReactiveProperty<float>(0, 0);
            }
        }
        public float[] ToArray()
        {
            var result = new float[SnapshotVector.Length];
            for (var i = 0; i < SnapshotVector.Length; i++)
            {
                result[i] = SnapshotVector[i].Value;
            }
            return result;
        }

        public void MakeSnapshot(float[] oldValues)
        {
            for (int i = 0; i < oldValues.Length; i++)
            {
                SnapshotVector[i].Set(oldValues[i]);
                OnValueChanged?.Invoke((BuffCategory)i, SnapshotVector[i].Value);
            }
        }

        public float Get(int coeffitientIndex) => CurrentVector[coeffitientIndex].Value;
        public float Get(BuffCategory category) => CurrentVector[(int)category].Value;
        public void Set(int coeffitientIndex, float value)
        {
            CurrentVector[coeffitientIndex].Set(value);
        }

        public void SetSnapshot(int coeffitientIndex, float value)
        {
            SnapshotVector[coeffitientIndex].Set(value);
            Debug.Log($"value: {value} | {(SnapshotVector[coeffitientIndex].Value - CraftPointsConstraints.CategoryMinValues) / (CraftPointsConstraints.CategoryMaxValues - CraftPointsConstraints.CategoryMinValues)}");
            OnValueChanged?.Invoke((BuffCategory)coeffitientIndex, 
                (SnapshotVector[coeffitientIndex].Value - CraftPointsConstraints.CategoryMinValues) 
                / (CraftPointsConstraints.CategoryMaxValues - CraftPointsConstraints.CategoryMinValues));
        }

        public void Set(BuffCategory category, float value)
        {
            Set((int)category, value);
        }

        public void Reset()
        {
            for (int i = 0; i < CurrentVector.Length; i++)
            {
                CurrentVector[i].Set(0);
                OnValueChanged?.Invoke((BuffCategory) i, CurrentVector[i].Value);
            }
        }
    }
}