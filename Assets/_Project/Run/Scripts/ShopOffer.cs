using System;
using System.Collections.Generic;
using AnadaEterna.Cards;

namespace AnadaEterna.Run
{
    public class ShopOffer
    {
        private readonly List<CardData> cards;
        private readonly bool[] soldCards;
        private bool removalUsed;

        public IReadOnlyList<CardData> Cards => this.cards;
        public bool RemovalUsed => this.removalUsed;

        public ShopOffer(IReadOnlyList<CardData> cards)
        {
            if (cards == null)
            {
                throw new ArgumentNullException(nameof(cards));
            }
            this.cards = new List<CardData>(cards);
            this.soldCards = new bool[this.cards.Count];
            this.removalUsed = false;
        }

        public bool IsSold(int index)
        {
            if (index < 0 || index >= this.soldCards.Length)
            {
                return false;
            }
            return this.soldCards[index];
        }

        internal void MarkSold(int index)
        {
            if (index < 0 || index >= this.soldCards.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "Index out of range");
            }
            if (this.soldCards[index])
            {
                throw new InvalidOperationException($"The card at index {index} is already sold.");
            }
            this.soldCards[index] = true;
        }

        internal void MarkRemovalUsed()
        {
            if (this.removalUsed)
            {
                throw new InvalidOperationException("The card removal has already been used.");
            }
            this.removalUsed = true;
        }
    }
}
