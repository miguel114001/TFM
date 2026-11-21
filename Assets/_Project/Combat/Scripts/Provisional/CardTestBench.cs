using UnityEngine;
using AnadaEterna.Cards;
using AnadaEterna.Core;
using System.Collections.Generic;
using System;

namespace AnadaEterna.Combat
{
    public class CardTestBench : MonoBehaviour
    {
        [SerializeField] private CardData card;
        [SerializeField] private DeckData starterDeck;
        [SerializeField] private PlayerCharacterData playerData;
        [SerializeField] private CardData strikeCard;
        [SerializeField] private CardData leechCard;
        [SerializeField] private EnemyData enemyData;
        [SerializeField] private EnemyData nullSlotEnemyData;
        [SerializeField] private PlayerCharacterData reproPlayerData;
        private const int controllerTestDeckSize = 12;
        private const int testEnemyCount = 3;
        private const int testEnemyHealth = 30;
        private const int testEnemyDamage = 5;
        private const int enemyTurnPlayerHealth = 100;
        private const int enemyTurnWoundDamage = 10;

        private Deck deck;

        [ContextMenu("Log Card Text")]
        private void LogCardText()
        {
            if (card == null)
            {
                Debug.LogWarning("Card is not assigned.");
                return;
            }

            Debug.Log($"{CardTextFormatter.GetName(card)}: {CardTextFormatter.GetDescription(card)}");
        }

        [ContextMenu("Build Deck")]
        private void BuildDeck()
        {
            deck = new Deck(starterDeck);
            Debug.Log($"Deck built with {deck.Count} cards.");
        }

        [ContextMenu("Add Card To Deck")]
        private void AddCardToDeck()
        {
            if (deck == null)
            {
                Debug.LogWarning("Deck is not built, build the deck first.");
                return;
            }

            if (card == null)
            {
                Debug.LogWarning("Card is not assigned.");
                return;
            }

            var added = deck.AddCard(card);
            Debug.Log($"Add result: {(added != null)}. Deck now has {deck.Count} cards.");
        }

        [ContextMenu("Remove Card From Deck")]
        private void RemoveCardFromDeck()
        {
            if (deck == null)
            {
                Debug.LogWarning("Deck is not built, build the deck first.");
                return;
            }

            CardInstance instance = null;
            foreach (var cardInstance in deck.DeckCards)
            {
                if (cardInstance.Data == card)
                {
                    instance = cardInstance;
                    break;
                }
            }

            if (instance == null)
            {
                Debug.LogWarning("No instance of the assigned card found in the deck.");
                return;
            }

            Debug.Log($"Remove result: {deck.RemoveCard(instance)}. Deck now has {deck.Count} cards.");
        }

        [ContextMenu("Log Deck")]
        private void LogDeck()
        {
            if (deck == null)
            {
                Debug.LogWarning("Deck is not built, build the deck first.");
                return;
            }

            Debug.Log($"Deck has {deck.Count} cards.");
            for (int i = 0; i < deck.DeckCards.Count; i++)
            {
                Debug.Log($"[{i}] {deck.DeckCards[i].Data.name}");
            }
            Debug.Log($"Copies of the assigned card: {deck.CountOf(card)}");
        }

        [ContextMenu("Test Random Streams")]
        private void TestRandomStreams()
        {
            var testSeed = new RunSeed(12345);

            CheckSameSequence(testSeed, "combat", 0);

            CheckStreamRow(testSeed, "combat", 0, 59, 57, 64, 42, 7);
            CheckStreamRow(testSeed, "combat", 1, 42, 1, 58, 90, 34);
            CheckStreamRow(testSeed, "map", 0, 79, 32, 93, 47, 79);
            CheckStreamRow(new RunSeed(12346), "combat", 0, 48, 34, 7, 94, 6);
            CheckStreamRow(new RunSeed(-1), "combat", 0, 56, 46, 18, 5, 52);
            CheckStreamRow(new RunSeed(0), "combat", 0, 61, 57, 52, 0, 60);

            CheckDifferentSequence("different context", testSeed, "combat", 0, testSeed, "map", 0);
            CheckDifferentSequence("different index", testSeed, "combat", 0, testSeed, "combat", 1);
            CheckDifferentSequence("different seed", testSeed, "combat", 0, new RunSeed(12346), "combat", 0);

            CheckShuffle(testSeed, "combat", 0);
        }
        private static void CheckStreamRow(RunSeed seed, string context, int index, params int[] expected)
        {
            var stream = seed.CreateStream(context, index);
            var actual = new int[5];
            for (int i = 0; i < actual.Length; i++)
            {
                actual[i] = stream.Next(0, 100);
            }

            bool matches = expected.Length == actual.Length;
            for (int i = 0; matches && i < actual.Length; i++)
            {
                matches = actual[i] == expected[i];
            }

            string detail = $"{context}[{index}] got {string.Join(", ", actual)}, expected {string.Join(", ", expected)}";
            if (matches)
            {
                Debug.Log($"OK   {detail}");
            }
            else
            {
                Debug.LogError($"FAIL {detail}");
            }
        }
        private static void CheckDifferentSequence(
            string label,
            RunSeed seedA, string contextA, int indexA,
            RunSeed seedB, string contextB, int indexB)
        {
            var streamA = seedA.CreateStream(contextA, indexA);
            var streamB = seedB.CreateStream(contextB, indexB);

            bool different = false;
            for (int i = 0; i < 20; i++)
            {
                if (streamA.Next(0, 100) != streamB.Next(0, 100))
                {
                    different = true;
                }
            }

            if (different)
            {
                Debug.Log($"OK   {label} gives different sequences");
            }
            else
            {
                Debug.LogError($"FAIL {label} gives the same sequence");
            }
        }
        private static void CheckSameSequence(RunSeed seed, string context, int index)
        {
            var first = seed.CreateStream(context, index);
            var second = seed.CreateStream(context, index);

            bool same = true;
            for (int i = 0; same && i < 20; i++)
            {
                same = first.Next(0, 100) == second.Next(0, 100);
            }

            if (same)
            {
                Debug.Log($"OK   same parameters give the same sequence ({context}[{index}])");
            }
            else
            {
                Debug.LogError($"FAIL same parameters give different sequences ({context}[{index}])");
            }
        }

        private static void CheckShuffle(RunSeed seed, string context, int index)
        {
            var first = new List<int>();
            var second = new List<int>();
            for (int i = 0; i < 10; i++)
            {
                first.Add(i);
                second.Add(i);
            }

            seed.CreateStream(context, index).Shuffle(first);
            seed.CreateStream(context, index).Shuffle(second);

            bool reproducible = true;
            for (int i = 0; i < first.Count; i++)
            {
                if (first[i] != second[i])
                {
                    reproducible = false;
                }
            }

            var sorted = new List<int>(first);
            sorted.Sort();
            bool permutation = sorted.Count == 10;
            for (int i = 0; permutation && i < sorted.Count; i++)
            {
                if (sorted[i] != i)
                {
                    permutation = false;
                }
            }

            string order = string.Join(", ", first);
            if (reproducible && permutation)
            {
                Debug.Log($"OK   shuffle is reproducible and keeps all elements ({context}[{index}]): {order}");
            }
            else
            {
                Debug.LogError($"FAIL shuffle reproducible={reproducible}, permutation={permutation} ({context}[{index}]): {order}");
            }
        }

        [ContextMenu("Test Combat Character")]
        private void TestCombatCharacter()
        {
            var character = new CombatCharacter(20);
            int healthChangedCount = 0;
            int diedCount = 0;
            bool argumentsAreCharacter = true;

            character.HealthChanged += sender =>
            {
                healthChangedCount++;
                argumentsAreCharacter &= sender == character;
            };
            character.Died += sender =>
            {
                diedCount++;
                argumentsAreCharacter &= sender == character;
            };

            void CheckStep(string step, int expectedHealth, int expectedHealthChanged, int expectedDied)
            {
                bool matches = character.CurrentHealth == expectedHealth
                    && character.IsAlive == (expectedHealth > 0)
                    && healthChangedCount == expectedHealthChanged
                    && diedCount == expectedDied;

                string detail = $"{step}: got health {character.CurrentHealth}, HealthChanged {healthChangedCount}, Died {diedCount}; "
                    + $"expected health {expectedHealth}, HealthChanged {expectedHealthChanged}, Died {expectedDied}";
                if (matches)
                {
                    Debug.Log($"OK   {detail}");
                }
                else
                {
                    Debug.LogError($"FAIL {detail}");
                }
            }

            character.TakeDamage(5);
            CheckStep("damage 5", 15, 1, 0);

            character.TakeDamage(0);
            CheckStep("damage 0", 15, 1, 0);

            character.TakeDamage(-3);
            CheckStep("damage -3", 15, 1, 0);

            character.Heal(3);
            CheckStep("heal 3", 18, 2, 0);

            character.Heal(100);
            CheckStep("heal 100", 20, 3, 0);

            character.Heal(5);
            CheckStep("heal at full health", 20, 3, 0);

            character.TakeDamage(100);
            CheckStep("damage 100", 0, 4, 1);

            character.TakeDamage(5);
            CheckStep("damage on dead", 0, 4, 1);

            character.Heal(5);
            CheckStep("heal on dead", 0, 4, 1);

            if (argumentsAreCharacter)
            {
                Debug.Log("OK   event argument is the character itself");
            }
            else
            {
                Debug.LogError("FAIL event argument is not the character itself");
            }

            CheckInvalidMaxHealth(0);
            CheckInvalidMaxHealth(-1);
            CheckCurrentHealthConstructor();
        }

        private static void CheckCurrentHealthConstructor()
        {
            var lowest = new CombatCharacter(10, 1);
            CheckValue("new CombatCharacter(10, 1): CurrentHealth", lowest.CurrentHealth, 1);
            CheckValue("new CombatCharacter(10, 1): MaxHealth", lowest.MaxHealth, 10);
            CheckValue("new CombatCharacter(10, 1): IsAlive", lowest.IsAlive, true);

            var full = new CombatCharacter(10, 10);
            CheckValue("new CombatCharacter(10, 10): CurrentHealth", full.CurrentHealth, 10);
            CheckValue("new CombatCharacter(10, 10): MaxHealth", full.MaxHealth, 10);
            CheckValue("new CombatCharacter(10, 10): IsAlive", full.IsAlive, true);

            CheckThrowsArgumentOutOfRange("new CombatCharacter(10, 0)", () => { _ = new CombatCharacter(10, 0); }, "currentHealth");
            CheckThrowsArgumentOutOfRange("new CombatCharacter(10, -1)", () => { _ = new CombatCharacter(10, -1); }, "currentHealth");
            CheckThrowsArgumentOutOfRange("new CombatCharacter(10, 11)", () => { _ = new CombatCharacter(10, 11); }, "currentHealth");

            // Both values are invalid: the error must be about maxHealth
            CheckThrowsArgumentOutOfRange("new CombatCharacter(0, 0)", () => { _ = new CombatCharacter(0, 0); }, "maxHealth");
            CheckThrowsArgumentOutOfRange("new CombatCharacter(-1, 1)", () => { _ = new CombatCharacter(-1, 1); }, "maxHealth");

            var wounded = new CombatCharacter(10, 4);
            wounded.Heal(100);
            CheckValue("new CombatCharacter(10, 4) then Heal(100): CurrentHealth", wounded.CurrentHealth, 10);
        }

        private static void CheckInvalidMaxHealth(int maxHealth)
        {
            string thrown = "nothing";
            try
            {
                _ = new CombatCharacter(maxHealth);
            }
            catch (System.Exception exception)
            {
                thrown = exception.GetType().Name;
            }

            string detail = $"new CombatCharacter({maxHealth}) threw {thrown}";
            if (thrown == nameof(System.ArgumentOutOfRangeException))
            {
                Debug.Log($"OK   {detail}");
            }
            else
            {
                Debug.LogError($"FAIL {detail}, expected ArgumentOutOfRangeException");
            }
        }

        [ContextMenu("Test Player Data")]
        private void TestPlayerData()
        {
            if (playerData == null)
            {
                Debug.LogError("PlayerData is not assigned.");
                return;
            }
            var character = new CombatCharacter(playerData.MaxHealth);
            if (character.MaxHealth == playerData.MaxHealth && character.CurrentHealth == playerData.MaxHealth)
            {
                Debug.Log($"OK   PlayerCharacterData MaxHealth {playerData.MaxHealth} matches CombatCharacter MaxHealth {character.MaxHealth} and CurrentHealth {character.CurrentHealth}");
            }
            else
            {
                Debug.LogWarning($"FAIL PlayerCharacterData MaxHealth {playerData.MaxHealth} does not match CombatCharacter MaxHealth {character.MaxHealth} or CurrentHealth {character.CurrentHealth}");
            }

        }

