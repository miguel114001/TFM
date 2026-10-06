using UnityEngine;

namespace AnadaEterna.Cards
{
    [CreateAssetMenu(fileName = "Card_New", menuName = "AnadaEterna/Cards/Card")]
    public class CardData : ScriptableObject
    {
    
        [SerializeField] private string cardName;
        [SerializeField] private string cardDescription;
        [SerializeField, Min(0)] private int cardCost;
        [SerializeField] private Sprite cardImage;

        public string CardName => cardName;
        public string CardDescription => cardDescription;
        public int CardCost => cardCost;
        public Sprite CardImage => cardImage;

    }
}
