using UnityEngine;
using System.Collections.Generic;
using AnadaEterna.Core;
using AnadaEterna.Combat;

namespace AnadaEterna.EnemyAI
{
    public static class ConsiderationInputs
    {
        public static float Compute(ConsiderationInput input, EnemyActionContext context)
        {
            if(context == null)
            {
                return 0f;
            }
            switch(input)
            {
                case ConsiderationInput.OwnHealth:
                    return HealthRatio(context.Enemy.Character);
                case ConsiderationInput.MostInjuredAllyHealth:
                {
                    CombatCharacter ally = FindMostInjuredAlly(context);
                    return ally == null ? 1f : HealthRatio(ally);
                }
                case ConsiderationInput.PlayerHealth:
                    return HealthRatio(context.Player);
                case ConsiderationInput.PlayerHasNoNegativeStatus:
                {
                    bool hasNegative = context.Player.GetStatusTurns(StatusType.Weak) > 0 || context.Player.GetStatusTurns(StatusType.Vulnerable) > 0;
                    return hasNegative ? 0f : 1f;
                }
                case ConsiderationInput.MostInjuredAllyHasNoShield:
                {
                    CombatCharacter ally = FindMostInjuredAlly(context);
                    if(ally == null)
                    {
                        return 0f;
                    }
                    return ally.Shield > 0 ? 0f : 1f;
                }
                default:
                    Debug.LogWarning($"ConsiderationInputs: unhandled input {input}.");
                    return 0f;
            }
        }

        private static float HealthRatio(CombatCharacter character)
        {
            if(character == null || character.MaxHealth <= 0)
            {
                return 0f;
            }
            return (float)character.CurrentHealth / character.MaxHealth;
        }

        // Delegates to AllySelector; null if there is no living ally.
        private static CombatCharacter FindMostInjuredAlly(EnemyActionContext context)
        {
            List<ICharacter> allies = new List<ICharacter>(context.Enemies.Count);
            foreach(CombatEnemy enemy in context.Enemies)
            {
                allies.Add(enemy == null ? null : enemy.Character);
            }
            return AllySelector.FindMostInjured(context.Enemy.Character, allies) as CombatCharacter;
        }
    }
}