        [ContextMenu("Test Combat Deck")]
        private void TestCombatDeck()
        {
            if (card == null)
            {
                Debug.LogWarning("Card is not assigned.");
                return;
            }

            CheckCombatDeckFiveCards(card);
            CheckCombatDeckHandLimit(card);
            CheckCombatDeckReproducibility(card);
            CheckCombatDeckArguments(card);
        }

        // Returns a fixed stream so every run of the test starts from the same shuffle.
        private static RandomStream CreateShuffleStream(int seedValue = 12345)
        {
            return new RunSeed(seedValue).CreateStream("shuffle", 0);
        }

        private static Deck BuildTestDeck(CardData cardData, int cardCount)
        {
            var testDeck = new Deck();
            for (int i = 0; i < cardCount; i++)
            {
                testDeck.AddCard(cardData);
            }

            return testDeck;
        }

        private static void ReportCheck(bool passed, string detail)
        {
            if (passed)
            {
                Debug.Log($"OK   {detail}");
            }
            else
            {
                Debug.LogError($"FAIL {detail}");
            }
        }

        private static void CheckValue<T>(string step, T got, T expected)
        {
            ReportCheck(EqualityComparer<T>.Default.Equals(got, expected), $"{step}: got {got}, expected {expected}");
        }

        // Checks the size of the three piles and that no card was lost or duplicated.
        private static void CheckPileCounts(string step, Deck sourceDeck, CombatDeck combatDeck, int expectedHand, int expectedDraw, int expectedDiscard)
        {
            int hand = combatDeck.Hand.Count;
            int draw = combatDeck.DrawPile.Count;
            int discard = combatDeck.DiscardPile.Count;
            int total = hand + draw + discard;

            bool matches = hand == expectedHand
                && draw == expectedDraw
                && discard == expectedDiscard
                && total == sourceDeck.Count;

            ReportCheck(matches, $"{step}: got hand {hand}, draw {draw}, discard {discard}, total {total}; "
                + $"expected hand {expectedHand}, draw {expectedDraw}, discard {expectedDiscard}, total {sourceDeck.Count}");
        }

