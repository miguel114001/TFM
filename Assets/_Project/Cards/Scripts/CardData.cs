using UnityEngine;
using System.Collections.Generic;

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

    }
}
