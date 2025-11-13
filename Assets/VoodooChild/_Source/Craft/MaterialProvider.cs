using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.CraftItems;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft
{
    public class MaterialProvider : CraftItemProvider<MaterialCraftSo, MaterialAffectScriptableObject>
    {
        [SerializeField] private Color color;
        
        private DollView _dollView;

        protected override void Awake()
        {
            base.Awake();
            _dollView = FindAnyObjectByType<DollView>();
        }

        public override void OnClick()
        {
            _dollView.Repaint(color);
            
            ClickTriggered();
        }

        public override ICraftDollPart CreateCraftPart()
        {
            return new CraftMaterial(CraftItemSO);
        }
    }
}