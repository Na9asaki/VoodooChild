using VoodooChild._Source.Craft;

namespace VoodooChild._Source.GameUI
{
    public interface IDescribable
    {
        public string Name { get; }
        public string Description { get; }
        public BuffCategory[] Categories { get; }
        public float[] Points { get; }
        public float HeatPoints { get; }
    }
}