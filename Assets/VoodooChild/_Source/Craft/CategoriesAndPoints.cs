using System;
using UnityEngine;

namespace VoodooChild._Source.Craft
{
    [Serializable]
    public struct CategoriesAndPoints
    {
        [Range(-1, 1)] public float Points;
        public BuffCategory Category;
    }
}