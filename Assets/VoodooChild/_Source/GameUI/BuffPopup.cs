using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using DG.Tweening;
using TMPro;
using UnityEngine;
using VoodooChild._Source.Craft;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.StaticClasses;

namespace VoodooChild._Source.GameUI
{
    public class BuffPopup : BasePopup
    {
        [Serializable]
        public struct CategorySpriteLink
        {
            public BuffCategory Category;
            public int spriteNumber;
        }
        
        [SerializeField] private List<CategorySpriteLink> categorySpriteLinks;
        
        [SerializeField] private GameObject content;
        [SerializeField] private TMP_Text text;
        [SerializeField, TextArea] private string popupTemplate;

        private StringBuilder _stringBuilder;
        private StringBuilder _temporaryStringBuilder;
        
        private Dictionary<BuffCategory, int> _sprites;
        private CraftItemProviderBase[] _craftItemProviders;
        private readonly List<Action> _craftActions = new List<Action>();

        private void Awake()
        {
            _sprites = categorySpriteLinks.ToDictionary(x => x.Category, y => y.spriteNumber);
            _stringBuilder = new StringBuilder(popupTemplate);
            _temporaryStringBuilder = new StringBuilder();
            
            Initialize(content.GetComponent<CanvasGroup>());
            
            _craftItemProviders = FindObjectsByType<CraftItemProviderBase>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                .Where(x => x is IDescribableProvider).ToArray();
            foreach (var craft in _craftItemProviders)
            {
                var descr = (craft as IDescribableProvider)?.GetDescribable();
                if (descr == null) continue;
                Action craftShowAction = () =>
                {
                    Show(descr);
                };
                _craftActions.Add(craftShowAction);
                craft.OnHoverEntered += craftShowAction;
                craft.OnHoverExited += Hide;
            }
        }

        protected override void OnDestroy()
        {
            for (int i = 0; i < _craftItemProviders.Length; i++)
            {
                var descr = (_craftItemProviders[i] as IDescribableProvider)?.GetDescribable();
                if (descr == null) continue;
                _craftItemProviders[i].OnHoverEntered -= _craftActions[i];
                _craftItemProviders[i].OnHoverExited -= Hide;
            }
            _craftActions.Clear();
            base.OnDestroy();
        }

        private void Show(IDescribable describable)
        {
            Fade(1);
            var vectorBuilder = new StringBuilder();

            for (int i = 0; i < describable.Points.Length; i++)
            {
                var category = describable.Categories[i];
                var translatedCategory = BuffCategoriesTranslator.CategoriesTranslated[category];
                float point = describable.Points[i];
                string pointString = point > 0 ? $"+{point}" : point.ToString();

                vectorBuilder.Append($"{translatedCategory}<sprite={_sprites[category]}> {pointString}");
                if (i != describable.Points.Length - 1)
                    vectorBuilder.Append(" "); // добавляем пробел между элементами
            }

            _temporaryStringBuilder.Append(_stringBuilder);
            _temporaryStringBuilder
                .Replace("NAME", describable.Name)
                .Replace("DESCR", describable.Description)
                .Replace("HEAT", describable.HeatPoints.ToString(CultureInfo.CurrentCulture))
                .Replace("VECTOR", vectorBuilder.ToString());

            text.text = _temporaryStringBuilder.ToString();
            _temporaryStringBuilder.Clear();
        }

        private void Hide()
        {
            text.SetText(string.Empty);
            content.SetActive(false);
        }
    }
}