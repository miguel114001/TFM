using UnityEngine;
using AnadaEterna.Cards;
using AnadaEterna.Core;
using System.Collections.Generic;

namespace AnadaEterna.Combat
{
    public static class EffectExecutor
    {
        //Runs every effect entry of a card, in list order
        public static void Execute(CardInstance card, ICharacter source, ICharacter selectedEnemy, IReadOnlyList<ICharacter> enemies, RandomStream randomStream)
        {
            if (card == null)
            {
                Debug.LogWarning("Card is null.");
                return;
            }
            ExecuteEntries(card.EffectEntries, card.Data, source, selectedEnemy, enemies, randomStream);
        }

        //Runs every effect entry of an enemy action, in list order. Targets keep their EffectTarget names, seen from the enemy side
        public static void Execute(EnemyActionData action, ICharacter source, ICharacter opponent, IReadOnlyList<ICharacter> opponents, RandomStream randomStream)
        {
            if (action == null)
            {
                Debug.LogWarning("Enemy action is null.");
                return;
            }
            ExecuteEntries(action.EffectEntries, action, source, opponent, opponents, randomStream);
        }

        private static void ExecuteEntries(IReadOnlyList<EffectEntry> entries, UnityEngine.Object context, ICharacter source, ICharacter selectedEnemy, IReadOnlyList<ICharacter> enemies, RandomStream randomStream)
        {
            foreach (var entry in entries)
            {
                if (entry.Effect == null || entry.Target == EffectTarget.None)
                {
                    Debug.LogWarning("Effect or target is null.", context);
                    continue;
                }
                var targets = ResolveTargets(entry.Target, context, source, selectedEnemy, enemies, randomStream);
                if (targets == null || targets.Count == 0)
                {
                    Debug.LogWarning("No valid targets found.", context);
                    continue;
                }
                var effectContext = new EffectContext(source, targets, entry.Amount);
                entry.Effect.ApplyEffect(effectContext);
            }
        }


        private static List<ICharacter> ResolveTargets(EffectTarget target, UnityEngine.Object context, ICharacter source, ICharacter selectedEnemy, IReadOnlyList<ICharacter> enemies, RandomStream randomStream)
        {
            switch (target)
            {
                case EffectTarget.Self:
                    if(source == null)
                    {
                        Debug.LogWarning("Source character is null.", context);
                        return new List<ICharacter>();
                    }
                    return new List<ICharacter> { source };
                case EffectTarget.SelectedEnemy:
                    if(selectedEnemy == null)
                    {
                        Debug.LogWarning("Selected enemy is null.", context);
                        return new List<ICharacter>();
                    }
                    if (!selectedEnemy.IsAlive)
                    {
                        Debug.LogWarning("Selected enemy is dead.", context);
                        return new List<ICharacter>();
                    }
                    return new List<ICharacter> { selectedEnemy };
                case EffectTarget.AllEnemies:
                    var aliveEnemies = GetAliveEnemies(enemies);
                    if (aliveEnemies.Count == 0)
                    {
                        Debug.LogWarning("No living enemies available.", context);
                    }
                    return aliveEnemies;
                case EffectTarget.RandomEnemy:
                    var aliveCandidates = GetAliveEnemies(enemies);
                    if (aliveCandidates.Count > 0)
                    {
                        if (randomStream == null)
                        {
                            Debug.LogWarning("Random stream is null.", context);
                            return new List<ICharacter>();
                        }
                        var randomIndex = randomStream.Next(0, aliveCandidates.Count);
                        return new List<ICharacter> { aliveCandidates[randomIndex] };
                    }
                    Debug.LogWarning("No living enemies available for random selection.", context);
                    return new List<ICharacter>();
                default:
                    Debug.LogWarning("Unhandled target type: " + target, context);
                    return new List<ICharacter>();
            }
        }

        private static List<ICharacter> GetAliveEnemies(IReadOnlyList<ICharacter> enemies)
        {
            var alive = new List<ICharacter>();
            if (enemies == null)
            {
                return alive;
            }
            foreach (var enemy in enemies)
            {
                if (enemy != null && enemy.IsAlive)
                {
                    alive.Add(enemy);
                }
            }
            return alive;
        }

    }
}
