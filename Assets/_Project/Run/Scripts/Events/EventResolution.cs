using System.Collections.Generic;
using AnadaEterna.Cards;

namespace AnadaEterna.Run
{
    public sealed class EventResolution
    {
        private readonly EventOption option;
        private readonly List<CardData> cardsGained = new List<CardData>();
        private int floorsRevealed;

        public EventOption Option => this.option;
        public IReadOnlyList<CardData> CardsGained => this.cardsGained;
        public int FloorsRevealed => this.floorsRevealed;

        internal EventResolution(EventOption option)
        {
            this.option = option;
        }

        internal void AddCard(CardData card)
        {
            this.cardsGained.Add(card);
        }

        internal void AddFloors(int count)
        {
            this.floorsRevealed += count;
        }
    }
}
