using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.CraftItems;

namespace VoodooChild._Source.Craft
{
    public class MaterialProvider : CraftItemProvider<MaterialCraftSo, MaterialAffectScriptableObject>
    {
        public override void OnClick()
        {
            ClickTriggered();
        }

        public override ICraftDollPart CreateCraftPart()
        {
            return new CraftMaterial(CraftItemSO);
        }
    }
}