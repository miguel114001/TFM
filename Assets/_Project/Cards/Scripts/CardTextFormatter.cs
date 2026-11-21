using UnityEngine;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using AnadaEterna.Core;

namespace AnadaEterna.Cards
{
    public static class CardTextFormatter
    {
        private static readonly Regex PlaceholderPattern = new Regex(@"\{(\w+)\}");
        private static readonly string DecreasedColor = "#E05050";
        private static readonly string IncreasedColor = "#50C050";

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

            return BuildDescription(card, card.EffectEntries, null, null);
        }

        public static string GetDescription(CardInstance card)
        {
            if (card == null)
            {
                Debug.LogWarning("CardInstance is null.");
                return string.Empty;
            }

            return BuildDescription(card.Data, card.EffectEntries, null, null);
        }
        public static string GetDescription(CardInstance card, ICharacter source, ICharacter selectedTarget)
        {
            if (card == null)
            {
                Debug.LogWarning("CardInstance is null.");
                return string.Empty;
            }
            return BuildDescription(card.Data, card.EffectEntries, source, selectedTarget);
        }

        private static string BuildName(CardData card)
        {
            return TextTable.Get(card.CardName);
        }

        private static string BuildDescription(CardData card, IReadOnlyList<EffectEntry> entries, ICharacter source, ICharacter selectedTarget)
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

                ICharacter entryTarget = entry.Target == EffectTarget.SelectedEnemy ? selectedTarget : null;
                int effectiveAmount = entry.Effect.GetEffectiveAmount(entry.Amount, source, entryTarget);

                descriptionTemplate = descriptionTemplate.Replace("{" + entry.Effect.PlaceholderName + "}", FormatAmount(entry.Amount, effectiveAmount));
            }

            var matches = PlaceholderPattern.Matches(descriptionTemplate);
            foreach (Match match in matches)
            {
                string unknownPlaceholder = match.Groups[1].Value;
                Debug.LogWarning($"Unknown placeholder '{unknownPlaceholder}' found in card '{card.name}'.", card);
            }

            return descriptionTemplate;
        }

        private static string FormatAmount(int baseAmount, int effectiveAmount)
        {
            if (effectiveAmount > baseAmount)
            {
                return $"<color={IncreasedColor}>{effectiveAmount}</color>";
            }
            else if (effectiveAmount < baseAmount)
            {
                return $"<color={DecreasedColor}>{effectiveAmount}</color>";
            }
            else
            {
                return effectiveAmount.ToString();
            }
        }
    }
}
