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
            if (character == null || !character.IsAlive)
            {
                return string.Empty;
            }
            List<string> statusTexts = new List<string>();
            foreach (var status in statusOrder)
            {
                int statusTurns = character.GetStatusTurns(status);
                if(statusTurns > 0)
                {
                    string statusKey = GetStatusKey(status);
                    string statusText = TextTable.Get(statusKey);
                    statusTexts.Add($"{statusText} ({statusTurns})");
                }
        
            }
            return string.Join(Separator, statusTexts);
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
        

    }
}
