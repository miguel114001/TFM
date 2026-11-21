using AnadaEterna.Cards;
using UnityEngine;
using AnadaEterna.Core;

namespace AnadaEterna.Combat
{
    [CreateAssetMenu(fileName = "Player_New", menuName = "AnadaEterna/Combat/PlayerCharacterData")]
    //Static definition of a playable character: data only, no run state.
    //Current health between combats, deck changes and XP belong to the run, not here.
    public class PlayerCharacterData : ScriptableObject
    {
        [SerializeField, Min(1)] private int maxHealth = 20;
        //Energia que tiene el jugador disponible cada turno
        [SerializeField, Min(1)] private int turnEnergyAmount = 3;
        //cartas que roba el jugador cada turno
        [SerializeField, Min(1)] private int turnCardDrawAmount = 5;
        [SerializeField] private DeckData starterDeck;
        [SerializeField] private string characterNameKey;
        [SerializeField] private Sprite characterSprite;
        [SerializeField] private CardPoolData cardPool;

        public int MaxHealth => this.maxHealth;
        public int TurnEnergyAmount => this.turnEnergyAmount;
        public int TurnCardDrawAmount => this.turnCardDrawAmount;
        public DeckData StarterDeck => this.starterDeck;
        public string CharacterNameKey => this.characterNameKey;
        public Sprite CharacterSprite => this.characterSprite;
        public CardPoolData CardPool => this.cardPool;

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(this.characterNameKey))
            {
                Debug.LogWarning($"Player character '{name}' has an empty name key.", this);
            }
            else if (!TextTable.Contains(this.characterNameKey))
            {
                Debug.LogWarning($"Player character '{name}': key '{this.characterNameKey}' was not found in the text table.", this);
            }
        }
    }
}
