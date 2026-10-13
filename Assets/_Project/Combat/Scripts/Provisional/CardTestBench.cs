using UnityEngine;
using AnadaEterna.Cards;
using AnadaEterna.Core;
using System.Collections.Generic;

namespace AnadaEterna.Combat
{ //PROVISIONAL: replaced by the real Combat system
    public class CardTestBench : MonoBehaviour
    {
        [SerializeField] private ProvisionalCharacter player;
        [SerializeField] private List<ProvisionalCharacter> enemies;
        [SerializeField] private ProvisionalCharacter selectedEnemy;
        [SerializeField] private CardData card;
        [SerializeField, Min(0)] private int energy = 3;
        [SerializeField] private DeckData starterDeck;
        [SerializeField] private int runSeedValue = 0;
        [SerializeField] PlayerCharacterData playerData;

        private Deck deck;
        private RunSeed runSeed;
        private RandomStream randomStream;

        private RandomStream GetCombatStream()
        {
            if (randomStream == null)
            {
                int seedValue = runSeedValue;
                if (seedValue == 0)
                {
                    seedValue = Random.Range(int.MinValue, int.MaxValue);
                    if (seedValue == 0)
                    {
                        seedValue = 1; // 0 in the Inspector means "random", so a logged 0 could not be replayed
                    }
                }

                runSeed = new RunSeed(seedValue);
                randomStream = runSeed.CreateStream("combat");
                Debug.Log($"Run seed: {runSeed.Value}. Set it in runSeedValue to repeat this run.");
            }

            return randomStream;
        }

        public bool TryPlayCard(CardData cardToPlay)
        {
            if (cardToPlay == null)
            {
                Debug.LogWarning("Card to play is null.");
                return false;
            }

            if (player == null)
            {
                Debug.LogWarning("Player is not assigned.");
                return false;
            }

            if (cardToPlay.RequiresSelection && selectedEnemy == null)
            {
                Debug.LogWarning("Card requires a selected enemy, but none is selected.");
                return false;
            }

            if (cardToPlay.RequiresSelection && !selectedEnemy.IsAlive)
            {
                Debug.LogWarning("Selected enemy is dead.");
                return false;
            }

            if (energy < cardToPlay.CardCost)
            {
                Debug.LogWarning("Not enough energy to play the card.");
                return false;
            }

            var validEnemies = new List<ICharacter>();
            foreach (var enemy in enemies)
            {
                if (enemy != null)
                {
                    validEnemies.Add(enemy);
                }
            }

            energy -= cardToPlay.CardCost;
            CardExecutor.Execute(cardToPlay, player, selectedEnemy, validEnemies, GetCombatStream());

            if (selectedEnemy != null && !selectedEnemy.IsAlive)
            {
                selectedEnemy = null;
            }

            return true;
        }

        public bool TrySelectEnemy(ProvisionalCharacter enemy)
        {
            if (enemy == null)
            {
                Debug.LogWarning("Enemy to select is null.");
                return false;
            }

            if (!enemy.IsAlive)
            {
                Debug.LogWarning("Dead enemies cannot be selected.");
                return false;
            }

            selectedEnemy = enemy;
            return true;
        }

        [ContextMenu("Play Card")]
        private void PlayCard()
        {
            if (TryPlayCard(card))
            {
                Debug.Log($"Played '{CardTextFormatter.GetName(card)}': {CardTextFormatter.GetDescription(card)} Energy left: {energy}");
            }
        }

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

            character.TakeDamage(-3); // logs the expected warning
            CheckStep("damage -3", 15, 1, 0);

            character.Heal(3);
            CheckStep("heal 3", 18, 2, 0);

            character.Heal(100);
            CheckStep("heal 100", 20, 3, 0);

            character.Heal(5);
            CheckStep("heal at full health", 20, 3, 0);

            character.TakeDamage(100);
            CheckStep("damage 100", 0, 4, 1);

            character.TakeDamage(5); // logs the expected warning (dead character)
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
    }
}
