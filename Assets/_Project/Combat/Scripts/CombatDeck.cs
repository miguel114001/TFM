using UnityEngine;
using System.Collections.Generic;
using System;
using AnadaEterna.Cards;
using AnadaEterna.Core;

namespace AnadaEterna.Combat
{
    //The draw pile, discard pile and hand of the player during one combat.
    //It only holds references to the CardInstances of the run's Deck, which is never modified.
    public class CombatDeck
    {
        //Maximum cards in the hand. A card drawn with a full hand goes to the discard pile
        public const int MaxHandSize = 10;
        //Cards left to draw. The top of the pile is the last element
        private readonly List<CardInstance> drawPile;        
        //Cards already played or discarded
        private readonly List<CardInstance> discardPile;     
        //Cards the player can play now   
        private readonly List<CardInstance> hand;
        private readonly RandomStream shuffleStream;
        private bool pilesModified;
        public IReadOnlyList<CardInstance> DrawPile => this.drawPile;
        public IReadOnlyList<CardInstance> DiscardPile => this.discardPile;
        public IReadOnlyList<CardInstance> Hand => this.hand;

        public event Action PilesChanged;

        public CombatDeck(Deck deck, RandomStream shuffleStream)
        {
            if (deck == null)
            {
                throw new ArgumentNullException(nameof(deck));
            }
            if (shuffleStream == null)
            {
                throw new ArgumentNullException(nameof(shuffleStream));
            }

            this.shuffleStream = shuffleStream;
            this.drawPile = new List<CardInstance>(deck.DeckCards);
            this.discardPile = new List<CardInstance>();
            this.hand = new List<CardInstance>(MaxHandSize);

            ShuffleDrawPile();
        }

        private void ShuffleDrawPile()
        {
            this.shuffleStream.Shuffle(this.drawPile);
        }

        private void NotifyPilesChanged()
        {
            if (!this.pilesModified)
            {
                return;
            }
            this.pilesModified = false;
            PilesChanged?.Invoke();
        }

        //Draws up to count cards. If the draw pile runs out, the discard pile is shuffled into it,
        //at most once per call. A card drawn with a full hand goes to the discard pile.
        public int DrawCards(int count)
        {
            if(count == 0)
            {
                return 0;
            }
            if(count < 0)
            {
                Debug.LogWarning($"Cannot draw a negative number of cards: {count}. Drawing 0 cards instead.");
                return 0;
            }
            int drawn = 0;
            bool reshuffled = false;
            for (int i = 0; i < count; i++)
            {
                // The discard pile is recycled at most once per call, even if cards burned
                // by a full hand empty the draw pile again.
                if (this.drawPile.Count == 0 && !reshuffled)
                {
                    reshuffled = true;
                    //With an empty discard pile nothing moves, so it does not count as a change.
                    if (this.discardPile.Count > 0)
                    {
                        this.pilesModified = true;
                    }
                    this.drawPile.AddRange(this.discardPile);
                    this.discardPile.Clear();
                    ShuffleDrawPile();
                }

                if (this.drawPile.Count == 0)
                {
                    break;
                }

                // The top of the draw pile is the last element.
                int topIndex = this.drawPile.Count - 1;
                CardInstance card = this.drawPile[topIndex];
                this.drawPile.RemoveAt(topIndex);

                if (this.hand.Count < MaxHandSize)
                {
                    this.hand.Add(card);
                }
                else
                {
                    this.discardPile.Add(card);
                }

                this.pilesModified = true;
                drawn++;
            }
            this.NotifyPilesChanged();
            return drawn;
        }
        
        //Moves a card from the hand to the discard pile
        public bool DiscardCard(CardInstance card)
        {
            if (card == null || !this.hand.Remove(card))
            {
                Debug.LogWarning("Cannot discard card because it is null or not in hand.");
                return false;
            }
            this.discardPile.Add(card);
            this.pilesModified = true;
            this.NotifyPilesChanged();
            return true;
        }

        //Moves the whole hand to the discard pile, keeping its order
        public int DiscardHand()
        {
            //Mueve toda la mano al descarte, en el orden de la mano, y devuelve cuántas cartas movió.
            int discardedCount = this.hand.Count;
            if (discardedCount > 0)
            {
                this.discardPile.AddRange(this.hand);
                this.hand.Clear();
                this.pilesModified = true;
            }
            this.NotifyPilesChanged();
            return discardedCount;
        }

        public bool IsInHand(CardInstance card)
        {
            //returns true if card is in hand, otherwise false
            return this.hand.Contains(card);
        }

    }
}
