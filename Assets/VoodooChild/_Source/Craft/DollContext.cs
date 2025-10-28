using System.Collections.Generic;

namespace VoodooChild._Source.Craft
{
    public class DollContext
    {
        public List<CraftBuff> Buffs { get; set; }
        public float[] Coefficients { get; set; }
        public float HeatPoints { get; set; }
    }
}