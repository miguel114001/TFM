using System;
using System.Collections.Generic;
using AnadaEterna.Cards;

namespace AnadaEterna.Combat
{
    //What the player earns for winning a combat
    public class CombatReward
    {
        private readonly int gold;
        private readonly IReadOnlyList<CardData> cardChoices;

        public int Gold => this.gold;
        public IReadOnlyList<CardData> CardChoices => this.cardChoices;

        public CombatReward(int gold, IReadOnlyList<CardData> cardChoices)
        {
            if (gold < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(gold), "The gold cannot be negative.");
            }
            if (cardChoices == null)
            {
                throw new ArgumentNullException(nameof(cardChoices));
            }
            var choiceList = new List<CardData>(cardChoices.Count);
            foreach (CardData card in cardChoices)
            {
                if (card == null)
                {
                    throw new ArgumentException("The card choices list contains a null element.", nameof(cardChoices));
                }
                choiceList.Add(card);
            }

            this.gold = gold;
            this.cardChoices = choiceList.AsReadOnly();
        }
    }
}
