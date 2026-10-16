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
        private const int controllerTestDeckSize = 12;
        private const int testEnemyCount = 3;
        private const int testEnemyHealth = 30;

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

            // Expected counts are cumulative: "no change" repeats the previous total.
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

        // Fixed stream so every run of the test starts from the same shuffle.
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

        // Checks the size of the three piles and that no card was lost or duplicated (hand + draw + discard == deck).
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

        // Draws the whole deck, discards the hand and draws everything again, so the second half comes from a reshuffle.
        // The deck size equals the hand limit, so every drawn card ends up in the hand and is recorded in order.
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

            // Each deck gets its own stream: a stream keeps state, so sharing one would not repeat the order.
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
            CheckValue("draw -1 returns", combatDeck.DrawCards(-1), 0); // logs the expected warning
            CheckValue("discard null returns", combatDeck.DiscardCard(null), false); // logs the expected warning
            CheckValue("discard a card that is not in the hand returns", combatDeck.DiscardCard(combatDeck.DrawPile[0]), false); // logs the expected warning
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

        private static List<CombatCharacter> CreateTestEnemies()
        {
            var enemies = new List<CombatCharacter>();
            for (int i = 0; i < testEnemyCount; i++)
            {
                enemies.Add(new CombatCharacter(testEnemyHealth));
            }
            return enemies;
        }

        private static RandomStream CreateTestCombatStream(int seedValue = 12345)
        {
            return new RunSeed(seedValue).CreateStream("combat");
        }

        // Like CheckThrowsArgumentNull, but expects exactly ArgumentException (not a derived type).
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

        // The expected values assume the assigned PlayerCharacterData gives 3 energy and 5 cards per turn.
        [ContextMenu("Test Combat Controller")]
        private void TestCombatController()
        {
            if (playerData == null)
            {
                Debug.LogWarning("PlayerData is not assigned.");
                return;
            }

            if (card == null)
            {
                Debug.LogWarning("Card is not assigned.");
                return;
            }
            CombatCharacter playerCharacter = new CombatCharacter(playerData.MaxHealth);

            CheckCombatControllerTurnFlow(playerData, playerCharacter, card);
            CheckCombatControllerBeforeStart(playerData, playerCharacter, card);
            CheckCombatControllerArguments(playerData, playerCharacter, card);
            CheckCombatControllerEnemies(playerData, playerCharacter, card);
        }

        private static CombatController CreateTestController(PlayerCharacterData data, CombatCharacter playerCharacter, Deck sourceDeck)
        {
            return new CombatController(
                data,
                playerCharacter,
                CreateTestEnemies(),
                new CombatDeck(sourceDeck, CreateShuffleStream()),
                CreateTestCombatStream());
        }

        private static void CheckControllerState(string step, CombatController controller, CombatPhase expectedPhase, int expectedTurn, int expectedEnergy)
        {
            bool matches = controller.Phase == expectedPhase
                && controller.TurnNumber == expectedTurn
                && controller.CurrentEnergy == expectedEnergy;

            ReportCheck(matches, $"{step}: got phase {controller.Phase}, turn {controller.TurnNumber}, energy {controller.CurrentEnergy}; "
                + $"expected phase {expectedPhase}, turn {expectedTurn}, energy {expectedEnergy}");
        }

        private static void CheckCombatControllerTurnFlow(PlayerCharacterData data, CombatCharacter playerCharacter, CardData cardData)
        {
            var sourceDeck = BuildTestDeck(cardData, controllerTestDeckSize);
            var controller = CreateTestController(data, playerCharacter, sourceDeck);
            var combatDeck = controller.CombatDeck;

            CheckControllerState("constructor", controller, CombatPhase.NotStarted, 0, 0);
            CheckPileCounts("constructor", sourceDeck, combatDeck, 0, controllerTestDeckSize, 0);

            controller.StartCombat();
            CheckControllerState("StartCombat", controller, CombatPhase.PlayerTurn, 1, 3);
            CheckPileCounts("StartCombat", sourceDeck, combatDeck, 5, 7, 0);

            controller.StartCombat(); // logs the expected warning (combat already started)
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

            CheckValue("spend -1 returns", controller.TrySpendEnergy(-1), false); // logs the expected warning
            CheckControllerState("spend -1", controller, CombatPhase.PlayerTurn, 1, 1);

            controller.EndPlayerTurn();
            CheckControllerState("EndPlayerTurn", controller, CombatPhase.PlayerTurn, 2, 3);
            CheckPileCounts("EndPlayerTurn", sourceDeck, combatDeck, 5, 2, 5);

            controller.EndPlayerTurn();
            CheckControllerState("EndPlayerTurn with reshuffle", controller, CombatPhase.PlayerTurn, 3, 3);
            CheckPileCounts("EndPlayerTurn with reshuffle", sourceDeck, combatDeck, 5, 7, 0);
        }

        private static void CheckCombatControllerBeforeStart(PlayerCharacterData data, CombatCharacter playerCharacter, CardData cardData)
        {
            var sourceDeck = BuildTestDeck(cardData, controllerTestDeckSize);
            var controller = CreateTestController(data, playerCharacter, sourceDeck);

            controller.EndPlayerTurn(); // logs the expected warning (combat not started)
            CheckControllerState("EndPlayerTurn before StartCombat", controller, CombatPhase.NotStarted, 0, 0);
            CheckPileCounts("EndPlayerTurn before StartCombat", sourceDeck, controller.CombatDeck, 0, controllerTestDeckSize, 0);

            CheckValue("spend 1 before StartCombat returns", controller.TrySpendEnergy(1), false); // logs the expected warning
            CheckControllerState("spend 1 before StartCombat", controller, CombatPhase.NotStarted, 0, 0);
              CheckValue("CanSpendEnergy(0) before StartCombat", controller.CanSpendEnergy(0), false);
        }

        private static void CheckCombatControllerArguments(PlayerCharacterData data, CombatCharacter playerCharacter, CardData cardData)
        {
            var sourceDeck = BuildTestDeck(cardData, controllerTestDeckSize);
            var combatDeck = new CombatDeck(sourceDeck, CreateShuffleStream());
            var enemies = CreateTestEnemies();
            var combatStream = CreateTestCombatStream();

            CheckThrowsArgumentNull("constructor with null player data", () => { _ = new CombatController(null, playerCharacter, enemies, combatDeck, combatStream); }, "playerData");
            CheckThrowsArgumentNull("constructor with null player character", () => { _ = new CombatController(data, null, enemies, combatDeck, combatStream); }, "playerCharacter");
            CheckThrowsArgumentNull("constructor with null enemies", () => { _ = new CombatController(data, playerCharacter, null, combatDeck, combatStream); }, "enemies");
            CheckThrowsArgumentNull("constructor with null deck", () => { _ = new CombatController(data, playerCharacter, enemies, null, combatStream); }, "deck");
            CheckThrowsArgumentNull("constructor with null random stream", () => { _ = new CombatController(data, playerCharacter, enemies, combatDeck, null); }, "randomStream");

            var enemiesWithNull = new List<CombatCharacter> { enemies[0], null };
            CheckThrowsArgument("constructor with a null element in enemies", () => { _ = new CombatController(data, playerCharacter, enemiesWithNull, combatDeck, combatStream); }, "enemies");
        }
        private static void CheckCombatControllerEnemies(PlayerCharacterData data, CombatCharacter playerCharacter, CardData cardData)
        {
            var sourceDeck = BuildTestDeck(cardData, controllerTestDeckSize);
            var sourceEnemies = CreateTestEnemies();
            var controller = new CombatController(data, playerCharacter, sourceEnemies,
                new CombatDeck(sourceDeck, CreateShuffleStream()), CreateTestCombatStream());

            CheckValue("Enemies count", controller.Enemies.Count, testEnemyCount);
            CheckValue("Enemies keeps the same characters", ReferenceEquals(controller.Enemies[0], sourceEnemies[0]), true);

            // Changing the original list afterwards must not affect the controller
            sourceEnemies.Add(new CombatCharacter(testEnemyHealth));
            sourceEnemies[0] = null;
            CheckValue("Enemies count after changing the original list", controller.Enemies.Count, testEnemyCount);
            CheckValue("Enemies[0] after changing the original list is not null", controller.Enemies[0] != null, true);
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

            // Not covered because no current card exercises them: a card that does not require
            // selection (the selected enemy must be ignored) and RandomEnemy effects.
            CheckPlayCardNotPlayerTurn(playerData, strikeCard, leechCard);
            CheckPlayCardNotInHand(playerData, strikeCard, leechCard);
            CheckPlayCardNotEnoughEnergy(playerData, strikeCard, leechCard);
            CheckPlayCardInvalidSelection(playerData, strikeCard, leechCard);
            CheckPlayCardStrike(playerData, strikeCard, leechCard);
            CheckPlayCardLeech(playerData, strikeCard, leechCard);
        }

        // A) Phase is validated first
        private static void CheckPlayCardNotPlayerTurn(PlayerCharacterData data, CardData strike, CardData leech)
        {
            var controller = CreatePlayCardController(data, strike, leech, false, out _);
            CheckPlayRejected("play before StartCombat", controller, new CardInstance(strike), controller.Enemies[0], PlayCardResult.NotPlayerTurn);
        }

        // B) Null card and card that is not in the hand
        private static void CheckPlayCardNotInHand(PlayerCharacterData data, CardData strike, CardData leech)
        {
            var controller = CreatePlayCardController(data, strike, leech, true, out _);
            CheckPlayRejected("play null card", controller, null, controller.Enemies[0], PlayCardResult.CardNotInHand); // logs the expected warning
            CheckPlayRejected("play card not in hand", controller, new CardInstance(strike), controller.Enemies[0], PlayCardResult.CardNotInHand); // no warning
        }

        // C) Not enough energy (also checks that energy is validated before the selection)
        private static void CheckPlayCardNotEnoughEnergy(PlayerCharacterData data, CardData strike, CardData leech)
        {
            var controller = CreatePlayCardController(data, strike, leech, true, out _);
            CardInstance strikeInstance = FindInHand(controller, strike);
            if (!CheckFound("Strike", strikeInstance)) return;

            ReportCheck(strikeInstance.CardCost > 0, "precondition: Strike must cost more than 0 for this test");

            controller.TrySpendEnergy(controller.CurrentEnergy);
            CheckValue("energy after spending everything", controller.CurrentEnergy, 0);

            CheckPlayRejected("play Strike without energy", controller, strikeInstance, controller.Enemies[0], PlayCardResult.NotEnoughEnergy);
            CheckPlayRejected("play Strike without energy and without target", controller, strikeInstance, null, PlayCardResult.NotEnoughEnergy);
        }

        // D) Selection: missing, outside the combat, the player, dead
        private static void CheckPlayCardInvalidSelection(PlayerCharacterData data, CardData strike, CardData leech)
        {
            var controller = CreatePlayCardController(data, strike, leech, true, out _);
            CardInstance strikeInstance = FindInHand(controller, strike);
            if (!CheckFound("Strike", strikeInstance)) return;

            CombatCharacter deadEnemy = controller.Enemies[1];
            deadEnemy.TakeDamage(deadEnemy.MaxHealth);
            CheckValue("precondition: enemy is dead", deadEnemy.IsAlive, false);

            CheckPlayRejected("Strike without target", controller, strikeInstance, null, PlayCardResult.SelectionRequired);
            CheckPlayRejected("Strike on a character outside the combat", controller, strikeInstance, new CombatCharacter(testEnemyHealth), PlayCardResult.InvalidTarget);
            CheckPlayRejected("Strike on the player", controller, strikeInstance, controller.PlayerCharacter, PlayCardResult.InvalidTarget);
            CheckPlayRejected("Strike on a dead enemy", controller, strikeInstance, deadEnemy, PlayCardResult.InvalidTarget);
        }

        // E) Successful play of Strike
        private static void CheckPlayCardStrike(PlayerCharacterData data, CardData strike, CardData leech)
        {
            var controller = CreatePlayCardController(data, strike, leech, true, out Deck sourceDeck);
            CardInstance strikeInstance = FindInHand(controller, strike);
            if (!CheckFound("Strike", strikeInstance)) return;

            CombatCharacter target = controller.Enemies[0];
            CombatCharacter otherEnemy = controller.Enemies[1];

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
        private static void CheckPlayCardLeech(PlayerCharacterData data, CardData strike, CardData leech)
        {
            var controller = CreatePlayCardController(data, strike, leech, true, out Deck sourceDeck);
            CardInstance leechInstance = FindInHand(controller, leech);
            if (!CheckFound("Leech", leechInstance)) return;

            CombatCharacter target = controller.Enemies[0];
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

        // Hand = both cards (deck of 2, draw 5). Each case creates its own controller so nothing leaks between cases.
        private static CombatController CreatePlayCardController(PlayerCharacterData data, CardData strike, CardData leech, bool startCombat, out Deck sourceDeck)
        {
            sourceDeck = BuildTestDeck(strike, 1);
            sourceDeck.AddCard(leech);

            var controller = CreateTestController(data, new CombatCharacter(data.MaxHealth), sourceDeck);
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
            int total = 0;
            foreach (EffectEntry entry in card.EffectEntries)
            {
                if (entry.Target == target) total += entry.Amount;
            }
            return total;
        }

        private static string DescribeCombatState(CombatController controller)
        {
            var enemyHealths = new List<int>();
            foreach (CombatCharacter enemy in controller.Enemies)
            {
                enemyHealths.Add(enemy.CurrentHealth);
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
    }
}
