using AnadaEterna.Cards;
using AnadaEterna.Combat;
using AnadaEterna.MapGeneration;
using UnityEngine;

namespace AnadaEterna.Run
{
    [CreateAssetMenu(fileName = "RunConfig_New", menuName = "AnadaEterna/Run/RunConfig")]
    public class RunConfigData : ScriptableObject
    {
        [SerializeField] private PlayerCharacterData playerCharacter;
        [SerializeField] private MapConfigData mapConfig;
        [SerializeField, Min(0)] private int startingGold = 0;
        [SerializeField] private EncounterPoolData normalEncounters;
        [SerializeField] private EncounterPoolData eliteEncounters;
        [SerializeField] private EncounterPoolData bossEncounters;
        [SerializeField, Range(1, 100)] private int restHealPercent = 30;

        public PlayerCharacterData PlayerCharacter => this.playerCharacter;
        public MapConfigData MapConfig => this.mapConfig;
        public int StartingGold => this.startingGold;
        public EncounterPoolData NormalEncounters => this.normalEncounters;
        public EncounterPoolData EliteEncounters => this.eliteEncounters;
        public EncounterPoolData BossEncounters => this.bossEncounters;
        public int RestHealPercent => this.restHealPercent;

        private void OnValidate()
        {
            if (this.playerCharacter == null)
            {
                Debug.LogWarning($"Run config '{name}': no player character assigned.", this);
            }
            else
            {
                DeckData deck = this.playerCharacter.StarterDeck;
                if (deck == null)
                {
                    Debug.LogWarning($"Run config '{name}': player character '{this.playerCharacter.name}' has no starter deck.", this);
                }
                else if (deck.DeckCards == null || deck.DeckCards.Count == 0)
                {
                    Debug.LogWarning($"Run config '{name}': starter deck '{deck.name}' of player character '{this.playerCharacter.name}' is empty.", this);
                }
            }

            if (this.mapConfig == null)
            {
                Debug.LogWarning($"Run config '{name}': no map config assigned.", this);
            }

            if (this.normalEncounters == null)
            {
                Debug.LogWarning($"Run config '{name}': no normal encounter pool assigned.", this);
            }
            if (this.eliteEncounters == null)
            {
                Debug.LogWarning($"Run config '{name}': no elite encounter pool assigned.", this);
            }
            if (this.bossEncounters == null)
            {
                Debug.LogWarning($"Run config '{name}': no boss encounter pool assigned.", this);
            }
        }
    }
}
