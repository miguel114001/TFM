using UnityEngine;
using AnadaEterna.Cards;
using AnadaEterna.Core;
using System.Collections.Generic;

namespace AnadaEterna.Combat
{ //PROVISIONAL: replaced by the real Combat system
    public static class CardExecutor
    {
        public static void Execute(CardData card, ICharacter source, ICharacter selectedEnemy, IReadOnlyList<ICharacter> enemies, RandomStream randomStream)
        {
            if (card == null)
            {
                Debug.LogWarning("Card is null.");
                return;
            }
            foreach (var entry in card.EffectEntries)
            {
                if (entry.Effect == null || entry.Target == EffectTarget.None)
                {
                    Debug.LogWarning("Effect or target is null.", card);
                    continue;
                }
                var targets = ResolveTargets(entry.Target, source, selectedEnemy, enemies, randomStream);
                if (targets == null || targets.Count == 0)
                {
                    Debug.LogWarning("No valid targets found.", card);
                    continue;
                }
                var context = new EffectContext(source, targets, entry.Amount);
                entry.Effect.ApplyEffect(context);
            }
        }
        private static List<ICharacter> ResolveTargets(EffectTarget target, ICharacter source, ICharacter selectedEnemy, IReadOnlyList<ICharacter> enemies, RandomStream randomStream)
        {
            switch (target)
            {
                case EffectTarget.Self:
                    if(source == null)
                    {
                        Debug.LogWarning("Source character is null.");
                        return new List<ICharacter>();
                    }
                    return new List<ICharacter> { source };
                case EffectTarget.SelectedEnemy:
                    if(selectedEnemy == null)
                    {
                        Debug.LogWarning("Selected enemy is null.");
                        return new List<ICharacter>();
                    }
                    if (!selectedEnemy.IsAlive)
                    {
                        Debug.LogWarning("Selected enemy is dead.");
                        return new List<ICharacter>();
                    }
                    return new List<ICharacter> { selectedEnemy };
                case EffectTarget.AllEnemies:
                    var aliveEnemies = GetAliveEnemies(enemies);
                    if (aliveEnemies.Count == 0)
                    {
                        Debug.LogWarning("No living enemies available.");
                    }
                    return aliveEnemies;
                case EffectTarget.RandomEnemy:
                    var aliveCandidates = GetAliveEnemies(enemies);
                    if (aliveCandidates.Count > 0)
                    {
                        if (randomStream == null)
                        {
                            Debug.LogWarning("Random stream is null.");
                            return new List<ICharacter>();
                        }
                        var randomIndex = randomStream.Next(0, aliveCandidates.Count);
                        return new List<ICharacter> { aliveCandidates[randomIndex] };
                    }
                    Debug.LogWarning("No living enemies available for random selection.");
                    return new List<ICharacter>();
                default:
                    Debug.LogWarning("Unhandled target type: " + target);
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
