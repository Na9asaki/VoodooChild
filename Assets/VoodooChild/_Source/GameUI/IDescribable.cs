using VoodooChild._Source.Craft;

namespace VoodooChild._Source.GameUI
{
    public interface IDescribable
    {
        public BuffCategory[] Categories { get; }
        public float[] Points { get; }
        public float HeatPoints { get; }
    }
}