        private static bool SameInstances(IReadOnlyList<CardInstance> first, IReadOnlyList<CardInstance> second)
        {
            if (first.Count != second.Count)
            {
                return false;
            }

            for (int i = 0; i < first.Count; i++)
            {
                if (!ReferenceEquals(first[i], second[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private static void CheckCombatDeckFiveCards(CardData cardData)
        {
            var sourceDeck = BuildTestDeck(cardData, 5);
            var snapshot = new List<CardInstance>(sourceDeck.DeckCards);
            var combatDeck = new CombatDeck(sourceDeck, CreateShuffleStream());

            CheckPileCounts("5 cards, constructor", sourceDeck, combatDeck, 0, 5, 0);

            CheckValue("5 cards, draw 2 returns", combatDeck.DrawCards(2), 2);
            CheckPileCounts("5 cards, after draw 2", sourceDeck, combatDeck, 2, 3, 0);

            CheckValue("5 cards, discard a card from the hand returns", combatDeck.DiscardCard(combatDeck.Hand[0]), true);
            CheckPileCounts("5 cards, after discarding one", sourceDeck, combatDeck, 1, 3, 1);

            CheckValue("5 cards, discard hand returns", combatDeck.DiscardHand(), 1);
            CheckPileCounts("5 cards, after discarding the hand", sourceDeck, combatDeck, 0, 3, 2);

            CheckValue("5 cards, draw 5 (reshuffles the discard) returns", combatDeck.DrawCards(5), 5);
            CheckPileCounts("5 cards, after draw 5", sourceDeck, combatDeck, 5, 0, 0);

            CheckValue("5 cards, draw with everything in the hand returns", combatDeck.DrawCards(1), 0);
            CheckPileCounts("5 cards, after the empty draw", sourceDeck, combatDeck, 5, 0, 0);

            ReportCheck(SameInstances(sourceDeck.DeckCards, snapshot), "5 cards, deck keeps the same count and the same instances");
        }

        private static void CheckCombatDeckHandLimit(CardData cardData)
        {
            var sourceDeck = BuildTestDeck(cardData, 13);
            var snapshot = new List<CardInstance>(sourceDeck.DeckCards);
            var combatDeck = new CombatDeck(sourceDeck, CreateShuffleStream());

            CheckValue("13 cards, draw 12 returns", combatDeck.DrawCards(12), 12);
            CheckPileCounts("13 cards, after draw 12", sourceDeck, combatDeck, 10, 1, 2);

            ReportCheck(SameInstances(sourceDeck.DeckCards, snapshot), "13 cards, deck keeps the same count and the same instances");
        }

        // Draws the whole deck twice with a discard in between, so the second half comes from a reshuffle.
        // The deck size must equal the hand limit so every drawn card is recorded in order.
        private static List<CardInstance> RecordDrawOrder(Deck sourceDeck, RandomStream stream)
        {
            var combatDeck = new CombatDeck(sourceDeck, stream);
            var order = new List<CardInstance>();

            combatDeck.DrawCards(sourceDeck.Count);
            order.AddRange(combatDeck.Hand);
            combatDeck.DiscardHand();
            combatDeck.DrawCards(sourceDeck.Count);
            order.AddRange(combatDeck.Hand);

            return order;
        }

        private static void CheckCombatDeckReproducibility(CardData cardData)
        {
            var sourceDeck = BuildTestDeck(cardData, CombatDeck.MaxHandSize);

            var first = RecordDrawOrder(sourceDeck, CreateShuffleStream());
            var second = RecordDrawOrder(sourceDeck, CreateShuffleStream());
            var otherSeed = RecordDrawOrder(sourceDeck, CreateShuffleStream(54321));

            ReportCheck(SameInstances(first, second), "same stream gives the same draw order, reshuffle included");
            ReportCheck(!SameInstances(first, otherSeed), "a different seed changes the draw order");
        }

        private static void CheckCombatDeckArguments(CardData cardData)
        {
            var sourceDeck = BuildTestDeck(cardData, 5);
            var combatDeck = new CombatDeck(sourceDeck, CreateShuffleStream());
            combatDeck.DrawCards(2);

            CheckValue("draw 0 returns", combatDeck.DrawCards(0), 0);
            CheckValue("draw -1 returns", combatDeck.DrawCards(-1), 0);
            CheckValue("discard null returns", combatDeck.DiscardCard(null), false);
            CheckValue("discard a card that is not in the hand returns", combatDeck.DiscardCard(combatDeck.DrawPile[0]), false);
            CheckPileCounts("invalid arguments leave the piles unchanged", sourceDeck, combatDeck, 2, 3, 0);

            var stream = CreateShuffleStream();
            CheckThrowsArgumentNull("constructor with null deck", () => { _ = new CombatDeck(null, stream); }, "deck");
            CheckThrowsArgumentNull("constructor with null stream", () => { _ = new CombatDeck(sourceDeck, null); }, "shuffleStream");
        }

        private static void CheckThrowsArgumentNull(string step, System.Action action, string expectedParameter)
        {
            string thrown = "nothing";
            string parameter = null;
            try
            {
                action();
            }
            catch (System.Exception exception)
            {
                thrown = exception.GetType().Name;
                parameter = (exception as System.ArgumentNullException)?.ParamName;
            }

            ReportCheck(thrown == nameof(System.ArgumentNullException) && parameter == expectedParameter,
                $"{step} threw {thrown} (parameter '{parameter}'), expected ArgumentNullException (parameter '{expectedParameter}')");
        }

        private static List<CombatEnemy> CreateTestEnemies(EnemyData enemyData)
        {
            var enemies = new List<CombatEnemy>();
            for (int i = 0; i < testEnemyCount; i++)
            {
                enemies.Add(new CombatEnemy(enemyData));
            }
            return enemies;
        }

        private static RandomStream CreateTestCombatStream(int seedValue = 12345)
        {
            return new RunSeed(seedValue).CreateStream("combat");
        }

        // Like CheckThrowsArgumentNull, but expects exactly ArgumentException and not a derived type.
        private static void CheckThrowsArgument(string step, Action action, string expectedParamName)
        {
            try
            {
                action();
            }
            catch (Exception e)
            {
                bool matches = e.GetType() == typeof(ArgumentException)
                    && ((ArgumentException)e).ParamName == expectedParamName;
                ReportCheck(matches, $"{step}: got {e.GetType().Name} (param '{(e as ArgumentException)?.ParamName}'); "
                    + $"expected ArgumentException (param '{expectedParamName}')");
                return;
            }
            ReportCheck(false, $"{step}: nothing was thrown; expected ArgumentException (param '{expectedParamName}')");
        }

        // Assumes the assigned player data gives 3 energy and 5 cards per turn.
        // Each subtest creates its own player because the enemy turns damage it.
        [ContextMenu("Test Combat Controller")]
        private void TestCombatController()
        {
            if (this.playerData == null)
            {
                Debug.LogWarning("PlayerData is not assigned.");
                return;
            }

            if (this.card == null)
            {
                Debug.LogWarning("Card is not assigned.");
                return;
            }
            if (this.enemyData == null)
            {
                Debug.LogWarning("EnemyData is not assigned.");
                return;
            }

            CheckCombatControllerTurnFlow(this.playerData, this.enemyData, this.card);
            CheckCombatControllerBeforeStart(this.playerData, this.enemyData, this.card);
            CheckCombatControllerArguments(this.playerData, this.enemyData, this.card);
            CheckCombatControllerEnemies(this.playerData, this.enemyData, this.card);
        }

        private static CombatController CreateTestController(PlayerCharacterData data, EnemyData enemyData, CombatCharacter playerCharacter, Deck sourceDeck)
        {
            return new CombatController(
                data,
                playerCharacter,
                CreateTestEnemies(enemyData),
                new CombatDeck(sourceDeck, CreateShuffleStream()),
                CreateTestCombatStream(),
                new CycleEnemyActionSource());
        }

        private static void CheckControllerState(string step, CombatController controller, CombatPhase expectedPhase, int expectedTurn, int expectedEnergy)
        {
            bool matches = controller.Phase == expectedPhase
                && controller.TurnNumber == expectedTurn
                && controller.CurrentEnergy == expectedEnergy;

            ReportCheck(matches, $"{step}: got phase {controller.Phase}, turn {controller.TurnNumber}, energy {controller.CurrentEnergy}; "
                + $"expected phase {expectedPhase}, turn {expectedTurn}, energy {expectedEnergy}");
        }

        private static void CheckCombatControllerTurnFlow(PlayerCharacterData data, EnemyData enemyData, CardData cardData)
        {
            var playerCharacter = new CombatCharacter(enemyTurnPlayerHealth);
            var sourceDeck = BuildTestDeck(cardData, controllerTestDeckSize);
            var controller = CreateTestController(data, enemyData, playerCharacter, sourceDeck);
            var combatDeck = controller.CombatDeck;

            CheckControllerState("constructor", controller, CombatPhase.NotStarted, 0, 0);
            CheckPileCounts("constructor", sourceDeck, combatDeck, 0, controllerTestDeckSize, 0);
            CheckValue("constructor: PlayerData is the same reference", ReferenceEquals(controller.PlayerData, data), true);

            controller.StartCombat();
            CheckControllerState("StartCombat", controller, CombatPhase.PlayerTurn, 1, 3);
            CheckPileCounts("StartCombat", sourceDeck, combatDeck, 5, 7, 0);

            controller.StartCombat();
            CheckControllerState("StartCombat twice", controller, CombatPhase.PlayerTurn, 1, 3);
            CheckPileCounts("StartCombat twice", sourceDeck, combatDeck, 5, 7, 0);

            CheckValue("CanSpendEnergy(3)", controller.CanSpendEnergy(3), true);
            CheckValue("CanSpendEnergy(4)", controller.CanSpendEnergy(4), false);
            CheckValue("CanSpendEnergy(-1)", controller.CanSpendEnergy(-1), false);
            CheckControllerState("CanSpendEnergy has no side effects", controller, CombatPhase.PlayerTurn, 1, 3);

            CheckValue("spend 2 returns", controller.TrySpendEnergy(2), true);
            CheckControllerState("spend 2", controller, CombatPhase.PlayerTurn, 1, 1);
            CheckPileCounts("spend 2", sourceDeck, combatDeck, 5, 7, 0);

            CheckValue("spend 2 again returns", controller.TrySpendEnergy(2), false);
            CheckControllerState("spend 2 again", controller, CombatPhase.PlayerTurn, 1, 1);
            CheckPileCounts("spend 2 again", sourceDeck, combatDeck, 5, 7, 0);

            CheckValue("spend 0 returns", controller.TrySpendEnergy(0), true);
            CheckControllerState("spend 0", controller, CombatPhase.PlayerTurn, 1, 1);

            CheckValue("spend -1 returns", controller.TrySpendEnergy(-1), false);
            CheckControllerState("spend -1", controller, CombatPhase.PlayerTurn, 1, 1);

            controller.EndPlayerTurn();
            CheckControllerState("EndPlayerTurn", controller, CombatPhase.PlayerTurn, 2, 3);
            CheckPileCounts("EndPlayerTurn", sourceDeck, combatDeck, 5, 2, 5);

            controller.EndPlayerTurn();
            CheckControllerState("EndPlayerTurn with reshuffle", controller, CombatPhase.PlayerTurn, 3, 3);
            CheckPileCounts("EndPlayerTurn with reshuffle", sourceDeck, combatDeck, 5, 7, 0);
        }

        private static void CheckCombatControllerBeforeStart(PlayerCharacterData data, EnemyData enemyData, CardData cardData)
        {
            var playerCharacter = new CombatCharacter(data.MaxHealth);
            var sourceDeck = BuildTestDeck(cardData, controllerTestDeckSize);
            var controller = CreateTestController(data, enemyData, playerCharacter, sourceDeck);

            controller.EndPlayerTurn();
            CheckControllerState("EndPlayerTurn before StartCombat", controller, CombatPhase.NotStarted, 0, 0);
            CheckPileCounts("EndPlayerTurn before StartCombat", sourceDeck, controller.CombatDeck, 0, controllerTestDeckSize, 0);

            CheckValue("spend 1 before StartCombat returns", controller.TrySpendEnergy(1), false);
            CheckControllerState("spend 1 before StartCombat", controller, CombatPhase.NotStarted, 0, 0);
              CheckValue("CanSpendEnergy(0) before StartCombat", controller.CanSpendEnergy(0), false);
        }

        private static void CheckCombatControllerArguments(PlayerCharacterData data, EnemyData enemyData, CardData cardData)
        {
            var playerCharacter = new CombatCharacter(data.MaxHealth);
            var sourceDeck = BuildTestDeck(cardData, controllerTestDeckSize);
            var combatDeck = new CombatDeck(sourceDeck, CreateShuffleStream());
            var enemies = CreateTestEnemies(enemyData);
            var combatStream = CreateTestCombatStream();
            var actionSource = new CycleEnemyActionSource();

            CheckThrowsArgumentNull("constructor with null player data", () => { _ = new CombatController(null, playerCharacter, enemies, combatDeck, combatStream, actionSource); }, "playerData");
            CheckThrowsArgumentNull("constructor with null player character", () => { _ = new CombatController(data, null, enemies, combatDeck, combatStream, actionSource); }, "playerCharacter");
            CheckThrowsArgumentNull("constructor with null enemies", () => { _ = new CombatController(data, playerCharacter, null, combatDeck, combatStream, actionSource); }, "enemies");
            CheckThrowsArgumentNull("constructor with null deck", () => { _ = new CombatController(data, playerCharacter, enemies, null, combatStream, actionSource); }, "deck");
            CheckThrowsArgumentNull("constructor with null random stream", () => { _ = new CombatController(data, playerCharacter, enemies, combatDeck, null, actionSource); }, "randomStream");
            CheckThrowsArgumentNull("constructor with null enemy action source", () => { _ = new CombatController(data, playerCharacter, enemies, combatDeck, combatStream, null); }, "enemyActionSource");

            var enemiesWithNull = new List<CombatEnemy> { enemies[0], null };
            CheckThrowsArgument("constructor with a null element in enemies", () => { _ = new CombatController(data, playerCharacter, enemiesWithNull, combatDeck, combatStream, actionSource); }, "enemies");
        }
        private static void CheckCombatControllerEnemies(PlayerCharacterData data, EnemyData enemyData, CardData cardData)
        {
            var playerCharacter = new CombatCharacter(data.MaxHealth);
            var sourceDeck = BuildTestDeck(cardData, controllerTestDeckSize);
            var sourceEnemies = CreateTestEnemies(enemyData);
            var controller = new CombatController(data, playerCharacter, sourceEnemies,
                new CombatDeck(sourceDeck, CreateShuffleStream()), CreateTestCombatStream(), new CycleEnemyActionSource());

            CheckValue("Enemies count", controller.Enemies.Count, testEnemyCount);
            CheckValue("Enemies keeps the same enemies", ReferenceEquals(controller.Enemies[0], sourceEnemies[0]), true);

            sourceEnemies.Add(new CombatEnemy(enemyData));
            sourceEnemies[0] = null;
            CheckValue("Enemies count after changing the original list", controller.Enemies.Count, testEnemyCount);
            CheckValue("Enemies[0] after changing the original list is not null", controller.Enemies[0] != null, true);
        }

        // Assumes the assigned player data gives 3 energy per turn.
        // The only expected warnings come from calling StartCombat twice and spending -1.
        [ContextMenu("Test Energy Event")]
        private void TestEnergyEvent()
        {
            if (playerData == null)
            {
                Debug.LogWarning("PlayerData is not assigned.");
                return;
            }
            if (strikeCard == null)
            {
                Debug.LogWarning("Strike card is not assigned.");
                return;
            }
            if (enemyData == null)
            {
                Debug.LogWarning("EnemyData is not assigned.");
                return;
            }

            CheckEnergyChangedEvent(playerData, enemyData, strikeCard);
        }

        // Checks that EnergyChanged is raised only when the energy really changes.
        private static void CheckEnergyChangedEvent(PlayerCharacterData data, EnemyData enemyData, CardData strike)
        {
            var player = new CombatCharacter(enemyTurnPlayerHealth);
            var controller = CreateTurnController(data, strike, player, CreateTestEnemies(enemyData), new CycleEnemyActionSource());

            int energyChangedCount = 0;
            controller.EnergyChanged += () => energyChangedCount++;

            void CheckStep(string step, int expectedEvents, int expectedEnergy)
            {
                bool matches = energyChangedCount == expectedEvents
                    && controller.CurrentEnergy == expectedEnergy;

                ReportCheck(matches, $"{step}: got EnergyChanged {energyChangedCount}, energy {controller.CurrentEnergy}; "
                    + $"expected EnergyChanged {expectedEvents}, energy {expectedEnergy}");
                energyChangedCount = 0;
            }

            CheckStep("baseline", 0, 0);

            controller.StartCombat();
            CheckStep("StartCombat", 1, 3);

            controller.StartCombat();
            CheckStep("StartCombat twice", 0, 3);

            controller.TrySpendEnergy(2);
            CheckStep("spend 2", 1, 1);

            controller.TrySpendEnergy(2);
            CheckStep("spend 2 again (not enough energy)", 0, 1);

            controller.TrySpendEnergy(0);
            CheckStep("spend 0", 0, 1);

            controller.TrySpendEnergy(-1);
            CheckStep("spend -1", 0, 1);

            controller.EndPlayerTurn();
            CheckStep("EndPlayerTurn with energy 1 (refill)", 1, 3);

            controller.EndPlayerTurn();
            CheckStep("EndPlayerTurn with energy 3 (already full)", 0, 3);

            CardInstance strikeInstance = FindInHand(controller, strike);
            if (!CheckFound("Strike", strikeInstance)) return;

            int cost = strikeInstance.CardCost;
            if (cost <= 0)
            {
                ReportCheck(false, "precondition: Strike must cost more than 0 for this test");
                return;
            }

            controller.TryPlayCard(strikeInstance, controller.Enemies[0].Character);
            CheckStep("TryPlayCard Strike", 1, 3 - cost);
        }

        [ContextMenu("Test Play Card")]
        private void TestPlayCard()
        {
            if (playerData == null)
            {
                Debug.LogWarning("PlayerData is not assigned.");
                return;
            }
            if (strikeCard == null || leechCard == null)
            {
                Debug.LogWarning("Strike card and Leech card must be assigned.");
                return;
            }
            if (enemyData == null)
            {
                Debug.LogWarning("EnemyData is not assigned.");
                return;
            }

            CheckPlayCardNotPlayerTurn(playerData, enemyData, strikeCard, leechCard);
            CheckPlayCardNotInHand(playerData, enemyData, strikeCard, leechCard);
            CheckPlayCardNotEnoughEnergy(playerData, enemyData, strikeCard, leechCard);
            CheckPlayCardInvalidSelection(playerData, enemyData, strikeCard, leechCard);
            CheckPlayCardStrike(playerData, enemyData, strikeCard, leechCard);
            CheckPlayCardLeech(playerData, enemyData, strikeCard, leechCard);
        }

        // Checks that the phase is validated before anything else.
        private static void CheckPlayCardNotPlayerTurn(PlayerCharacterData data, EnemyData enemyData, CardData strike, CardData leech)
        {
            var controller = CreatePlayCardController(data, enemyData, strike, leech, false, out _);
            CheckPlayRejected("play before StartCombat", controller, new CardInstance(strike), controller.Enemies[0].Character, PlayCardResult.NotPlayerTurn);
        }

        // Checks that a null card and a card that is not in the hand are rejected.
        private static void CheckPlayCardNotInHand(PlayerCharacterData data, EnemyData enemyData, CardData strike, CardData leech)
        {
            var controller = CreatePlayCardController(data, enemyData, strike, leech, true, out _);
            CheckPlayRejected("play null card", controller, null, controller.Enemies[0].Character, PlayCardResult.CardNotInHand);
            CheckPlayRejected("play card not in hand", controller, new CardInstance(strike), controller.Enemies[0].Character, PlayCardResult.CardNotInHand);
        }

        // Checks the rejection for lack of energy, which is validated before the selection.
        private static void CheckPlayCardNotEnoughEnergy(PlayerCharacterData data, EnemyData enemyData, CardData strike, CardData leech)
        {
            var controller = CreatePlayCardController(data, enemyData, strike, leech, true, out _);
            CardInstance strikeInstance = FindInHand(controller, strike);
            if (!CheckFound("Strike", strikeInstance)) return;

            ReportCheck(strikeInstance.CardCost > 0, "precondition: Strike must cost more than 0 for this test");

            controller.TrySpendEnergy(controller.CurrentEnergy);
            CheckValue("energy after spending everything", controller.CurrentEnergy, 0);

            CheckPlayRejected("play Strike without energy", controller, strikeInstance, controller.Enemies[0].Character, PlayCardResult.NotEnoughEnergy);
            CheckPlayRejected("play Strike without energy and without target", controller, strikeInstance, null, PlayCardResult.NotEnoughEnergy);
        }

        // Checks that a missing target, a character outside the combat, the player and a dead enemy are rejected.
        private static void CheckPlayCardInvalidSelection(PlayerCharacterData data, EnemyData enemyData, CardData strike, CardData leech)
        {
            var controller = CreatePlayCardController(data, enemyData, strike, leech, true, out _);
            CardInstance strikeInstance = FindInHand(controller, strike);
            if (!CheckFound("Strike", strikeInstance)) return;

            CombatCharacter deadEnemy = controller.Enemies[1].Character;
            deadEnemy.TakeDamage(deadEnemy.MaxHealth);
            CheckValue("precondition: enemy is dead", deadEnemy.IsAlive, false);

            CheckPlayRejected("Strike without target", controller, strikeInstance, null, PlayCardResult.SelectionRequired);
            CheckPlayRejected("Strike on a character outside the combat", controller, strikeInstance, new CombatCharacter(testEnemyHealth), PlayCardResult.InvalidTarget);
            CheckPlayRejected("Strike on the player", controller, strikeInstance, controller.PlayerCharacter, PlayCardResult.InvalidTarget);
            CheckPlayRejected("Strike on a dead enemy", controller, strikeInstance, deadEnemy, PlayCardResult.InvalidTarget);
        }

        // Checks a successful play of Strike.
        private static void CheckPlayCardStrike(PlayerCharacterData data, EnemyData enemyData, CardData strike, CardData leech)
        {
            var controller = CreatePlayCardController(data, enemyData, strike, leech, true, out Deck sourceDeck);
            CardInstance strikeInstance = FindInHand(controller, strike);
            if (!CheckFound("Strike", strikeInstance)) return;

            CombatCharacter target = controller.Enemies[0].Character;
            CombatCharacter otherEnemy = controller.Enemies[1].Character;

            int cost = strikeInstance.CardCost;
            int damage = SumAmount(strikeInstance, EffectTarget.SelectedEnemy);
            int energyBefore = controller.CurrentEnergy;
            int targetHealthBefore = target.CurrentHealth;
            int otherEnemyHealthBefore = otherEnemy.CurrentHealth;
            int playerHealthBefore = controller.PlayerCharacter.CurrentHealth;

            CheckValue("play Strike result", controller.TryPlayCard(strikeInstance, target), PlayCardResult.Played);
            CheckValue("Strike: target health", target.CurrentHealth, Math.Max(0, targetHealthBefore - damage));
            CheckValue("Strike: other enemy health", otherEnemy.CurrentHealth, otherEnemyHealthBefore);
            CheckValue("Strike: player health", controller.PlayerCharacter.CurrentHealth, playerHealthBefore);
            CheckValue("Strike: energy", controller.CurrentEnergy, energyBefore - cost);
            CheckValue("Strike: card left the hand", controller.CombatDeck.IsInHand(strikeInstance), false);
            CheckValue("Strike: card is in the discard pile", ContainsInstance(controller.CombatDeck.DiscardPile, strikeInstance), true);
            CheckPileCounts("Strike", sourceDeck, controller.CombatDeck, 1, 0, 1);

            CheckPlayRejected("play Strike a second time", controller, strikeInstance, target, PlayCardResult.CardNotInHand);
        }
        private static void CheckPlayCardLeech(PlayerCharacterData data, EnemyData enemyData, CardData strike, CardData leech)
        {
            var controller = CreatePlayCardController(data, enemyData, strike, leech, true, out Deck sourceDeck);
            CardInstance leechInstance = FindInHand(controller, leech);
            if (!CheckFound("Leech", leechInstance)) return;

            CombatCharacter target = controller.Enemies[0].Character;
            controller.PlayerCharacter.TakeDamage(10);

            int cost = leechInstance.CardCost;
            int damage = SumAmount(leechInstance, EffectTarget.SelectedEnemy);
            int heal = SumAmount(leechInstance, EffectTarget.Self);
            int energyBefore = controller.CurrentEnergy;
            int targetHealthBefore = target.CurrentHealth;
            int playerHealthBefore = controller.PlayerCharacter.CurrentHealth;

            CheckValue("play Leech result", controller.TryPlayCard(leechInstance, target), PlayCardResult.Played);
            CheckValue("Leech: target health", target.CurrentHealth, Math.Max(0, targetHealthBefore - damage));
            CheckValue("Leech: player health", controller.PlayerCharacter.CurrentHealth,
                Math.Min(controller.PlayerCharacter.MaxHealth, playerHealthBefore + heal));
            CheckValue("Leech: energy", controller.CurrentEnergy, energyBefore - cost);
            CheckPileCounts("Leech", sourceDeck, controller.CombatDeck, 1, 0, 1);
        }

        // Builds a controller whose hand holds Strike and Leech.
        // Each case creates its own controller so nothing leaks between cases.
        private static CombatController CreatePlayCardController(PlayerCharacterData data, EnemyData enemyData, CardData strike, CardData leech, bool startCombat, out Deck sourceDeck)
        {
            sourceDeck = BuildTestDeck(strike, 1);
            sourceDeck.AddCard(leech);

            var controller = CreateTestController(data, enemyData, new CombatCharacter(data.MaxHealth), sourceDeck);
            if (startCombat)
            {
                controller.StartCombat();
            }
            return controller;
        }

        private static CardInstance FindInHand(CombatController controller, CardData data)
        {
            foreach (CardInstance instance in controller.CombatDeck.Hand)
            {
                if (instance.Data == data) return instance;
            }
            return null;
        }

        private static bool CheckFound(string what, CardInstance instance)
        {
            if (instance == null)
            {
                ReportCheck(false, $"{what} was not found in hand; the case is skipped");
                return false;
            }
            return true;
        }

        private static bool ContainsInstance(IReadOnlyList<CardInstance> pile, CardInstance card)
        {
            for (int i = 0; i < pile.Count; i++)
            {
                if (ReferenceEquals(pile[i], card)) return true;
            }
            return false;
        }

        // Valid for Strike and Leech: SelectedEnemy entries are damage and Self entries are healing.
        private static int SumAmount(CardInstance card, EffectTarget target)
        {
            return SumAmount(card.EffectEntries, target);
        }

        // Valid for Slash and Drain, seen from the enemy: SelectedEnemy entries hit the player and Self entries heal the enemy.
        private static int SumAmount(EnemyActionData action, EffectTarget target)
        {
            return SumAmount(action.EffectEntries, target);
        }

        private static int SumAmount(IReadOnlyList<EffectEntry> entries, EffectTarget target)
        {
            int total = 0;
            foreach (EffectEntry entry in entries)
            {
                if (entry.Target == target) total += entry.Amount;
            }
            return total;
        }

        private static int CountEntries(EnemyActionData action, EffectTarget target)
        {
            int count = 0;
            foreach (EffectEntry entry in action.EffectEntries)
            {
                if (entry.Target == target) count++;
            }
            return count;
        }

        private static string DescribeCombatState(CombatController controller)
        {
            var enemyHealths = new List<int>();
            foreach (CombatEnemy enemy in controller.Enemies)
            {
                enemyHealths.Add(enemy.Character.CurrentHealth);
            }
            var combatDeck = controller.CombatDeck;
            return $"energy {controller.CurrentEnergy}, hand {combatDeck.Hand.Count}, draw {combatDeck.DrawPile.Count}, discard {combatDeck.DiscardPile.Count}, "
                + $"player HP {controller.PlayerCharacter.CurrentHealth}, enemies HP [{string.Join(", ", enemyHealths)}]";
        }

        // A rejected play must return the expected result and change nothing.
        private static void CheckPlayRejected(string step, CombatController controller, CardInstance card, CombatCharacter selectedEnemy, PlayCardResult expected)
        {
            string stateBefore = DescribeCombatState(controller);
            PlayCardResult result = controller.TryPlayCard(card, selectedEnemy);
            CheckValue($"{step}: result", result, expected);
            CheckValue($"{step}: state unchanged", DescribeCombatState(controller), stateBefore);
        }

        // The assigned EnemyData must list Slash first and Drain second.
        // Targets are seen from the enemy side: Self is the enemy and SelectedEnemy is the player.
        [ContextMenu("Test Enemy Action")]
        private void TestEnemyAction()
        {
            if (playerData == null)
            {
                Debug.LogWarning("PlayerData is not assigned.");
                return;
            }
            if (enemyData == null)
            {
                Debug.LogWarning("EnemyData is not assigned.");
                return;
            }
            if (!TryGetEnemyActions(enemyData, out EnemyActionData slash, out EnemyActionData drain)) return;

            CheckEnemyActionSlash(playerData, enemyData, slash);
            CheckEnemyActionDrain(playerData, enemyData, drain);
            CheckEnemyActionNull(playerData, enemyData);
        }

        // Checks that there are at least two actions, Slash first without Self entries and Drain second with one.
        // When a precondition fails the cases are skipped.
        private static bool TryGetEnemyActions(EnemyData enemyData, out EnemyActionData slash, out EnemyActionData drain)
        {
            slash = null;
            drain = null;

            bool hasTwoActions = enemyData.Actions.Count >= 2;
            ReportCheck(hasTwoActions, $"precondition: enemy has at least 2 actions (got {enemyData.Actions.Count})");
            if (!hasTwoActions) return false;

            slash = enemyData.Actions[0];
            drain = enemyData.Actions[1];
            bool slashIsValid = slash != null && slash.name == "EnemyAction_Slash" && CountEntries(slash, EffectTarget.Self) == 0;
            bool drainIsValid = drain != null && drain.name == "EnemyAction_Drain" && CountEntries(drain, EffectTarget.Self) == 1;
            ReportCheck(slashIsValid, "precondition: action 0 is Slash and has no Self entries");
            ReportCheck(drainIsValid, "precondition: action 1 is Drain and has one Self entry");
            return slashIsValid && drainIsValid;
        }

        // Checks that Slash only damages the player.
        private static void CheckEnemyActionSlash(PlayerCharacterData data, EnemyData enemyData, EnemyActionData slash)
        {
            var player = new CombatCharacter(data.MaxHealth);
            var enemy = new CombatCharacter(enemyData.MaxHealth);
            var enemyCharacters = new List<CombatCharacter> { enemy };
            var opponents = new List<ICharacter> { player };

            int damage = SumAmount(slash, EffectTarget.SelectedEnemy);
            int playerHealthBefore = player.CurrentHealth;
            int enemyHealthBefore = enemy.CurrentHealth;

            EffectExecutor.Execute(slash, enemy, player, opponents, enemyCharacters, CreateTestCombatStream());

            CheckValue("Slash: player health", player.CurrentHealth, Math.Max(0, playerHealthBefore - damage));
            CheckValue("Slash: enemy health", enemy.CurrentHealth, enemyHealthBefore);
        }

        // Checks that Drain on a wounded enemy heals the enemy and damages the player.
        private static void CheckEnemyActionDrain(PlayerCharacterData data, EnemyData enemyData, EnemyActionData drain)
        {
            var player = new CombatCharacter(data.MaxHealth);
            var enemy = new CombatCharacter(enemyData.MaxHealth);
            var enemyCharacters = new List<CombatCharacter> { enemy };
            var opponents = new List<ICharacter> { player };
            enemy.TakeDamage(10);

            int damage = SumAmount(drain, EffectTarget.SelectedEnemy);
            int heal = SumAmount(drain, EffectTarget.Self);
            int playerHealthBefore = player.CurrentHealth;
            int enemyHealthBefore = enemy.CurrentHealth;

            EffectExecutor.Execute(drain, enemy, player, opponents, enemyCharacters, CreateTestCombatStream());

            CheckValue("Drain: player health", player.CurrentHealth, Math.Max(0, playerHealthBefore - damage));
            CheckValue("Drain: enemy health", enemy.CurrentHealth, Math.Min(enemy.MaxHealth, enemyHealthBefore + heal));
        }

        // Checks that a null action logs one warning and changes nothing.
        private static void CheckEnemyActionNull(PlayerCharacterData data, EnemyData enemyData)
        {
            var player = new CombatCharacter(data.MaxHealth);
            var enemy = new CombatCharacter(enemyData.MaxHealth);
            var enemyCharacters = new List<CombatCharacter> { enemy };
            var opponents = new List<ICharacter> { player };

            int playerHealthBefore = player.CurrentHealth;
            int enemyHealthBefore = enemy.CurrentHealth;

            EffectExecutor.Execute((EnemyActionData)null, enemy, player, opponents, enemyCharacters, CreateTestCombatStream());

            CheckValue("null action: player health", player.CurrentHealth, playerHealthBefore);
            CheckValue("null action: enemy health", enemy.CurrentHealth, enemyHealthBefore);
        }

        // Assumes testEnemyDamage is lower than the enemy MaxHealth, so the enemy does not die.
        // By design, PrepareAction does not validate that the action belongs to Data.Actions.
        [ContextMenu("Test Combat Enemy")]
        private void TestCombatEnemy()
        {
            if (enemyData == null)
            {
                Debug.LogWarning("EnemyData is not assigned.");
                return;
            }

            CheckEnemyCreationNull();
            CheckEnemyCreation(enemyData);
            CheckEnemyIndependence(enemyData);

            if (!TryGetEnemyActions(enemyData, out EnemyActionData slash, out EnemyActionData drain)) return;

            CheckEnemyPreparedAction(enemyData, slash, drain);
            CheckEnemyPrepareNull(enemyData, slash);
            CheckEnemyPreparedActionEvent(enemyData, slash, drain);
        }

        // Checks that a null EnemyData is rejected.
        private static void CheckEnemyCreationNull()
        {
            CheckThrowsArgumentNull("new CombatEnemy(null)", () => new CombatEnemy(null), "enemyData");
        }

        // Checks that a new enemy keeps its EnemyData, starts at full health and has no prepared action.
        private static void CheckEnemyCreation(EnemyData enemyData)
        {
            var enemy = new CombatEnemy(enemyData);

            CheckValue("creation: Data is the same reference", ReferenceEquals(enemy.Data, enemyData), true);
            CheckValue("creation: Character MaxHealth", enemy.Character.MaxHealth, enemyData.MaxHealth);
            CheckValue("creation: Character CurrentHealth", enemy.Character.CurrentHealth, enemyData.MaxHealth);
            ReportCheck(enemy.PreparedAction == null, "creation: PreparedAction is null");
        }

        // Checks that two enemies from the same EnemyData do not share their Character.
        private static void CheckEnemyIndependence(EnemyData enemyData)
        {
            var first = new CombatEnemy(enemyData);
            var second = new CombatEnemy(enemyData);

            first.Character.TakeDamage(testEnemyDamage);

            CheckValue("independence: first enemy health", first.Character.CurrentHealth, Math.Max(0, enemyData.MaxHealth - testEnemyDamage));
            CheckValue("independence: second enemy health", second.Character.CurrentHealth, enemyData.MaxHealth);
            CheckValue("independence: Characters are different instances", ReferenceEquals(first.Character, second.Character), false);
        }

        // Checks that PrepareAction replaces the previous action and that ClearPreparedAction can be repeated.
        // Each enemy keeps its own action.
        private static void CheckEnemyPreparedAction(EnemyData enemyData, EnemyActionData slash, EnemyActionData drain)
        {
            var first = new CombatEnemy(enemyData);
            var second = new CombatEnemy(enemyData);

            first.PrepareAction(slash);
            CheckValue("prepare Slash: prepared action", first.PreparedAction, slash);

            first.PrepareAction(drain);
            CheckValue("prepare Drain (replaces Slash): prepared action", first.PreparedAction, drain);

            first.ClearPreparedAction();
            ReportCheck(first.PreparedAction == null, "clear: PreparedAction is null");

            first.ClearPreparedAction();
            ReportCheck(first.PreparedAction == null, "clear with nothing prepared: PreparedAction is still null");

            first.PrepareAction(slash);
            ReportCheck(second.PreparedAction == null, "prepare Slash on the first enemy: the second enemy has no PreparedAction");
        }

        // Checks that a null action is rejected with one warning, keeps the prepared action and raises no event.
        private static void CheckEnemyPrepareNull(EnemyData enemyData, EnemyActionData slash)
        {
            var enemy = new CombatEnemy(enemyData);
            enemy.PrepareAction(slash);

            int changedCount = 0;
            enemy.PreparedActionChanged += sender => changedCount++;

            enemy.PrepareAction(null);

            CheckValue("prepare null: prepared action", enemy.PreparedAction, slash);
            CheckValue("prepare null: PreparedActionChanged count", changedCount, 0);
        }

        // Checks that PreparedActionChanged is raised only when the prepared action really changes.
        private static void CheckEnemyPreparedActionEvent(EnemyData enemyData, EnemyActionData slash, EnemyActionData drain)
        {
            var enemy = new CombatEnemy(enemyData);
            int changedCount = 0;
            EnemyActionData seenAction = null;
            bool argumentIsEnemy = true;

            void OnPreparedActionChanged(CombatEnemy sender)
            {
                changedCount++;
                seenAction = enemy.PreparedAction;
                argumentIsEnemy &= ReferenceEquals(sender, enemy);
            }

            enemy.PreparedActionChanged += OnPreparedActionChanged;

            enemy.PrepareAction(slash);
            CheckValue("event prepare Slash: count", changedCount, 1);
            CheckValue("event prepare Slash: action seen by the handler", seenAction, slash);

            enemy.PrepareAction(slash);
            CheckValue("event prepare Slash again: count", changedCount, 1);

            enemy.PrepareAction(drain);
            CheckValue("event prepare Drain: count", changedCount, 2);
            CheckValue("event prepare Drain: action seen by the handler", seenAction, drain);

            enemy.ClearPreparedAction();
            CheckValue("event clear: count", changedCount, 3);
            ReportCheck(seenAction == null, "event clear: the handler saw a null action");

            enemy.ClearPreparedAction();
            CheckValue("event clear again: count", changedCount, 3);

            enemy.PreparedActionChanged -= OnPreparedActionChanged;

            ReportCheck(argumentIsEnemy, "event argument is the enemy itself");
        }

        // The assigned EnemyData must list Slash first and Drain second.
        // The assigned nullSlotEnemyData must have a valid action 0 and an empty action 1.
        [ContextMenu("Test Enemy Action Source")]
        private void TestEnemyActionSource()
        {
            if (playerData == null)
            {
                Debug.LogWarning("PlayerData is not assigned.");
                return;
            }
            if (enemyData == null)
            {
                Debug.LogWarning("EnemyData is not assigned.");
                return;
            }
            if (nullSlotEnemyData == null)
            {
                Debug.LogWarning("NullSlotEnemyData is not assigned.");
                return;
            }

            CheckActionContext(playerData, enemyData);
            if (TryGetEnemyActions(enemyData, out EnemyActionData slash, out EnemyActionData drain))
            {
                CheckCycleSourceTurns(playerData, enemyData, slash, drain);
            }
            CheckCycleSourceNullContext();
            CheckCycleSourceNoActions(playerData);
            CheckCycleSourceNullSlot(playerData, nullSlotEnemyData);
        }

        private static EnemyActionContext CreateContext(PlayerCharacterData data, CombatEnemy enemy, int turnNumber)
        {
            var player = new CombatCharacter(data.MaxHealth);
            return new EnemyActionContext(enemy, player, new List<CombatEnemy> { enemy }, turnNumber);
        }

        // Like CheckThrowsArgumentNull, but expects an ArgumentOutOfRangeException.
        private static void CheckThrowsArgumentOutOfRange(string step, Action action, string expectedParamName)
        {
            string thrown = "nothing";
            string parameter = null;
            try
            {
                action();
            }
            catch (Exception exception)
            {
                thrown = exception.GetType().Name;
                parameter = (exception as ArgumentOutOfRangeException)?.ParamName;
            }

            ReportCheck(thrown == nameof(ArgumentOutOfRangeException) && parameter == expectedParamName,
                $"{step} threw {thrown} (parameter '{parameter}'), expected ArgumentOutOfRangeException (parameter '{expectedParamName}')");
        }

        // Checks that the constructor validates its arguments and the properties return what was received.
        private static void CheckActionContext(PlayerCharacterData data, EnemyData enemyData)
        {
            var enemy = new CombatEnemy(enemyData);
            var player = new CombatCharacter(data.MaxHealth);
            var enemies = new List<CombatEnemy> { enemy };
            const int turnNumber = 3;

            CheckThrowsArgumentNull("context with null enemy", () => { _ = new EnemyActionContext(null, player, enemies, 1); }, "enemy");
            CheckThrowsArgumentNull("context with null player", () => { _ = new EnemyActionContext(enemy, null, enemies, 1); }, "player");
            CheckThrowsArgumentNull("context with null enemies", () => { _ = new EnemyActionContext(enemy, player, null, 1); }, "enemies");
            CheckThrowsArgumentOutOfRange("context with turnNumber 0", () => { _ = new EnemyActionContext(enemy, player, enemies, 0); }, "turnNumber");

            var context = new EnemyActionContext(enemy, player, enemies, turnNumber);
            CheckValue("context: Enemy is the same reference", ReferenceEquals(context.Enemy, enemy), true);
            CheckValue("context: Player is the same reference", ReferenceEquals(context.Player, player), true);
            CheckValue("context: Enemies is the same reference", ReferenceEquals(context.Enemies, enemies), true);
            CheckValue("context: TurnNumber", context.TurnNumber, turnNumber);
        }

        // Checks that the cycle follows Actions by turn, wraps around and keeps no state.
        private static void CheckCycleSourceTurns(PlayerCharacterData data, EnemyData enemyData, EnemyActionData slash, EnemyActionData drain)
        {
            var source = new CycleEnemyActionSource();
            var enemy = new CombatEnemy(enemyData);
            int wrapTurn = enemyData.Actions.Count + 1;

            CheckValue("cycle turn 1: action", source.ChooseAction(CreateContext(data, enemy, 1)), slash);
            CheckValue("cycle turn 2: action", source.ChooseAction(CreateContext(data, enemy, 2)), drain);

            var wrapContext = CreateContext(data, enemy, wrapTurn);
            EnemyActionData first = source.ChooseAction(wrapContext);
            CheckValue($"cycle turn {wrapTurn} (back to the start): action", first, slash);
            CheckValue($"cycle turn {wrapTurn} repeated (no state): action", source.ChooseAction(wrapContext), first);
        }

        // Checks that a null context is rejected.
        private static void CheckCycleSourceNullContext()
        {
            CheckThrowsArgumentNull("ChooseAction(null)", () => { _ = new CycleEnemyActionSource().ChooseAction(null); }, "context");
        }

        // Checks that an enemy without actions gets no action and one warning.
        private static void CheckCycleSourceNoActions(PlayerCharacterData data)
        {
            var emptyData = ScriptableObject.CreateInstance<EnemyData>();
            var enemy = new CombatEnemy(emptyData);

            EnemyActionData chosen = new CycleEnemyActionSource().ChooseAction(CreateContext(data, enemy, 1));

            ReportCheck(chosen == null, "no actions: ChooseAction returns null");
            DestroyImmediate(emptyData);
        }

        // Checks that with an empty slot turn 1 returns action 0 and turn 2 returns null with one warning.
        private static void CheckCycleSourceNullSlot(PlayerCharacterData data, EnemyData nullSlotData)
        {
            bool slotIsValid = nullSlotData.Actions.Count >= 2 && nullSlotData.Actions[0] != null && nullSlotData.Actions[1] == null;
            ReportCheck(slotIsValid, "precondition: nullSlot enemy has a valid action 0 and an empty action 1");
            if (!slotIsValid) return;

            var source = new CycleEnemyActionSource();
            var enemy = new CombatEnemy(nullSlotData);

            CheckValue("empty slot turn 1: action", source.ChooseAction(CreateContext(data, enemy, 1)), nullSlotData.Actions[0]);
            ReportCheck(source.ChooseAction(CreateContext(data, enemy, 2)) == null, "empty slot turn 2: ChooseAction returns null");
        }

        private sealed class ScriptedActionSource : IEnemyActionSource
        {
            private readonly Func<EnemyActionContext, EnemyActionData> choose;
            private readonly List<EnemyActionContext> calls = new List<EnemyActionContext>();

            public IReadOnlyList<EnemyActionContext> Calls => this.calls;

            public ScriptedActionSource(Func<EnemyActionContext, EnemyActionData> choose)
            {
                this.choose = choose;
            }

            public EnemyActionData ChooseAction(EnemyActionContext context)
            {
                this.calls.Add(context);
                return this.choose(context);
            }
        }

        private sealed class EnemyEventLog
        {
            private readonly List<string> entries = new List<string>();
            private readonly Dictionary<CombatEnemy, string> names = new Dictionary<CombatEnemy, string>();

            public string Text => string.Join(" | ", this.entries);

            public void Watch(string name, CombatEnemy enemy)
            {
                this.names[enemy] = name;
                enemy.PreparedActionChanged += changedEnemy =>
                {
                    EnemyActionData action = changedEnemy.PreparedAction;
                    this.entries.Add(action != null ? $"{name} prepared {action.name}" : $"{name} cleared");
                };
            }

            // The execution event only brings the CombatEnemy, so the enemies must be registered first.
            public void Watch(CombatController controller)
            {
                controller.EnemyActionExecuted += (enemy, action) =>
                {
                    this.entries.Add($"{this.NameOf(enemy)} executed {action.name}");
                };
            }

            public void Clear()
            {
                this.entries.Clear();
            }

            // An unregistered enemy shows as "?" so the check fails instead of throwing inside the controller.
            private string NameOf(CombatEnemy enemy)
            {
                return this.names.TryGetValue(enemy, out string name) ? name : "?";
            }
        }

        // Builds a controller with controllerTestDeckSize copies of the card and the given player, enemies and source.
        private static CombatController CreateTurnController(PlayerCharacterData data, CardData cardData, CombatCharacter playerCharacter, IReadOnlyList<CombatEnemy> enemies, IEnemyActionSource actionSource)
        {
            var sourceDeck = BuildTestDeck(cardData, controllerTestDeckSize);
            return new CombatController(
                data,
                playerCharacter,
                enemies,
                new CombatDeck(sourceDeck, CreateShuffleStream()),
                CreateTestCombatStream(),
                actionSource);
        }

        // True when the call at that index exists and was made for that enemy.
        private static bool CallIsFor(IReadOnlyList<EnemyActionContext> calls, int index, CombatEnemy enemy)
        {
            return index < calls.Count && ReferenceEquals(calls[index].Enemy, enemy);
        }

        // True when there is at least one call from startIndex on and all of them meet the condition.
        private static bool AllCallsFrom(IReadOnlyList<EnemyActionContext> calls, int startIndex, Func<EnemyActionContext, bool> condition)
        {
            if (startIndex >= calls.Count)
            {
                return false;
            }

            for (int i = startIndex; i < calls.Count; i++)
            {
                if (!condition(calls[i]))
                {
                    return false;
                }
            }
            return true;
        }

        // Runs the action and counts the warnings logged meanwhile whose text contains the fragment.
        private static int CountWarnings(string fragment, Action action)
        {
            int count = 0;
            Application.LogCallback onLog = (condition, stackTrace, type) =>
            {
                if (type == LogType.Warning && condition.Contains(fragment))
                {
                    count++;
                }
            };

            Application.logMessageReceived += onLog;
            try
            {
                action();
            }
            finally
            {
                Application.logMessageReceived -= onLog;
            }
            return count;
        }

        // Assumes that two Slash and two Drain hits do not kill a player with enemyTurnPlayerHealth and that Drain heals.
        // The enemy MaxHealth must be greater than enemyTurnWoundDamage.
        [ContextMenu("Test Enemy Turn")]
        private void TestEnemyTurn()
        {
            if (playerData == null)
            {
                Debug.LogWarning("PlayerData is not assigned.");
                return;
            }
            if (enemyData == null)
            {
                Debug.LogWarning("EnemyData is not assigned.");
                return;
            }
            if (card == null)
            {
                Debug.LogWarning("Card is not assigned.");
                return;
            }
            if (!TryGetEnemyActions(enemyData, out EnemyActionData slash, out EnemyActionData drain)) return;

            CheckEnemyTurnFirstTurn(playerData, enemyData, card, slash, drain);
            CheckEnemyTurnExecuteAndPrepare(playerData, enemyData, card, slash, drain);
            CheckEnemyTurnDeadEnemy(playerData, enemyData, card, slash);
            CheckEnemyTurnPlayerDies(playerData, enemyData, card, slash, drain);
            CheckEnemyTurnNullAction(playerData, enemyData, card, slash, drain);
        }

        // Checks that on the first turn each enemy prepares its action and nothing is executed yet.
        private static void CheckEnemyTurnFirstTurn(PlayerCharacterData data, EnemyData enemyData, CardData cardData, EnemyActionData slash, EnemyActionData drain)
        {
            var enemyA = new CombatEnemy(enemyData);
            var enemyB = new CombatEnemy(enemyData);
            var source = new ScriptedActionSource(context => ReferenceEquals(context.Enemy, enemyA) ? slash : drain);
            var player = new CombatCharacter(enemyTurnPlayerHealth);
            var controller = CreateTurnController(data, cardData, player, new List<CombatEnemy> { enemyA, enemyB }, source);

            var log = new EnemyEventLog();
            log.Watch("A", enemyA);
            log.Watch("B", enemyB);
            log.Watch(controller);

            controller.StartCombat();

            CheckValue("first turn: A prepared action", enemyA.PreparedAction, slash);
            CheckValue("first turn: B prepared action", enemyB.PreparedAction, drain);
            CheckValue("first turn: source calls", source.Calls.Count, 2);
            CheckValue("first turn: first call is for A", CallIsFor(source.Calls, 0, enemyA), true);
            CheckValue("first turn: second call is for B", CallIsFor(source.Calls, 1, enemyB), true);
            CheckValue("first turn: both calls have TurnNumber 1", AllCallsFrom(source.Calls, 0, call => call.TurnNumber == 1), true);
            CheckValue("first turn: contexts carry the combat player", AllCallsFrom(source.Calls, 0, call => ReferenceEquals(call.Player, controller.PlayerCharacter)), true);
            CheckValue("first turn: contexts carry the same list as controller.Enemies", AllCallsFrom(source.Calls, 0, call => ReferenceEquals(call.Enemies, controller.Enemies)), true);
            CheckValue("first turn: player health (preparing executes nothing)", player.CurrentHealth, enemyTurnPlayerHealth);
            CheckValue("first turn: events", log.Text, $"A prepared {slash.name} | B prepared {drain.name}");
        }

        // Checks that the prepared actions are executed, cleared and replaced by the next ones.
        private static void CheckEnemyTurnExecuteAndPrepare(PlayerCharacterData data, EnemyData enemyData, CardData cardData, EnemyActionData slash, EnemyActionData drain)
        {
            var enemyA = new CombatEnemy(enemyData);
            var enemyB = new CombatEnemy(enemyData);
            var source = new ScriptedActionSource(context => context.TurnNumber == 1 ? slash : drain);
            var player = new CombatCharacter(enemyTurnPlayerHealth);
            var controller = CreateTurnController(data, cardData, player, new List<CombatEnemy> { enemyA, enemyB }, source);

            int slashDamage = SumAmount(slash, EffectTarget.SelectedEnemy);
            int drainDamage = SumAmount(drain, EffectTarget.SelectedEnemy);
            int drainHeal = SumAmount(drain, EffectTarget.Self);
            string slashName = slash.name;
            string drainName = drain.name;

            var log = new EnemyEventLog();
            log.Watch("A", enemyA);
            log.Watch("B", enemyB);
            log.Watch(controller);

            controller.StartCombat();
            controller.EndPlayerTurn();

            CheckValue("turn 1 ended: player health (two Slash)", player.CurrentHealth, Math.Max(0, enemyTurnPlayerHealth - 2 * slashDamage));
            CheckValue("turn 1 ended: A health", enemyA.Character.CurrentHealth, enemyA.Character.MaxHealth);
            CheckValue("turn 1 ended: B health", enemyB.Character.CurrentHealth, enemyB.Character.MaxHealth);
            CheckValue("turn 1 ended: A prepared action", enemyA.PreparedAction, drain);
            CheckValue("turn 1 ended: B prepared action", enemyB.PreparedAction, drain);
            CheckValue("turn 1 ended: TurnNumber", controller.TurnNumber, 2);
            CheckValue("turn 1 ended: source calls", source.Calls.Count, 4);
            CheckValue("turn 1 ended: the last two calls have TurnNumber 2", AllCallsFrom(source.Calls, 2, call => call.TurnNumber == 2), true);
            CheckValue("turn 1 ended: events", log.Text,
                $"A prepared {slashName} | B prepared {slashName} | A cleared | A executed {slashName} | B cleared | B executed {slashName} | A prepared {drainName} | B prepared {drainName}");

            int playerHealthBefore = player.CurrentHealth;
            enemyB.Character.TakeDamage(enemyTurnWoundDamage);
            int enemyBHealthBefore = enemyB.Character.CurrentHealth;

            log.Clear();
            controller.EndPlayerTurn();

            CheckValue("turn 2 ended: player health (two Drain)", player.CurrentHealth, Math.Max(0, playerHealthBefore - 2 * drainDamage));
            CheckValue("turn 2 ended: B health (healed)", enemyB.Character.CurrentHealth, Math.Min(enemyB.Character.MaxHealth, enemyBHealthBefore + drainHeal));
            CheckValue("turn 2 ended: A health (already at max, does not go above it)", enemyA.Character.CurrentHealth, enemyA.Character.MaxHealth);
            CheckValue("turn 2 ended: events", log.Text,
                $"A cleared | A executed {drainName} | B cleared | B executed {drainName} | A prepared {drainName} | B prepared {drainName}");
        }

        // Checks that a dead enemy does not act and the source is not asked about it.
        private static void CheckEnemyTurnDeadEnemy(PlayerCharacterData data, EnemyData enemyData, CardData cardData, EnemyActionData slash)
        {
            var enemyA = new CombatEnemy(enemyData);
            var enemyB = new CombatEnemy(enemyData);
            var source = new ScriptedActionSource(context => slash);
            var player = new CombatCharacter(enemyTurnPlayerHealth);
            var controller = CreateTurnController(data, cardData, player, new List<CombatEnemy> { enemyA, enemyB }, source);

            int slashDamage = SumAmount(slash, EffectTarget.SelectedEnemy);
            string slashName = slash.name;

            var log = new EnemyEventLog();
            log.Watch("A", enemyA);
            log.Watch("B", enemyB);
            log.Watch(controller);

            controller.StartCombat();
            enemyA.Character.TakeDamage(enemyA.Character.MaxHealth);
            log.Clear();
            controller.EndPlayerTurn();

            CheckValue("dead enemy: player health (only B acted)", player.CurrentHealth, Math.Max(0, enemyTurnPlayerHealth - slashDamage));
            ReportCheck(enemyA.PreparedAction == null, "dead enemy: A has no prepared action");
            CheckValue("dead enemy: B prepared action", enemyB.PreparedAction, slash);
            CheckValue("dead enemy: source calls", source.Calls.Count, 3);
            CheckValue("dead enemy: third call is for B", CallIsFor(source.Calls, 2, enemyB), true);
            CheckValue("dead enemy: events", log.Text, $"B cleared | B executed {slashName} | A cleared | B prepared {slashName}");
        }

        // Checks that the remaining enemies do not act once the player dies.
        private static void CheckEnemyTurnPlayerDies(PlayerCharacterData data, EnemyData enemyData, CardData cardData, EnemyActionData slash, EnemyActionData drain)
        {
            const string deadTargetWarning = "Selected enemy is dead";

            int slashDamage = SumAmount(slash, EffectTarget.SelectedEnemy);
            if (slashDamage <= 0)
            {
                ReportCheck(false, "precondition: Slash damage must be greater than 0 for this case");
                return;
            }

            var enemyA = new CombatEnemy(enemyData);
            var enemyB = new CombatEnemy(enemyData);
            var source = new ScriptedActionSource(context => ReferenceEquals(context.Enemy, enemyA) ? slash : drain);
            var player = new CombatCharacter(slashDamage);
            var controller = CreateTurnController(data, cardData, player, new List<CombatEnemy> { enemyA, enemyB }, source);
            string slashName = slash.name;

            var log = new EnemyEventLog();
            log.Watch("A", enemyA);
            log.Watch("B", enemyB);
            log.Watch(controller);

            enemyB.Character.TakeDamage(enemyTurnWoundDamage);
            int enemyBHealthBefore = enemyB.Character.CurrentHealth;

            controller.StartCombat();
            log.Clear();
            int deadTargetWarnings = CountWarnings(deadTargetWarning, controller.EndPlayerTurn);

            CheckValue("player dies: player IsAlive", player.IsAlive, false);
            CheckValue("player dies: B health (B did not act)", enemyB.Character.CurrentHealth, enemyBHealthBefore);
            CheckValue($"player dies: '{deadTargetWarning}' warnings", deadTargetWarnings, 0);
            CheckValue("player dies: events (B does not act, EndCombat clears its Drain and no new turn starts)", log.Text,
                $"A cleared | A executed {slashName} | B cleared");
        }

        // Checks that a source returning null leaves the enemy without action, even if it had one prepared.
        private static void CheckEnemyTurnNullAction(PlayerCharacterData data, EnemyData enemyData, CardData cardData, EnemyActionData slash, EnemyActionData drain)
        {
            var enemyA = new CombatEnemy(enemyData);
            var enemyB = new CombatEnemy(enemyData);
            var source = new ScriptedActionSource(context => ReferenceEquals(context.Enemy, enemyA) ? null : slash);
            var player = new CombatCharacter(enemyTurnPlayerHealth);
            var controller = CreateTurnController(data, cardData, player, new List<CombatEnemy> { enemyA, enemyB }, source);

            int slashDamage = SumAmount(slash, EffectTarget.SelectedEnemy);
            string slashName = slash.name;

            enemyA.PrepareAction(drain);
            var log = new EnemyEventLog();
            log.Watch("A", enemyA);
            log.Watch("B", enemyB);
            log.Watch(controller);

            controller.StartCombat();

            ReportCheck(enemyA.PreparedAction == null, "null action: A prepared action was cleared");
            CheckValue("null action: B prepared action", enemyB.PreparedAction, slash);
            CheckValue("null action: events", log.Text, $"A cleared | B prepared {slashName}");

            controller.EndPlayerTurn();

            CheckValue("null action: player health (only B acted)", player.CurrentHealth, Math.Max(0, enemyTurnPlayerHealth - slashDamage));
            CheckValue("null action: A health", enemyA.Character.CurrentHealth, enemyA.Character.MaxHealth);
        }

        // Assumes one Strike does not kill an enemy, two Strikes fit in one turn and Slash damages the player.
        // The only expected warning comes from calling EndPlayerTurn after the combat has ended.
        [ContextMenu("Test Combat End")]
        private void TestCombatEnd()
        {
            if (playerData == null)
            {
                Debug.LogWarning("PlayerData is not assigned.");
                return;
            }
            if (enemyData == null)
            {
                Debug.LogWarning("EnemyData is not assigned.");
                return;
            }
            if (strikeCard == null)
            {
                Debug.LogWarning("Strike card is not assigned.");
                return;
            }
            if (!TryGetEnemyActions(enemyData, out EnemyActionData slash, out _)) return;

            CheckCombatEndVictoryByCard(playerData, enemyData, strikeCard, slash);
            CheckCombatEndDefeatInEnemyTurn(playerData, enemyData, strikeCard, slash);
            CheckCombatEndSimultaneousDeath(playerData, enemyData, strikeCard, slash);
            CheckCombatEndNoEnemies(playerData, strikeCard, slash);
            CheckCombatEndEnemiesDeadAtStart(playerData, enemyData, strikeCard, slash);
            CheckCombatEndPlayerDeadAtStart(playerData, enemyData, strikeCard, slash);
        }

        // Records the result of every CombatEnded event received.
        private static List<CombatResult> RecordCombatEnded(CombatController controller)
        {
            var results = new List<CombatResult>();
            controller.CombatEnded += results.Add;
            return results;
        }

        // Checks that the combat ended with the expected result and CombatEnded was raised exactly once with it.
        private static void CheckCombatEnded(string step, CombatController controller, List<CombatResult> ended, CombatResult expected)
        {
            CheckValue($"{step}: phase", controller.Phase, CombatPhase.Ended);
            CheckValue($"{step}: Result", controller.Result, expected);
            CheckValue($"{step}: CombatEnded events", ended.Count, 1);
            CheckValue($"{step}: CombatEnded argument", ended.Count > 0 ? ended[0] : CombatResult.None, expected);
        }

        // Checks a victory by playing the card that kills the last enemy.
        // The card played before it must not end the combat.
        private static void CheckCombatEndVictoryByCard(PlayerCharacterData data, EnemyData enemyData, CardData strike, EnemyActionData slash)
        {
            var enemyA = new CombatEnemy(enemyData);
            var enemyB = new CombatEnemy(enemyData);
            var source = new ScriptedActionSource(context => slash);
            var player = new CombatCharacter(enemyTurnPlayerHealth);
            var controller = CreateTurnController(data, strike, player, new List<CombatEnemy> { enemyA, enemyB }, source);
            var ended = RecordCombatEnded(controller);

            controller.StartCombat();

            CardInstance firstCard = FindInHand(controller, strike);
            if (!CheckFound("Strike", firstCard)) return;

            int damage = SumAmount(firstCard, EffectTarget.SelectedEnemy);
            if (damage <= 0 || damage >= enemyData.MaxHealth || !controller.CanSpendEnergy(2 * firstCard.CardCost))
            {
                ReportCheck(false, "precondition: Strike must deal damage lower than the enemy MaxHealth and two Strikes must fit in one turn");
                return;
            }

            enemyA.Character.TakeDamage(enemyA.Character.MaxHealth - damage);
            enemyB.Character.TakeDamage(enemyB.Character.MaxHealth - damage);

            CheckValue("victory by card, first card: result", controller.TryPlayCard(firstCard, enemyA.Character), PlayCardResult.Played);
            CheckValue("victory by card, first card: A is dead", enemyA.Character.IsAlive, false);
            CheckValue("victory by card, first card: phase (B is still alive)", controller.Phase, CombatPhase.PlayerTurn);
            CheckValue("victory by card, first card: Result", controller.Result, CombatResult.None);
            CheckValue("victory by card, first card: CombatEnded events", ended.Count, 0);

            CardInstance lastCard = FindInHand(controller, strike);
            if (!CheckFound("Strike (second)", lastCard)) return;

            CheckValue("victory by card, last card: result", controller.TryPlayCard(lastCard, enemyB.Character), PlayCardResult.Played);
            CheckCombatEnded("victory by card", controller, ended, CombatResult.Victory);
            CheckValue("victory by card: last card is in the discard pile", ContainsInstance(controller.CombatDeck.DiscardPile, lastCard), true);
            ReportCheck(enemyA.PreparedAction == null && enemyB.PreparedAction == null, "victory by card: no enemy keeps a prepared action");

            CardInstance extraCard = FindInHand(controller, strike);
            if (CheckFound("Strike (extra)", extraCard))
            {
                CheckPlayRejected("victory by card: play after the end", controller, extraCard, enemyB.Character, PlayCardResult.CombatEnded);
            }

            int warnings = CountWarnings("Cannot end the player turn", controller.EndPlayerTurn);
            CheckValue("victory by card: EndPlayerTurn after the end, warnings", warnings, 1);
            CheckValue("victory by card: EndPlayerTurn after the end, CombatEnded events", ended.Count, 1);
        }

        // Checks a defeat in the enemy turn: the first enemy kills the player and the rest do not act.
        private static void CheckCombatEndDefeatInEnemyTurn(PlayerCharacterData data, EnemyData enemyData, CardData cardData, EnemyActionData slash)
        {
            int slashDamage = SumAmount(slash, EffectTarget.SelectedEnemy);
            if (slashDamage <= 0)
            {
                ReportCheck(false, "precondition: Slash damage must be greater than 0 for this case");
                return;
            }

            var enemyA = new CombatEnemy(enemyData);
            var enemyB = new CombatEnemy(enemyData);
            var enemyC = new CombatEnemy(enemyData);
            var source = new ScriptedActionSource(context => slash);
            var player = new CombatCharacter(slashDamage);
            var controller = CreateTurnController(data, cardData, player, new List<CombatEnemy> { enemyA, enemyB, enemyC }, source);
            var ended = RecordCombatEnded(controller);
            string slashName = slash.name;

            var log = new EnemyEventLog();
            log.Watch("A", enemyA);
            log.Watch("B", enemyB);
            log.Watch("C", enemyC);
            log.Watch(controller);

            bool enemiesClearedWhenEnded = false;
            controller.CombatEnded += result => enemiesClearedWhenEnded = enemyB.PreparedAction == null && enemyC.PreparedAction == null;

            controller.StartCombat();

            CombatPhase phaseSeenByB = CombatPhase.NotStarted;
            enemyB.PreparedActionChanged += changedEnemy => phaseSeenByB = controller.Phase;

            log.Clear();
            controller.EndPlayerTurn();

            CheckValue("defeat in the enemy turn: player IsAlive", player.IsAlive, false);
            CheckCombatEnded("defeat in the enemy turn", controller, ended, CombatResult.Defeat);
            CheckValue("defeat in the enemy turn: TurnNumber", controller.TurnNumber, 1);
            CheckValue("defeat in the enemy turn: events (only A acts, EndCombat clears B and C)", log.Text,
                $"A cleared | A executed {slashName} | B cleared | C cleared");
            ReportCheck(enemyB.PreparedAction == null && enemyC.PreparedAction == null, "defeat in the enemy turn: B and C have no prepared action");
            CheckValue("defeat in the enemy turn: B and C had no prepared action when CombatEnded was raised", enemiesClearedWhenEnded, true);
            CheckValue("defeat in the enemy turn: phase seen by the PreparedActionChanged listener of B", phaseSeenByB, CombatPhase.Ended);
        }

        // Checks that a simultaneous death is a defeat, because the defeat is checked first.
        private static void CheckCombatEndSimultaneousDeath(PlayerCharacterData data, EnemyData enemyData, CardData cardData, EnemyActionData slash)
        {
            var enemy = new CombatEnemy(enemyData);
            var source = new ScriptedActionSource(context => slash);
            var player = new CombatCharacter(enemyTurnPlayerHealth);
            var controller = CreateTurnController(data, cardData, player, new List<CombatEnemy> { enemy }, source);
            var ended = RecordCombatEnded(controller);

            controller.StartCombat();
            player.TakeDamage(player.MaxHealth);
            enemy.Character.TakeDamage(enemy.Character.MaxHealth);
            controller.EndPlayerTurn();

            CheckCombatEnded("simultaneous death", controller, ended, CombatResult.Defeat);
        }

        // Checks that an empty enemy list is an immediate victory.
        private static void CheckCombatEndNoEnemies(PlayerCharacterData data, CardData cardData, EnemyActionData slash)
        {
            var source = new ScriptedActionSource(context => slash);
            var player = new CombatCharacter(enemyTurnPlayerHealth);
            var controller = CreateTurnController(data, cardData, player, new List<CombatEnemy>(), source);
            var ended = RecordCombatEnded(controller);

            controller.StartCombat();

            CheckCombatEnded("empty enemy list", controller, ended, CombatResult.Victory);
        }

        // Checks that enemies already dead at the start give an immediate victory and keep no action.
        private static void CheckCombatEndEnemiesDeadAtStart(PlayerCharacterData data, EnemyData enemyData, CardData cardData, EnemyActionData slash)
        {
            var enemyA = new CombatEnemy(enemyData);
            var enemyB = new CombatEnemy(enemyData);
            var source = new ScriptedActionSource(context => slash);
            var player = new CombatCharacter(enemyTurnPlayerHealth);
            var controller = CreateTurnController(data, cardData, player, new List<CombatEnemy> { enemyA, enemyB }, source);
            var ended = RecordCombatEnded(controller);

            enemyA.PrepareAction(slash);
            enemyB.PrepareAction(slash);
            enemyA.Character.TakeDamage(enemyA.Character.MaxHealth);
            enemyB.Character.TakeDamage(enemyB.Character.MaxHealth);

            controller.StartCombat();

            CheckCombatEnded("enemies dead at start", controller, ended, CombatResult.Victory);
            ReportCheck(enemyA.PreparedAction == null && enemyB.PreparedAction == null, "enemies dead at start: no enemy keeps a prepared action");
            CheckValue("enemies dead at start: the source was not asked about the dead enemies", source.Calls.Count, 0);
        }

        // Checks that a player already dead at the start gives an immediate defeat and clears the enemy actions.
        private static void CheckCombatEndPlayerDeadAtStart(PlayerCharacterData data, EnemyData enemyData, CardData cardData, EnemyActionData slash)
        {
            var enemyA = new CombatEnemy(enemyData);
            var enemyB = new CombatEnemy(enemyData);
            var source = new ScriptedActionSource(context => slash);
            var player = new CombatCharacter(enemyTurnPlayerHealth);
            var controller = CreateTurnController(data, cardData, player, new List<CombatEnemy> { enemyA, enemyB }, source);
            var ended = RecordCombatEnded(controller);

            player.TakeDamage(player.MaxHealth);

            controller.StartCombat();

            CheckCombatEnded("player dead at start", controller, ended, CombatResult.Defeat);
            ReportCheck(enemyA.PreparedAction == null && enemyB.PreparedAction == null, "player dead at start: no enemy keeps a prepared action");
        }

        private const int setupSeedValue = 12345;
        private const int setupOtherSeedValue = 54321;

        private static CombatController CreateSetupController(PlayerCharacterData data, IReadOnlyList<EnemyData> enemies, int seedValue, int combatIndex)
        {
            return CombatSetup.Create(data, enemies, new RunSeed(seedValue), combatIndex, new CycleEnemyActionSource());
        }

        // Returns the Data name of each card in the draw pile, in pile order.
        private static string DescribeDrawPile(CombatDeck combatDeck)
        {
            var names = new List<string>();
            foreach (CardInstance cardInstance in combatDeck.DrawPile)
            {
                names.Add(cardInstance.Data.name);
            }
            return string.Join(", ", names);
        }

        // Expects 30 OK and one warning, which CountWarnings counts.
        // Every case builds its own controllers with CombatSetup.Create and never starts them.
        [ContextMenu("Test Combat Setup")]
        private void TestCombatSetup()
        {
            if (playerData == null)
            {
                Debug.LogWarning("PlayerData is not assigned.");
                return;
            }
            if (enemyData == null)
            {
                Debug.LogWarning("EnemyData is not assigned.");
                return;
            }
            if (playerData.StarterDeck == null)
            {
                Debug.LogWarning("PlayerData has no starter deck");
                return;
            }

            var starterDeck = new Deck(playerData.StarterDeck);
            int expectedDeckSize = starterDeck.Count;

            bool hasTwoDistinctCards = false;
            for (int i = 1; i < starterDeck.DeckCards.Count; i++)
            {
                if (starterDeck.DeckCards[i].Data != starterDeck.DeckCards[0].Data)
                {
                    hasTwoDistinctCards = true;
                    break;
                }
            }
            if (!hasTwoDistinctCards)
            {
                ReportCheck(false, "precondition: the starter deck must have at least two different cards");
                return;
            }

            CheckSetupInitialState(playerData, enemyData, expectedDeckSize);
            CheckSetupOwnInstances(playerData, enemyData);
            CheckSetupDeterminism(playerData, enemyData);
            CheckSetupSameFlow(playerData, enemyData);
            CheckSetupIndependentEnemies(playerData, enemyData);
            CheckSetupArguments(playerData, enemyData);
            CheckSetupWithoutStarterDeck(enemyData);
        }

        // Checks that the controller is not started and has the player, enemies and deck of the data.
        private static void CheckSetupInitialState(PlayerCharacterData data, EnemyData enemyData, int expectedDeckSize)
        {
            var enemies = new List<EnemyData> { enemyData, enemyData };
            CombatController controller = CreateSetupController(data, enemies, setupSeedValue, 0);

            CheckValue("initial state: Phase", controller.Phase, CombatPhase.NotStarted);
            CheckValue("initial state: TurnNumber", controller.TurnNumber, 0);
            CheckValue("initial state: Result", controller.Result, CombatResult.None);
            CheckValue("initial state: player CurrentHealth", controller.PlayerCharacter.CurrentHealth, data.MaxHealth);
            CheckValue("initial state: player MaxHealth", controller.PlayerCharacter.MaxHealth, data.MaxHealth);
            CheckValue("initial state: MaxEnergy", controller.MaxEnergy, data.TurnEnergyAmount);
            CheckValue("initial state: Enemies.Count", controller.Enemies.Count, 2);
            CheckValue("initial state: first enemy has the given data", ReferenceEquals(controller.Enemies[0].Data, enemyData), true);
            CheckValue("initial state: second enemy has the given data", ReferenceEquals(controller.Enemies[1].Data, enemyData), true);
            CheckValue("initial state: enemy MaxHealth", controller.Enemies[0].Character.MaxHealth, enemyData.MaxHealth);
            CheckValue("initial state: DrawPile.Count", controller.CombatDeck.DrawPile.Count, expectedDeckSize);
            CheckValue("initial state: Hand.Count", controller.CombatDeck.Hand.Count, 0);
            CheckValue("initial state: DiscardPile.Count", controller.CombatDeck.DiscardPile.Count, 0);
        }

        // Checks that two combats built with the same arguments do not share card instances.
        private static void CheckSetupOwnInstances(PlayerCharacterData data, EnemyData enemyData)
        {
            var enemies = new List<EnemyData> { enemyData };
            CombatController first = CreateSetupController(data, enemies, setupSeedValue, 0);
            CombatController second = CreateSetupController(data, enemies, setupSeedValue, 0);

            bool sharesInstance = false;
            foreach (CardInstance cardInstance in first.CombatDeck.DrawPile)
            {
                if (ContainsInstance(second.CombatDeck.DrawPile, cardInstance))
                {
                    sharesInstance = true;
                    break;
                }
            }

            CheckValue("own instances: the draw piles share a card instance", sharesInstance, false);
            CheckValue("own instances: draw pile sizes", first.CombatDeck.DrawPile.Count, second.CombatDeck.DrawPile.Count);
        }

        // Checks that the shuffle depends only on the seed and the combat index.
        private static void CheckSetupDeterminism(PlayerCharacterData data, EnemyData enemyData)
        {
            var enemies = new List<EnemyData> { enemyData };
            string reference = DescribeDrawPile(CreateSetupController(data, enemies, setupSeedValue, 0).CombatDeck);
            string repeated = DescribeDrawPile(CreateSetupController(data, enemies, setupSeedValue, 0).CombatDeck);
            string otherSeed = DescribeDrawPile(CreateSetupController(data, enemies, setupOtherSeedValue, 0).CombatDeck);
            string otherIndex = DescribeDrawPile(CreateSetupController(data, enemies, setupSeedValue, 1).CombatDeck);

            CheckValue("determinism: same seed and index give the same order", repeated, reference);
            ReportCheck(otherSeed != reference, $"determinism: another seed gives another order. Reference: [{reference}], other seed: [{otherSeed}]");
            ReportCheck(otherIndex != reference, $"determinism: another combat index gives another order. Reference: [{reference}], other index: [{otherIndex}]");
        }

        // Checks that the setup shuffles with the same stream that is built by hand from the seed.
        private static void CheckSetupSameFlow(PlayerCharacterData data, EnemyData enemyData)
        {
            var enemies = new List<EnemyData> { enemyData };
            const int index = 3;
            string fromSetup = DescribeDrawPile(CreateSetupController(data, enemies, setupSeedValue, index).CombatDeck);

            var manualDeck = new CombatDeck(new Deck(data.StarterDeck), new RunSeed(setupSeedValue).CreateStream("shuffle", index));
            string manual = DescribeDrawPile(manualDeck);

            CheckValue("same flow: setup shuffle vs manual shuffle", fromSetup, manual);
        }

        // Checks that every enemy gets its own CombatCharacter.
        private static void CheckSetupIndependentEnemies(PlayerCharacterData data, EnemyData enemyData)
        {
            var enemies = new List<EnemyData> { enemyData, enemyData, enemyData };
            CombatController controller = CreateSetupController(data, enemies, setupSeedValue, 0);

            CheckValue("independent enemies: Enemies.Count", controller.Enemies.Count, 3);
            CheckValue("independent enemies: first and second share the character", ReferenceEquals(controller.Enemies[0].Character, controller.Enemies[1].Character), false);
            controller.Enemies[0].Character.TakeDamage(testEnemyDamage);
            CheckValue("independent enemies: second enemy health after hurting the first", controller.Enemies[1].Character.CurrentHealth, enemyData.MaxHealth);
        }

        // Checks the argument validation, changing a single argument of a valid call each time.
        private static void CheckSetupArguments(PlayerCharacterData data, EnemyData enemyData)
        {
            var enemies = new List<EnemyData> { enemyData };
            var seed = new RunSeed(setupSeedValue);
            var source = new CycleEnemyActionSource();

            CheckThrowsArgumentNull("setup with null playerData", () => { _ = CombatSetup.Create(null, enemies, seed, 0, source); }, "playerData");
            CheckThrowsArgumentNull("setup with null enemy list", () => { _ = CombatSetup.Create(data, null, seed, 0, source); }, "enemyDataList");
            CheckThrowsArgument("setup with a null enemy in the list", () => { _ = CombatSetup.Create(data, new List<EnemyData> { enemyData, null }, seed, 0, source); }, "enemyDataList");
            CheckThrowsArgumentNull("setup with null action source", () => { _ = CombatSetup.Create(data, enemies, seed, 0, null); }, "enemyActionSource");
            CheckThrowsArgumentOutOfRange("setup with combatIndex -1", () => { _ = CombatSetup.Create(data, enemies, seed, -1, source); }, "combatIndex");

            CombatController emptyController = CreateSetupController(data, new List<EnemyData>(), setupSeedValue, 0);
            CheckValue("setup with an empty enemy list: Enemies.Count", emptyController.Enemies.Count, 0);
        }

        // Checks that a combat request for player data without a starter deck throws InvalidOperationException
        // instead of building a combat with an empty deck.
        private static void CheckSetupWithoutStarterDeck(EnemyData enemyData)
        {
            var dataWithoutDeck = ScriptableObject.CreateInstance<PlayerCharacterData>();
            try
            {
                var enemies = new List<EnemyData> { enemyData };
                CheckThrowsInvalidOperation("no starter deck: CombatRequest.ForNewCharacter",
                    () => { _ = CombatRequest.ForNewCharacter(dataWithoutDeck, enemies, new RunSeed(setupSeedValue), 0); });
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(dataWithoutDeck);
            }
        }

        // Like CheckThrowsArgument, but expects exactly InvalidOperationException.
        private static void CheckThrowsInvalidOperation(string step, Action action)
        {
            try
            {
                action();
            }
            catch (Exception e)
            {
                ReportCheck(e.GetType() == typeof(InvalidOperationException),
                    $"{step}: got {e.GetType().Name}; expected InvalidOperationException");
                return;
            }
            ReportCheck(false, $"{step}: nothing was thrown; expected InvalidOperationException");
        }

        private const int reproMaxTurns = 50;
        private const string reproRandomCardName = "Card_RandomStrike";
        private const int reproMinRandomPlays = 4;
        private const int reproMinTurns = 3;
        private const int reproSeedA = 101;
        private const int reproSeedB = 202;
        private const int reproSeedC = 303;

        // Plays a whole combat with the greedy policy and returns its log.
        private static string PlayReproLog(PlayerCharacterData data, IReadOnlyList<EnemyData> enemies, int seedValue)
        {
            CombatController controller = CreateSetupController(data, enemies, seedValue, 0);
            return CombatAutoPlayer.Play(controller, true, reproMaxTurns);
        }

        private static int CountLinesStartingWith(string log, string prefix)
        {
            int count = 0;
            foreach (string line in log.Split('\n'))
            {
                if (line.StartsWith(prefix, StringComparison.Ordinal))
                {
                    count++;
                }
            }
            return count;
        }

        // Returns the first line that differs, for the failure messages.
        private static string FirstDifference(string a, string b)
        {
            string[] linesA = a.Split('\n');
            string[] linesB = b.Split('\n');
            int shared = Math.Min(linesA.Length, linesB.Length);
            for (int i = 0; i < shared; i++)
            {
                if (linesA[i] != linesB[i])
                {
                    return $"line {i + 1}: '{linesA[i]}' vs '{linesB[i]}'";
                }
            }
            if (linesA.Length != linesB.Length)
            {
                return $"the logs have {linesA.Length} and {linesB.Length} lines";
            }
            return "none";
        }

        // Builds by hand what CombatSetup.Create builds, with the stream contexts given by the caller.
        private static CombatController CreateManualController(PlayerCharacterData data, IReadOnlyList<EnemyData> enemies, int seedValue, int index, string shuffleContext, string combatContext)
        {
            var seed = new RunSeed(seedValue);
            var combatEnemies = new List<CombatEnemy>();
            foreach (EnemyData enemy in enemies)
            {
                combatEnemies.Add(new CombatEnemy(enemy));
            }
            var player = new CombatCharacter(data.MaxHealth);
            var combatDeck = new CombatDeck(new Deck(data.StarterDeck), seed.CreateStream(shuffleContext, index));
            return new CombatController(data, player, combatEnemies, combatDeck, seed.CreateStream(combatContext, index), new CycleEnemyActionSource());
        }

        // Expects 18 OK and no warnings.
        // A failure means a non-deterministic combat, a seed with no effect or a badly calibrated deck.
        [ContextMenu("Test Combat Reproducibility")]
        private void TestCombatReproducibility()
        {
            if (reproPlayerData == null)
            {
                Debug.LogWarning("ReproPlayerData is not assigned.");
                return;
            }
            if (enemyData == null)
            {
                Debug.LogWarning("EnemyData is not assigned.");
                return;
            }

            var enemies = new List<EnemyData> { enemyData, enemyData };
            int[] seeds = { reproSeedA, reproSeedB, reproSeedC };
            var logs = new string[seeds.Length];
            var repeatedLogs = new string[seeds.Length];
            for (int i = 0; i < seeds.Length; i++)
            {
                logs[i] = PlayReproLog(reproPlayerData, enemies, seeds[i]);
                repeatedLogs[i] = PlayReproLog(reproPlayerData, enemies, seeds[i]);
            }

            for (int i = 0; i < seeds.Length; i++)
            {
                ReportCheck(logs[i] == repeatedLogs[i], $"reproducibility A, seed {seeds[i]}: two runs give the same log. First difference: {FirstDifference(logs[i], repeatedLogs[i])}");
            }

            for (int i = 0; i < seeds.Length; i++)
            {
                for (int j = i + 1; j < seeds.Length; j++)
                {
                    ReportCheck(logs[i] != logs[j], $"reproducibility B, seeds {seeds[i]} and {seeds[j]}: the logs are different");
                }
            }

            for (int i = 0; i < seeds.Length; i++)
            {
                int randomPlays = CountLinesStartingWith(logs[i], $"play {reproRandomCardName}");
                ReportCheck(randomPlays >= reproMinRandomPlays, $"reproducibility C, seed {seeds[i]}: {randomPlays} random plays, expected at least {reproMinRandomPlays}");
            }

            for (int i = 0; i < seeds.Length; i++)
            {
                int turns = CountLinesStartingWith(logs[i], "Turn ");
                ReportCheck(turns >= reproMinTurns, $"reproducibility D, seed {seeds[i]}: {turns} turns, expected at least {reproMinTurns}");
            }

            for (int i = 0; i < seeds.Length; i++)
            {
                string lastLine = logs[i].Substring(logs[i].LastIndexOf('\n') + 1);
                ReportCheck(logs[i].Contains("Result: Victory"), $"reproducibility E, seed {seeds[i]}: the combat is won. Last line: {lastLine}");
            }

            CheckReproStreamContexts(reproPlayerData, enemyData);
        }

        // Checks that CombatSetup and a combat built by hand with the contexts "shuffle" and "combat" play the same.
        private static void CheckReproStreamContexts(PlayerCharacterData data, EnemyData enemyData)
        {
            var enemies = new List<EnemyData> { enemyData, enemyData, enemyData };
            const int index = 3;

            string setupLog = CombatAutoPlayer.Play(CreateSetupController(data, enemies, reproSeedA, index), true, reproMaxTurns);
            string manualLog = CombatAutoPlayer.Play(CreateManualController(data, enemies, reproSeedA, index, "shuffle", "combat"), true, reproMaxTurns);
            string otherContextLog = CombatAutoPlayer.Play(CreateManualController(data, enemies, reproSeedA, index, "shuffle", "combat-x"), true, reproMaxTurns);

            ReportCheck(setupLog == manualLog, $"reproducibility H1: setup and manual combat play the same. First difference: {FirstDifference(setupLog, manualLog)}");
            ReportCheck(setupLog != otherContextLog, "reproducibility H2: another combat context gives another log, so the test observes the combat stream");
            int randomPlays = CountLinesStartingWith(setupLog, $"play {reproRandomCardName}");
            ReportCheck(randomPlays >= reproMinRandomPlays, $"reproducibility H3: {randomPlays} random plays, expected at least {reproMinRandomPlays}");
        }


        
    }
}
