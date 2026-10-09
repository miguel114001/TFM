using UnityEngine;
using System.Collections.Generic;
using AnadaEterna.Core;

namespace AnadaEterna.Cards
{
    [CreateAssetMenu(fileName = "Card_New", menuName = "AnadaEterna/Cards/Card")]
    public class CardData : ScriptableObject
    {
    
        [SerializeField] private string cardName;
        [SerializeField] private string cardDescription;
        [SerializeField, Min(0)] private int cardCost;
        [SerializeField] private Sprite cardImage;
        [SerializeField] private List<EffectEntry> effectEntries = new List<EffectEntry>();

        public string CardName => cardName;
        public string CardDescription => cardDescription;
        public int CardCost => cardCost;
        public Sprite CardImage => cardImage;
        public IReadOnlyList<EffectEntry> EffectEntries => effectEntries;
        
        public bool RequiresSelection
        {
            get
            {
                foreach (var entry in effectEntries)
                {
                    if (entry.Effect != null && entry.Target == EffectTarget.SelectedEnemy)
                    {
                        return true;
                    }
                }
                return false;
            }
        }
    
        // Only warns about misconfigured entries; it never modifies card data.
        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(cardName))
            {
                Debug.LogWarning($"Card '{name}' has an empty name key.", this);
            }
            else if (!TextTable.Contains(cardName))
            {
                Debug.LogWarning($"Card '{name}': key '{cardName}' was not found in the text table.", this);
            }

            if (string.IsNullOrWhiteSpace(cardDescription))
            {
                Debug.LogWarning($"Card '{name}' has an empty description key.", this);
            }
            else if (!TextTable.Contains(cardDescription))
            {
                Debug.LogWarning($"Card '{name}': key '{cardDescription}' was not found in the text table.", this);
            }

            if (effectEntries.Count == 0)
            {
                Debug.LogWarning($"Card '{name}' has no effect entries.", this);
                return;
            }

            var seenPlaceholders = new HashSet<string>();

            for (int i = 0; i < effectEntries.Count; i++)
            {
                if (effectEntries[i].Effect == null)
                {
                    Debug.LogWarning($"Card '{name}': entry {i} has no effect assigned.", this);
                    continue;
                }

                if (effectEntries[i].Target == EffectTarget.None)
                {
                    Debug.LogWarning($"Card '{name}': entry {i} has target None and will be skipped.", this);
                }

                string placeholder = effectEntries[i].Effect.PlaceholderName;
                if (!seenPlaceholders.Add(placeholder))
                {
                    Debug.LogWarning($"Card '{name}': placeholder '{placeholder}' is used by more than one entry.", this);
                }
            }
        }

    }
}
