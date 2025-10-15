namespace VoodooChild._Source.Craft
{
    public class Buff
    {
        public float Points { get; private set; }
        public BuffCategory Category { get; private set; }

        public Buff(BuffSO so)
        {
            Points = so.Points;
            Category = so.Category;
        }
    }
}