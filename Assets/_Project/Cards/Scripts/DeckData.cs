using UnityEngine;
using System.Collections.Generic;

namespace AnadaEterna.Cards
{
    [CreateAssetMenu(fileName = "Deck_New", menuName = "AnadaEterna/Cards/Deck")]
    public class DeckData : ScriptableObject
    {
        [SerializeField] private List<CardData> deckCards = new List<CardData>();
        public IReadOnlyList<CardData> DeckCards => deckCards;

        private void OnValidate()
        {
            if(deckCards == null)
            {
                Debug.LogWarning($"DeckData '{name}' has a null cards list.", this);
                return;
            }
            for (int i = 0; i < deckCards.Count; i++)
            {
                if (deckCards[i] == null)
                {
                    Debug.LogWarning($"DeckData '{name}' has a null CardData at index {i}.", this);
                }
            }
        }
    }   
}
