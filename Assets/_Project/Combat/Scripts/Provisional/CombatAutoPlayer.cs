using System;
using System.Collections.Generic;
using AnadaEterna.Cards;

namespace AnadaEterna.Combat
{
    public static class CombatAutoPlayer
    {
        public static string Play(CombatController controller, bool playCards, int maxTurns)
        {
            if (controller == null)
            {
                throw new ArgumentNullException(nameof(controller));
            }

            var lines = new List<string>();

            void OnEnemyActionExecuted(CombatEnemy enemy, EnemyActionData action)
            {
                lines.Add($"enemy {IndexOfEnemy(controller, enemy)} executed {action.name}");
            }

            void OnCombatEnded(CombatResult result)
            {
                lines.Add($"Combat ended: {result}");
            }

            controller.EnemyActionExecuted += OnEnemyActionExecuted;
            controller.CombatEnded += OnCombatEnded;
            int turnsPlayed = 0;
            try
            {
                controller.StartCombat();
                while (controller.Phase == CombatPhase.PlayerTurn && turnsPlayed < maxTurns)
                {
                    turnsPlayed++;
                    lines.Add(DescribeTurn(controller));
                    lines.Add(DescribeHand(controller));
                    lines.Add(DescribeEnemies(controller));
                    if (playCards)
                    {
                        PlayHand(controller, lines);
                    }
                    if (controller.Phase != CombatPhase.PlayerTurn)
                    {
                        break;
                    }
                    controller.EndPlayerTurn();
                }
            }
            finally
            {
                controller.EnemyActionExecuted -= OnEnemyActionExecuted;
                controller.CombatEnded -= OnCombatEnded;
            }

            string outcome = controller.Phase == CombatPhase.Ended ? controller.Result.ToString() : "Turn limit reached";
            lines.Add($"Result: {outcome} | turns {turnsPlayed} | player HP {controller.PlayerCharacter.CurrentHealth}/{controller.PlayerCharacter.MaxHealth}");
            return string.Join("\n", lines);
        }

        private static string DescribeTurn(CombatController controller)
        {
            CombatCharacter player = controller.PlayerCharacter;
            return $"Turn {controller.TurnNumber} | energy {controller.CurrentEnergy}/{controller.MaxEnergy} | player HP {player.CurrentHealth}/{player.MaxHealth}";
        }

        private static string DescribeHand(CombatController controller)
        {
            var names = new List<string>();
            foreach (CardInstance card in controller.CombatDeck.Hand)
            {
                names.Add(card.Data.name);
            }
            return $"hand: [{string.Join(", ", names)}]";
        }

        private static string DescribeEnemies(CombatController controller)
        {
            var parts = new List<string>();
            for (int i = 0; i < controller.Enemies.Count; i++)
            {
                CombatEnemy enemy = controller.Enemies[i];
                string intent = enemy.PreparedAction == null ? "-" : enemy.PreparedAction.name;
                parts.Add($"{i}: {enemy.Character.CurrentHealth}/{enemy.Character.MaxHealth} {intent}");
            }
            return $"enemies: {string.Join(", ", parts)}";
        }

        //Plays a copy of the hand in order and stops as soon as the combat ends.
        private static void PlayHand(CombatController controller, List<string> lines)
        {
            var handCopy = new List<CardInstance>(controller.CombatDeck.Hand);
            foreach (CardInstance card in handCopy)
            {
                if (!controller.CanSpendEnergy(card.CardCost))
                {
                    continue;
                }

                CombatCharacter target = null;
                string targetText = "";
                if (card.RequiresSelection)
                {
                    int targetIndex = FirstAliveEnemyIndex(controller);
                    if (targetIndex < 0)
                    {
                        lines.Add($"play {card.Data.name} -> no target");
                        continue;
                    }
                    target = controller.Enemies[targetIndex].Character;
                    targetText = $"enemy {targetIndex}: ";
                }

                PlayCardResult result = controller.TryPlayCard(card, target);
                lines.Add($"play {card.Data.name} -> {targetText}{result}");
                if (controller.Phase == CombatPhase.Ended)
                {
                    break;
                }
            }
        }

        private static int FirstAliveEnemyIndex(CombatController controller)
        {
            for (int i = 0; i < controller.Enemies.Count; i++)
            {
                if (controller.Enemies[i].Character.IsAlive)
                {
                    return i;
                }
            }
            return -1;
        }

        private static int IndexOfEnemy(CombatController controller, CombatEnemy enemy)
        {
            for (int i = 0; i < controller.Enemies.Count; i++)
            {
                if (ReferenceEquals(controller.Enemies[i], enemy))
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
