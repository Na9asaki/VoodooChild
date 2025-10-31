using VoodooChild._Source.Craft.AbstractClasses;

namespace VoodooChild._Source.Craft
{
    public class BuffProvider : CraftItemProvider<BuffCraftSo, BuffAffectScriptableObject>
    {
        public bool IsPlaced { get; private set; }

        public void Place()
        {
            IsPlaced = true;
        }

        public override void OnClick()
        {
            if (!IsPlaced)
            {
                ClickTriggered();
            }
        }
    }
}