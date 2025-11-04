using System;
using System.Collections.Generic;
using UnityEngine;
using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft
{
    [CreateAssetMenu(menuName = "VoodooChild/Settings/BuffRegistry", fileName = "BuffRegistry")]
    public class BuffEffectsRegistry : ScriptableObject
    {
        [Serializable]
        public struct BuffMatrix
        {
            public ScriptableObject owner;
            public BuffCraftSo affected;
        }
        [field: SerializeField] public BuffCraftSo[] CraftSos { get; private set; }
        [field: SerializeField] public BuffMatrix[] MatrixSos { get; private set; }

        private Dictionary<IAffectsContainer, List<BuffCraftSo>> _matrix;

        public Dictionary<IAffectsContainer, List<BuffCraftSo>> Matrix
        {
            get
            {
                if (_matrix == null)
                {
                    BuildMatrix();
                }

                return _matrix;
            }
        }

        private void BuildMatrix()
        {
            _matrix = new Dictionary<IAffectsContainer, List<BuffCraftSo>>();
            foreach (var buffMatrix in MatrixSos)
            {
                var affectsContainer =  buffMatrix.owner as IAffectsContainer;
                if (affectsContainer == null) continue;
                if (!_matrix.ContainsKey(affectsContainer))
                {
                    _matrix[affectsContainer] = new List<BuffCraftSo>();
                }
                _matrix[affectsContainer].Add(buffMatrix.affected);
            }
        }

        public int GetPriority(BuffCraftSo craftSo)
        {
            int index = 0;
            for (int i = 0; i < CraftSos.Length; i++)
            {
                if (CraftSos[i] == craftSo)
                {
                    index = i;
                    break;
                }
            }

            return index;
        }
    }
}