using UnityEngine;
using System;
using AnadaEterna.Cards;

namespace AnadaEterna.Run
{
    [Serializable]
    public struct EventOutcome
    {
        [SerializeField] private EventOutcomeType type;
        [SerializeField, Min(0)] private int amount;
        [SerializeField] private CardData card;
        public EventOutcomeType Type => type;
        public int Amount => amount;
        public CardData Card => card;
        public bool NeedsAmount => type != EventOutcomeType.AddCard && type != EventOutcomeType.AddRandomCursedCard;
    }
}
