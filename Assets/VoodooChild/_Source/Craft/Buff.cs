using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft
{
    public class Buff
    {
        public BuffCategory Category { get; private set; }
        public float Points { get; private set; }
        public BuffSO Source { get; private set; }
        public ICraftAffect Affect { get; private set; } 
        
        public Buff(BuffSO so)
        {
            Category = so.Category;
            Points = so.Points;
            Affect = so.Affect;
            Source = so;
        }
    }
}