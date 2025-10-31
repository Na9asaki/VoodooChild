using System;

namespace VoodooChild._Source.Craft
{
    public class DollVectorResult
    {
        public float[] CurrentVector { get; private set; }
        
        public DollVectorResult()
        {
            CurrentVector = new float[Enum.GetValues(typeof(BuffCategory)).Length];
        }
    }
}