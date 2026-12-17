using UnityEngine;
using AnadaEterna.Run;
using AnadaEterna.Core;
using AnadaEterna.Cards;
using System.Text;
using System.Collections.Generic;

namespace AnadaEterna.UI
{
    public static class EventTextFormatter
    {
        private const string Separator = " · ";
        public static string GetTitle(EventData eventData) => TextTable.Get(eventData.TitleKey);
        public static string GetDescription(EventData eventData) => TextTable.Get(eventData.TextKey);
        public static string GetOptionLabel(EventOption option) => TextTable.Get(option.LabelKey);
        public static string GetOptionHint(EventOption option)
        {
            List<string> parts = new List<string>();
            foreach(EventOutcome outcome in option.Outcomes)
            {
                parts.Add(GetOutcomeText(outcome));
            }
            return string.Join(Separator, parts);
        }
        public static string GetResultText(EventResolution resolution)
        {
            StringBuilder text = new StringBuilder(TextTable.Get(resolution.Option.ResultKey));
            if(resolution.CardsGained.Count > 0)
            {
                List<string> cardNames = new List<string>();
                foreach(CardData card in resolution.CardsGained)
                {
                    cardNames.Add(TextTable.Get(card.CardName));
                }
                text.Append($"\n\n{TextTable.Get("ui.event.gained")}: {string.Join(", ", cardNames)}");
            }
            if(resolution.FloorsRevealed > 0)
            {
                text.Append($"\n\n{TextTable.Get("ui.sibyl.floors")}: {resolution.FloorsRevealed}");
            }
            return text.ToString();
        }
        private static string GetOutcomeText(EventOutcome outcome)
        {
            switch(outcome.Type)
            {
                case EventOutcomeType.GainGold:            
                    return $"+{outcome.Amount} {TextTable.Get("ui.run.gold")}";
                case EventOutcomeType.LoseGold:            
                    return $"-{outcome.Amount} {TextTable.Get("ui.run.gold")}";
                case EventOutcomeType.GainHealth:          
                    return $"+{outcome.Amount} {TextTable.Get("ui.run.health")}";
                case EventOutcomeType.LoseHealth:          
                    return $"-{outcome.Amount} {TextTable.Get("ui.run.health")}";
                case EventOutcomeType.GainMaxHealth:       
                    return $"+{outcome.Amount} {TextTable.Get("ui.run.maxhealth")}";
                case EventOutcomeType.LoseMaxHealth:       
                    return $"-{outcome.Amount} {TextTable.Get("ui.run.maxhealth")}";
                case EventOutcomeType.AddCard:             
                    return $"{TextTable.Get("ui.event.card")} {CardTextFormatter.GetName(outcome.Card)}";
                case EventOutcomeType.AddRandomCursedCard: 
                    return TextTable.Get("ui.event.cursedcard");
                case EventOutcomeType.RevealFloors:        
                    return $"{TextTable.Get("ui.event.reveal")}: {outcome.Amount}";
                default:                                   
                    return string.Empty;
            }
        }
    }
}
