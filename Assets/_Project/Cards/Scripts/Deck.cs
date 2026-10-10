using UnityEngine;
using System.Collections.Generic;

namespace AnadaEterna.Cards
{
    public class Deck
    {
        private readonly List<CardInstance> deckCards = new List<CardInstance>();
        public IReadOnlyList<CardInstance> DeckCards => deckCards;
        public int Count => deckCards.Count;

        public Deck()
        {
            deckCards = new List<CardInstance>();
        }

        public Deck(DeckData deckData)
        {
            if(deckData == null)
            {
                Debug.LogWarning($"DeckData is null.");
                return;
            }

            foreach (var cardData in deckData.DeckCards)
            {
                if(cardData == null)
                {
                    Debug.LogWarning($"DeckData '{deckData.name}' has a null CardData. Skipping this card.", deckData);
                    continue;
                }
                deckCards.Add(new CardInstance(cardData));
            }
        }
        public CardInstance AddCard(CardData card)
        {
            if(card == null)
            {
                Debug.LogWarning("Cannot add a null CardData to the deck.");
                return null;
            }
            var cardInstance = new CardInstance(card);
            deckCards.Add(cardInstance);
            return cardInstance;
        }
        public bool RemoveCard(CardInstance card)
        {
            if(card == null)
            {
                Debug.LogWarning($"Cannot remove a null CardInstance from the deck.");
                return false;
            }
            if (!deckCards.Contains(card))
            {
                Debug.LogWarning($"CardInstance is not in the deck.");
                return false;
            }
            return deckCards.Remove(card);
        }

        public int CountOf(CardData cardData)
        {
            if(cardData == null)
            {
                return 0;
            }
            int count = 0;
            foreach (var card in deckCards)
            {
                if (card.Data == cardData) count++;
            }
            return count;
        }
        
    }
}
