using System;
using System.Collections.Generic;
using AnadaEterna.Core;
using AnadaEterna.Cards;

namespace AnadaEterna.Combat
{
    public sealed class CombatRequest
    {
        private readonly PlayerCharacterData player;
        private readonly int currentHealth;
        private readonly int maxHealth;
        private readonly List<CardData> deck;
        private readonly List<EnemyData> enemies;
        private readonly RunSeed seed;
        private readonly int combatIndex;
        private readonly CombatKind kind;
        private readonly List<ICombatRelic> relics = new List<ICombatRelic>();

        public PlayerCharacterData Player => this.player;
        public int CurrentHealth => this.currentHealth;
        public int MaxHealth => this.maxHealth;
        public IReadOnlyList<CardData> Deck => this.deck;
        public IReadOnlyList<EnemyData> Enemies => this.enemies;
        public RunSeed Seed => this.seed;
        public int CombatIndex => this.combatIndex;
        public CombatKind Kind => this.kind;
        public IReadOnlyList<ICombatRelic> Relics => this.relics;
        public CombatRequest(PlayerCharacterData player, int currentHealth, int maxHealth, IReadOnlyList<CardData> deck, IReadOnlyList<EnemyData> enemies, RunSeed seed, int combatIndex, CombatKind kind, IReadOnlyList<ICombatRelic> relics = null)
        {
            if(player == null)
            {
                throw new ArgumentNullException(nameof(player));
            }
            if(maxHealth < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(maxHealth), maxHealth, "Max health must be at least 1.");
            }
            if(currentHealth < 1 || currentHealth > maxHealth)
            {
                throw new ArgumentOutOfRangeException(nameof(currentHealth), currentHealth, "Current health must be between 1 and max health.");
            }
            if(deck == null)
            {
                throw new ArgumentNullException(nameof(deck));
            }
            if(enemies == null)
            {
                throw new ArgumentNullException(nameof(enemies));
            }
            if(combatIndex < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(combatIndex), combatIndex, "Index out of range");
            }

            var relicsCopy = new List<ICombatRelic>();
            if(relics != null)
            {
                foreach(ICombatRelic relic in relics)
                {
                    if(relic == null)
                    {
                        throw new ArgumentException("The relics list contains a null element.", nameof(relics));
                    }
                    relicsCopy.Add(relic);
                }
            }

            var deckCopy = new List<CardData>(deck.Count);
            foreach(CardData card in deck)
            {
                if(card == null)
                {
                    throw new ArgumentException("The deck contains a null element.", nameof(deck));
                }
                deckCopy.Add(card);
            }

            var enemiesCopy = new List<EnemyData>(enemies.Count);
            foreach(EnemyData enemy in enemies)
            {
                if(enemy == null)
                {
                    throw new ArgumentException("The enemy list contains a null element.", nameof(enemies));
                }
                enemiesCopy.Add(enemy);
            }

            this.player = player;
            this.currentHealth = currentHealth;
            this.maxHealth = maxHealth;
            this.deck = deckCopy;
            this.enemies = enemiesCopy;
            this.seed = seed;
            this.combatIndex = combatIndex;
            this.kind = kind;
            this.relics = relicsCopy;
        }

        public static CombatRequest ForNewCharacter(PlayerCharacterData player, IReadOnlyList<EnemyData> enemies, RunSeed seed, int combatIndex, CombatKind kind = CombatKind.Normal, IReadOnlyList<ICombatRelic> relics = null)
        {
            if(player == null)
            {
                throw new ArgumentNullException(nameof(player));
            }
            if(player.StarterDeck == null || player.StarterDeck.DeckCards == null)
            {
                throw new InvalidOperationException($"Player character '{player.name}' has no starter deck.");
            }

            return new CombatRequest(player, player.MaxHealth, player.MaxHealth, player.StarterDeck.DeckCards, enemies, seed, combatIndex, kind, relics);
        }
    }
}
