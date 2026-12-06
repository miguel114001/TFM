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
        public const string ShopSeedContext = "shop";
        public const string EventSeedContext = "event";
        public const string EventCardSeedContext = "event-card";
        public const string RelicSeedContext = "relic";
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
        private readonly HashSet<MapNode> seenNodes = new HashSet<MapNode>();
        private int shopCount = 0;
        private ShopOffer currentShop;
        private readonly HashSet<EventData> seenEvents = new HashSet<EventData>();
        private int eventCount;
        private EventData currentEvent;
        private bool eventResolved;
        private readonly List<RelicData> relics = new List<RelicData>();
        private RelicData pendingRelicReward;
        private int relicRollCount;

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
        public int ShopCount => this.shopCount;
        public ShopOffer CurrentShop => this.currentShop;
        public EventData CurrentEvent => this.currentEvent;
        public bool IsEventResolved => this.eventResolved;
        public int EventCount => this.eventCount;
        public IReadOnlyList<RelicData> Relics => this.relics;
        public RelicData PendingRelicReward => this.pendingRelicReward;


        public bool CanRevealMore
        {
            get
            {
                MapGraph graph = this.progress.Graph;
                int highest = MapVisibility.GetHighestFloor(graph, this.seenNodes);
                return MapVisibility.HasHiddenAbove(graph, this.seenNodes, highest);
            }
        }

        public int RestHealAmount
        {
            get
            {
                int amount = this.maxHealth * this.config.RestHealPercent / 100;
                return Math.Min(amount, this.maxHealth - this.currentHealth);
            }
        }

        public bool CanRemoveCards
        {
            get
            {
                if (IsOver || this.deck.Count <= this.config.MinDeckSize)
                {
                    return false;
                }
                foreach (CardData card in this.deck)
                {
                    if (!card.IsCursed)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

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
            foreach(MapNode mapNode in this.progress.Graph.StartNodes)
            {
                MapVisibility.AddReachable(mapNode, config.MapConfig.VisionSteps, this.seenNodes);
            }
            this.progress.Moved += OnMoved;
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
            CombatRequest request = new CombatRequest(this.player, this.currentHealth, this.maxHealth, this.deck, encounter.Enemies, this.seed, this.combatCount, combatKind, this.relics);
            this.pendingRelicReward = combatKind == CombatKind.Elite ? PickRelicReward() : null;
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
            if (outcome.Result == CombatResult.Victory && outcome.RelicClaimed && this.pendingRelicReward != null)
            {
                AcquireRelic(this.pendingRelicReward);
            }
            this.pendingRelicReward = null;
            this.pendingCombat = null;
        }
        public int Rest()
        {
            if (IsOver)
            {
                throw new InvalidOperationException($"Cannot rest: the run is over ({this.result}).");
            }
            int healed = RestHealAmount;
            this.currentHealth += healed;
            return healed;
        }

        public bool CanRemoveCard(int index)
        {
            return CanRemoveCards
                && index >= 0
                && index < this.deck.Count
                && !this.deck[index].IsCursed;
        }

        public CardData RemoveCard(int index)
        {
            if (!CanRemoveCard(index))
            {
                throw new InvalidOperationException($"Cannot remove the card at index {index}.");
            }
            CardData removed = this.deck[index];
            this.deck.RemoveAt(index);
            return removed;
        }
        private void OnMoved(MapNode node)
        {
            MapVisibility.AddReachable(node, this.config.MapConfig.VisionSteps, this.seenNodes);
        }

        public bool IsTypeVisible(MapNode node)
        {
            return node != null
                && (MapVisibility.IsFixed(this.progress.Graph, node) || this.seenNodes.Contains(node));
        }

        public int GetSibylCost(SibylPayment payment)
        {
            switch (payment)
            {
                case SibylPayment.Gold:
                    return this.config.SibylGoldCost;
                case SibylPayment.Health:
                    return this.config.SibylHealthCost;
                default:
                    throw new ArgumentOutOfRangeException(nameof(payment), payment, "Unknown Sibyl payment.");
            }
        }

        public bool CanSingSibyl(SibylPayment payment)
        {
            if (IsOver || !CanRevealMore)
            {
                return false;
            }

            int cost = GetSibylCost(payment);
            if (payment == SibylPayment.Gold)
            {
                return this.gold >= cost;
            }
            return this.currentHealth > cost;
        }

        public int SingSibyl(SibylPayment payment)
        {
            if (!CanSingSibyl(payment))
            {
                throw new InvalidOperationException($"Cannot sing the Sibyl paying with {payment}.");
            }

            int cost = GetSibylCost(payment);
            if (payment == SibylPayment.Gold)
            {
                this.gold -= cost;
            }
            else
            {
                this.currentHealth -= cost;
            }

            return RevealFloors(this.config.MapConfig.RevealFloorCount);
        }
        private int RevealFloors(int count)
        {
            if(count <= 0)
            {
                return 0;
            }
            MapGraph graph = this.progress.Graph;
            int highest = MapVisibility.GetHighestFloor(graph, this.seenNodes);
            int last = graph.FloorCount - 2;
            int to = Math.Min(highest + count, last);
            int from = highest + 1;
            if(to < from)
            {
                return 0;
            }
            MapVisibility.AddFloors(graph, from, to, this.seenNodes);
            return to - from + 1;

        }
        public ShopOffer OpenShop()
        {
            if(IsOver || this.currentShop != null)
            {
                throw new InvalidOperationException($"Cannot open a shop: the run is over ({this.result}) or there is already an open shop.");
            }
            RandomStream stream = this.seed.CreateStream(ShopSeedContext, this.shopCount);
            CardPoolData pool = this.player.CardPool;
            if (pool == null)
            {
                throw new InvalidOperationException($"Player '{this.player.name}' has no card pool.");
            }
            List<CardData> choices = pool.Draw(stream, this.config.ShopCardCount);
            this.currentShop = new ShopOffer(choices);
            this.shopCount++;
            return this.currentShop;
        }
        public int GetCardPrice(CardData card)
        {
            if (card == null)
            {
                throw new ArgumentNullException(nameof(card));
            }
            if (card.IsCursed)
            {
                return this.config.ShopCursedCardPrice;
            }
            return this.config.ShopCardPrice;
        }
        public bool CanBuyCard(int index)
        {
            if (this.currentShop == null)
            {
                return false;
            }
            if (index < 0 || index >= this.currentShop.Cards.Count)
            {
                return false;
            }
            if (this.currentShop.IsSold(index))
            {
                return false;
            }
            CardData card = this.currentShop.Cards[index];
            int price = GetCardPrice(card);
            return this.gold >= price;
        }
        public CardData BuyCard(int index)
        {
            if (!CanBuyCard(index))
            {
                throw new InvalidOperationException($"Cannot buy the card at index {index}.");
            }
            CardData card = this.currentShop.Cards[index];
            int price = GetCardPrice(card);
            this.gold -= price;
            this.deck.Add(card);
            this.currentShop.MarkSold(index);
            return card;
        }
        public bool CanBuyRemoval()
        {
            if (this.currentShop == null)
            {
                return false;
            }
            if (this.currentShop.RemovalUsed)
            {
                return false;
            }
            return this.gold >= this.config.ShopCardRemovalPrice && CanRemoveCards;
        }
        public CardData BuyRemoval(int deckIndex)
        {
            if (!CanBuyRemoval())
            {
                throw new InvalidOperationException($"Cannot buy a card removal.");
            }
            CardData removed = RemoveCard(deckIndex);
            this.gold -= this.config.ShopCardRemovalPrice;
            this.currentShop.MarkRemovalUsed();
            return removed;
        }
        public void CloseShop()
        {
            if (this.currentShop == null)
            {
                return;
            }
            this.currentShop = null;
        }
        private List<CardData> GetCursedPoolCards()
        {
            List<CardData> cursed = new List<CardData>();
            CardPoolData pool = this.player.CardPool;
            if (pool == null)
            {
                return cursed;
            }
            foreach (CardData card in this.player.CardPool.Cards)
            {
                if (card != null && card.IsCursed)
                {
                    cursed.Add(card);
                }
            }
            return cursed;
        }
        public EventData OpenEvent()
        {
            if (IsOver)
            {
                throw new InvalidOperationException($"Cannot open an event: the run is over ({this.result}).");
            }
            if(this.currentEvent != null)
            {
                throw new InvalidOperationException("There is already an open event.");
            }
            EventPoolData pool = this.config.EventPool;
            if(pool == null)
            {
                throw new InvalidOperationException($"Run config '{this.config.name}' has no event pool.");
            }
            RandomStream stream = this.seed.CreateStream(EventSeedContext, this.eventCount);
            EventData picked = pool.PickRandomEvent(stream, this.seenEvents);
            if(picked == null)
            {
                throw new InvalidOperationException($"Event pool '{pool.name}' has no events.");
            }
            this.seenEvents.Add(picked);
            this.eventCount++;
            this.currentEvent = picked;
            this.eventResolved = false;
            return picked;
        }
        public bool CanChooseEventOption(int optionIndex)
        {
            if (IsOver || this.currentEvent == null || this.eventResolved)
            {
                return false;
            }
            if (optionIndex < 0 || optionIndex >= this.currentEvent.Options.Count)
            {
                return false;
            }
            int simGold = this.gold;
            int simHealth = this.currentHealth;
            int simMaxHealth = this.maxHealth;
            foreach(EventOutcome outcome in this.currentEvent.Options[optionIndex].Outcomes)
            {
                int amount = outcome.Amount;
                switch (outcome.Type)
                {
                    case EventOutcomeType.GainGold:
                        simGold += amount;
                        break;
                    case EventOutcomeType.LoseGold:
                        if(simGold < amount)
                        {
                            return false;
                        }
                        simGold -= amount;
                        break;
                    case EventOutcomeType.GainHealth:
                        simHealth = Math.Min(simHealth + amount, simMaxHealth);
                        break;
                    case EventOutcomeType.LoseHealth:
                        if(simHealth <= amount)
                        {
                            return false;
                        }
                        simHealth -= amount;
                        break;
                    case EventOutcomeType.GainMaxHealth:
                        simMaxHealth += amount;
                        simHealth += amount;
                        break;
                    case EventOutcomeType.LoseMaxHealth:
                        if(simMaxHealth - amount < this.config.MinMaxHealth)
                        {
                            return false;
                        }
                        simMaxHealth -= amount;
                        simHealth = Math.Min(simHealth, simMaxHealth);
                        break;
                    case EventOutcomeType.AddCard:
                        if(outcome.Card == null)
                        {
                            return false;
                        }
                        break;
                    case EventOutcomeType.AddRandomCursedCard:
                        if(GetCursedPoolCards().Count == 0)
                        {
                            return false;
                        }
                        break;
                    case EventOutcomeType.RevealFloors:
                        break;
                }
            }
            return true;
        }
        public EventResolution ChooseEventOption(int optionIndex)
        {
            if(!CanChooseEventOption(optionIndex))
            {
                throw new InvalidOperationException($"Cannot choose option {optionIndex} of the current event.");
            }
            EventOption option = this.currentEvent.Options[optionIndex];
            EventResolution resolution = new EventResolution(option);
            RandomStream cardStream = null;
            foreach(EventOutcome outcome in option.Outcomes)
            {
                int amount = outcome.Amount;
                switch (outcome.Type)
                {
                    case EventOutcomeType.GainGold:
                        this.gold += amount;
                        break;
                    case EventOutcomeType.LoseGold:
                        this.gold -= amount;
                        break;
                    case EventOutcomeType.GainHealth:
                        this.currentHealth = Math.Min(this.currentHealth + amount, this.maxHealth);
                        break;
                    case EventOutcomeType.LoseHealth:
                        this.currentHealth -= amount;
                        break;
                    case EventOutcomeType.GainMaxHealth:
                        GainMaxHealth(amount);
                        break;
                    case EventOutcomeType.LoseMaxHealth:
                        this.maxHealth -= amount;
                        this.currentHealth = Math.Min(this.currentHealth, this.maxHealth);
                        break;
                    case EventOutcomeType.AddCard:
                        if(outcome.Card != null)
                        {
                            this.deck.Add(outcome.Card);
                            resolution.AddCard(outcome.Card);
                        }
                        break;
                    case EventOutcomeType.AddRandomCursedCard:
                        if(cardStream == null)
                        {
                            cardStream = this.seed.CreateStream(EventCardSeedContext, this.eventCount - 1);
                        }
                        List<CardData> cursedPool = GetCursedPoolCards();
                        CardData picked = cursedPool[cardStream.Next(0, cursedPool.Count)];
                        this.deck.Add(picked);
                        resolution.AddCard(picked);
                        break;
                    case EventOutcomeType.RevealFloors:
                        int revealed = RevealFloors(amount);
                        resolution.AddFloors(revealed);
                        break;
                }
            }
            this.eventResolved = true;
            return resolution;
        }
        public void CloseEvent()
        {
            if(this.currentEvent == null)
            {
                throw new InvalidOperationException("There is no open event to close.");
            }
            if(!this.eventResolved)
            {
                throw new InvalidOperationException("Cannot close the current event: it has not been resolved yet.");
            }
            this.currentEvent = null;
            this.eventResolved = false;
        }
        internal void GainMaxHealth(int amount)
        {
            if(amount <= 0)
            {
                return;
            }
            this.maxHealth += amount;
            this.currentHealth += amount;
        }
        public bool HasRelic(RelicData relic)
        {
            return relic != null && this.relics.Contains(relic);
        }
        public void AcquireRelic(RelicData relic)
        {
            if(relic == null)
            {
                throw new ArgumentNullException(nameof(relic));
            }
            if (HasRelic(relic))
            {
                throw new InvalidOperationException($"The run already has the relic '{relic.name}'.");
            }
            this.relics.Add(relic);
            relic.OnAcquire(this);
        }
        private RelicData PickRelicReward()
        {
            RelicPoolData pool = this.config.RelicPool;
            if(pool == null)
            {
                return null;
            }
            RandomStream stream = this.seed.CreateStream(RelicSeedContext, this.relicRollCount);
            this.relicRollCount ++;
            return pool.Pick(stream, this.relics);
        }
    }
    
}
