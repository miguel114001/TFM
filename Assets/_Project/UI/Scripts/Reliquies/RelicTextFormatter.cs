using AnadaEterna.Core;
using AnadaEterna.Run;
using UnityEngine;

namespace AnadaEterna.UI
{
    public static class RelicTextFormatter
    {
        public static string GetName(RelicData relic)
        {
            return TextTable.Get(relic.NameKey);
        }
        public static string GetDescription(RelicData relic)
        {
            return relic.FormatDescription(TextTable.Get(relic.DescriptionKey));
        }
        public static string GetTooltip(RelicData relic)
        {
            return $"<b>{GetName(relic)}</b>\n{GetDescription(relic)}";
        }
    }
}
