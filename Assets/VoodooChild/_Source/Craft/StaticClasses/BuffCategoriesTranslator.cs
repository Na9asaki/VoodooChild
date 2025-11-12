using System.Collections.Generic;

namespace VoodooChild._Source.Craft.StaticClasses
{
    public static class BuffCategoriesTranslator
    {
        public static readonly Dictionary<BuffCategory, string> CategoriesTranslated =
            new Dictionary<BuffCategory, string>()
            {
                { BuffCategory.Body, "Тело" },
                { BuffCategory.Emotion, "Эмоции" },
                { BuffCategory.Fate, "Судьба" },
                { BuffCategory.Influence, "Влияние" },
                { BuffCategory.Spirit, "Дух" }
            };
    }
}