using UnityEngine;
using System.Collections.Generic;

namespace AnadaEterna.Cards
{
    //The cards a reward can offer. It is a list of assets, shared and never changed during a run.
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
    }
}
