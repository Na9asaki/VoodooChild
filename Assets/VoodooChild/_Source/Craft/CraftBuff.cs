namespace VoodooChild._Source.Craft
{
    public class CraftBuff
    {
        public BuffCraftSo Source { get; private set; }
        
        public CraftBuff(BuffCraftSo craftSo)
        {
            Source = craftSo;
        }
    }
}