using System;
using System.Collections.Generic;
using AnadaEterna.Cards;
using AnadaEterna.Combat;
using AnadaEterna.Core;
using AnadaEterna.MapGeneration;

namespace AnadaEterna.Run
{
    public class RunState
    {
        public const string EncounterSeedContext = "encounter";
        private readonly List<CardData> deck;
        private readonly RunSeed seed;
        private readonly PlayerCharacterData player;
        private readonly MapProgress progress;
        private readonly RunConfigData config;
        private int maxHealth;
        private int currentHealth;
        private int gold;
        private int combatCount;
        private EncounterData lastEncounter;
        private CombatRequest pendingCombat;
        private RunResult result = RunResult.None;
        private int combatsWon;

        public RunSeed Seed => this.seed;
        public PlayerCharacterData Player => this.player;
        public MapProgress Progress => this.progress;
        public int MaxHealth => this.maxHealth;
        public int CurrentHealth => this.currentHealth;
        public int Gold => this.gold;
        public int CombatCount => this.combatCount;
        public RunConfigData Config => this.config;
        public EncounterData LastEncounter => this.lastEncounter;
        public CombatRequest PendingCombat => this.pendingCombat;
        public bool HasPendingCombat => this.pendingCombat != null;
        public IReadOnlyList<CardData> Deck => this.deck;
        public RunResult Result => this.result;
        public bool IsOver => this.result != RunResult.None;
        public int CombatsWon => this.combatsWon;

        private RunState(RunConfigData config, RunSeed seed, PlayerCharacterData player, MapProgress progress, int maxHealth, int gold, List<CardData> deck)
        {
            this.config = config;
            this.seed = seed;
            this.player = player;
            this.progress = progress;
            this.maxHealth = maxHealth;
            this.currentHealth = maxHealth;
            this.gold = gold;
            this.deck = deck;
            this.combatCount = 0;
            this.lastEncounter = null;
        }

        public static RunState Create(RunConfigData config, RunSeed seed)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }
            if (config.PlayerCharacter == null)
            {
                throw new InvalidOperationException($"Run config '{config.name}' has no player character.");
            }
            if (config.MapConfig == null)
            {
                throw new InvalidOperationException($"Run config '{config.name}' has no map config.");
            }

            PlayerCharacterData player = config.PlayerCharacter;
            DeckData starterDeck = player.StarterDeck;
            if (starterDeck == null)
            {
                throw new InvalidOperationException($"Player '{player.name}' has no starter deck.");
            }

            MapGraph graph = MapGenerator.Generate(config.MapConfig, seed);
            MapProgress progress = new MapProgress(graph);

            List<CardData> deck = new List<CardData>(starterDeck.DeckCards.Count);
            
            foreach (CardData card in starterDeck.DeckCards)
            {
                if (card != null)
                {
                    deck.Add(card);
                }
            }
            if (deck.Count == 0)
            {
                throw new InvalidOperationException($"Player '{player.name}': starter deck '{starterDeck.name}' has no cards.");
            }

            return new RunState(config, seed, player, progress, player.MaxHealth, config.StartingGold, deck);
        }
        public EncounterData PickEncounter(NodeCategory category)
        {
            EncounterPoolData pool;
            switch (category)
            {
                case NodeCategory.Combat:
                    pool = this.Config.NormalEncounters;
                    break;
                case NodeCategory.Elite:
                    pool = this.Config.EliteEncounters;
                    break;
                case NodeCategory.Boss:
                    pool = this.Config.BossEncounters;
                    break;
                default:
                    throw new ArgumentException($"Node category {category} is not a combat node.", nameof(category));
            }
            if (pool == null)
            {
                throw new InvalidOperationException($"Run config '{this.Config.name}' has no encounter pool for {category}.");
            }

            RandomStream stream = this.seed.CreateStream(EncounterSeedContext, this.CombatCount);
            EncounterData encounter = pool.Pick(stream, this.LastEncounter);
            if (encounter == null)
            {
                throw new InvalidOperationException($"Encounter pool '{pool.name}' has no valid encounters.");
            }

            this.lastEncounter = encounter;
            return encounter;
        }
        public CombatRequest StartCombat(NodeCategory category)
        {
            if (IsOver)
            {
                throw new InvalidOperationException($"Cannot start a combat: the run is over ({this.result}).");
            }
            if (HasPendingCombat)
            {
                throw new InvalidOperationException("There is a pending combat");
            }
            CombatKind combatKind;
            switch (category)
            {
                case NodeCategory.Combat:
                    combatKind = CombatKind.Normal;
                    break;
                case NodeCategory.Elite:
                    combatKind = CombatKind.Elite;
                    break;
                case NodeCategory.Boss:
                    combatKind = CombatKind.Boss;
                    break;
                default:
                    throw new ArgumentException($"Node category {category} is not a combat node", nameof(category));
            }
            EncounterData encounter = PickEncounter(category);
            CombatRequest request = new CombatRequest(this.player, this.currentHealth, this.maxHealth, this.deck, encounter.Enemies, this.seed, this.combatCount, combatKind);
            this.pendingCombat = request;
            this.combatCount++;
            return request;
        }
        public void ApplyCombatOutcome(CombatOutcome outcome)
        {
            if(outcome == null)
            {
                throw new ArgumentNullException(nameof(outcome));
            }
            if (!HasPendingCombat)
            {
                throw new InvalidOperationException("There is no pending compat to apply outcome");
            }
            this.currentHealth = Math.Max(0, Math.Min(outcome.FinalHealth, this.maxHealth));
            this.gold += outcome.GoldClaimed;
            if(outcome.CardClaimed != null)
            {
                this.deck.Add(outcome.CardClaimed);
            }
            if(outcome.Result == CombatResult.Victory)
            {
                this.combatsWon++;
                if(this.pendingCombat.Kind == CombatKind.Boss)
                {
                    this.result = RunResult.Victory;
                }
            }
            else if(outcome.Result == CombatResult.Defeat)
            {
                this.result = RunResult.Defeat;
            }
            this.pendingCombat = null;
        }
        public int Rest()
        {
            if (IsOver)
            {
                throw new InvalidOperationException($"Cannot rest: the run is over ({this.result}).");
            }
            int amount = this.maxHealth * this.config.RestHealPercent / 100;
            int healed = Math.Min(amount, this.maxHealth - this.currentHealth);
            this.currentHealth += healed;
            return healed;
        }
    }
}
