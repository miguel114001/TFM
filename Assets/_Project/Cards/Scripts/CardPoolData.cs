using System;
using UnityEngine;
using System.Collections.Generic;
using AnadaEterna.Core;

namespace AnadaEterna.Cards
{
    [CreateAssetMenu(fileName = "CardPool_New", menuName = "AnadaEterna/Cards/Card Pool")]
    public class CardPoolData : ScriptableObject
    {
        [SerializeField] private List<CardData> poolCards = new List<CardData>();
        public IReadOnlyList<CardData> Cards => this.poolCards;

        private void OnValidate()
        {
            if (this.poolCards == null)
            {
                Debug.LogWarning($"CardPoolData '{name}' has a null cards list.", this);
                return;
            }
            var firstIndexes = new Dictionary<CardData, int>();
            for (int i = 0; i < poolCards.Count; i++)
            {
                CardData card = poolCards[i];
                if (card == null)
                {
                    Debug.LogWarning($"CardPoolData '{name}' has a null CardData at index {i}.", this);
                    continue;
                }
                if (firstIndexes.TryGetValue(card, out int firstIndex))
                {
                    Debug.LogWarning($"CardPoolData '{name}' has a duplicate card '{card.name}' at index {i} (first at index {firstIndex}).", this);
                    continue;
                }
                firstIndexes.Add(card, i);
            }
        }
        public List<CardData> Draw(RandomStream stream, int count)
        {
            if (stream == null) 
            { 
                throw new ArgumentNullException(nameof(stream)); 
            }
            var choices = new List<CardData>();
            if (this.poolCards == null || this.poolCards.Count == 0)
            {
                return choices;
            }

            var candidates = new List<CardData>(this.poolCards.Count);
            foreach (CardData card in this.poolCards)
            {
                if (card != null)
                {
                    candidates.Add(card);
                }
            }

            stream.Shuffle(candidates);
            int drawCount = Math.Min(count, candidates.Count);
            for (int i = 0; i < drawCount; i++)
            {
                choices.Add(candidates[i]);
            }
            return choices;
        }
    }
}
