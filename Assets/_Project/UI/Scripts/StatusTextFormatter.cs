using UnityEngine;
using AnadaEterna.Core;
using System.Collections.Generic;
using AnadaEterna.Combat;

namespace AnadaEterna.UI
{
    public static class StatusTextFormatter
    {
        private const string Separator = " · ";
        private static readonly StatusType[] statusOrder = new StatusType[]
        {
            StatusType.Weak,
            StatusType.Vulnerable
        };
        private static string GetStatusKey(StatusType status)
        {
            switch (status)
            {
                case StatusType.Weak:
                    return "status.weak.name";
                case StatusType.Vulnerable:
                    return "status.vulnerable.name";
                default:
                    return string.Empty;
            }
        }
        private static string GetStatusDescriptionKey(StatusType status)
        {
            switch (status)
            {
                case StatusType.Weak:
                    return "status.weak.description";
                case StatusType.Vulnerable:
                    return "status.vulnerable.description";
                default:
                    return string.Empty;
            }
        }
        public static string FormatStatusText(CombatCharacter character)
        {
            return string.Join(Separator, FormatStatusEntries(character));
        }

        public static List<string> FormatStatusEntries(CombatCharacter character)
        {
            List<string> statusTexts = new List<string>();
            if (character == null || !character.IsAlive)
            {
                return statusTexts;
            }
            foreach (var status in statusOrder)
            {
                int statusTurns = character.GetStatusTurns(status);
                if(statusTurns > 0)
                {
                    statusTexts.Add(FormatStatus(status, statusTurns));
                }

            }
            return statusTexts;
        }

        //Text of a single status, the same one the status row and the intent show
        public static string FormatStatus(StatusType status, int turns)
        {
            string statusText = TextTable.Get(GetStatusKey(status));
            return $"{statusText} {turns}";
        }

        public static string FormatStatusTooltip(CombatCharacter character)
        {
            if (character == null || !character.IsAlive)
            {
                return string.Empty;
            }
            List<string> statusDescriptions = new List<string>();
            foreach (var status in statusOrder)
            {
                int statusTurns = character.GetStatusTurns(status);
                if(statusTurns > 0)
                {
                    string statusName = TextTable.Get(GetStatusKey(status));
                    string descriptionText = TextTable.Get(GetStatusDescriptionKey(status));
                    statusDescriptions.Add($"<b>{statusName}</b>: {descriptionText}");
                }

            }
            if (statusDescriptions.Count == 0)
            {
                return string.Empty;
            }
            return string.Join("\n", statusDescriptions);
        }
        public static List<KeyValuePair<StatusType, int>> GetActiveStatuses(CombatCharacter character)
        {
            var result = new List<KeyValuePair<StatusType, int>>();
            if (character == null || !character.IsAlive)
            {
                return result;
            }
            foreach (StatusType status in statusOrder)
            {
                int turns = character.GetStatusTurns(status);
                if (turns > 0)
                {
                    result.Add(new KeyValuePair<StatusType, int>(status, turns));
                }
            }
            return result;
        }

    }
}
