using UnityEngine;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using AnadaEterna.Core;

namespace AnadaEterna.Cards
{
    public static class CardTextFormatter
    {
        private static readonly Regex PlaceholderPattern = new Regex(@"\{(\w+)\}");

        public static string GetName(CardData card)
        {
            if (card == null)
            {
                Debug.LogWarning("CardData is null.");
                return string.Empty;
            }

            return BuildName(card);
        }

        public static string GetName(CardInstance card)
        {
            if (card == null)
            {
                Debug.LogWarning("CardInstance is null.");
                return string.Empty;
            }

            return BuildName(card.Data);
        }

        public static string GetDescription(CardData card)
        {
            if (card == null)
            {
                Debug.LogWarning("CardData is null.");
                return string.Empty;
            }

            return BuildDescription(card, card.EffectEntries);
        }

        public static string GetDescription(CardInstance card)
        {
            if (card == null)
            {
                Debug.LogWarning("CardInstance is null.");
                return string.Empty;
            }

            return BuildDescription(card.Data, card.EffectEntries);
        }

        private static string BuildName(CardData card)
        {
            return TextTable.Get(card.CardName);
        }

        private static string BuildDescription(CardData card, IReadOnlyList<EffectEntry> entries)
        {
            string descriptionTemplate = TextTable.Get(card.CardDescription);

            foreach (var entry in entries)
            {
                if (entry.Effect == null)
                {
                    continue; // Skip entries without an effect
                }

                if (string.IsNullOrEmpty(entry.Effect.PlaceholderName))
                {
                    Debug.LogWarning($"Effect entry in card '{card.name}' has a null or empty PlaceholderName.", card);
                    continue; // Skip entries with null or empty PlaceholderName
                }

                descriptionTemplate = descriptionTemplate.Replace("{" + entry.Effect.PlaceholderName + "}", entry.Amount.ToString());
            }

            var matches = PlaceholderPattern.Matches(descriptionTemplate);
            foreach (Match match in matches)
            {
                string unknownPlaceholder = match.Groups[1].Value;
                Debug.LogWarning($"Unknown placeholder '{unknownPlaceholder}' found in card '{card.name}'.", card);
            }

            return descriptionTemplate;
        }
    }
}
