using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.Dolls;
using VoodooChild._Source.Craft.View;
using VoodooChild._Source.GameUI;

namespace VoodooChild._Source.Craft
{
    public class BuffProvider : CraftItemProvider<BuffCraftSo, BuffAffectScriptableObject>
    {
        [SerializeField] private BuffProviderView providerView;
        [SerializeField] private BuffProvider prefab;
        public bool IsPlaced { get; private set; }

        private Doll _doll;
        private DollView _dollView;

        protected override void Awake()
        {
            base.Awake();
            _dollView = FindAnyObjectByType<DollView>();
            _doll = FindAnyObjectByType<Doll>();
        }

        public void Affect()
        {
            providerView?.Show();
        }

        public void Deffect()
        {
            providerView?.Hide();
        }

        public void Place()
        {
            IsPlaced = true;
        }

        public override void OnClick()
        {
            if (!IsPlaced)
            {
                if (_dollView.CanPlace(this))
                {
                    var copy = Instantiate(prefab);
                    copy.Place();
                    copy.Activate();
                    _dollView.Place(copy.CraftItemSO.Placement, copy);
                    copy.ClickTriggered();
                }
                else
                {
                    HUD.PopupMessageUI.Show(HUD.TextsUI.SlotNotAvailableText);
                }
            }
            else
            {
                _doll.Remove(CraftItemSO);
                _dollView.Remove(this);
            }
        }

        public override ICraftDollPart CreateCraftPart()
        {
            return new CraftBuff(CraftItemSO);
        }
    }
}