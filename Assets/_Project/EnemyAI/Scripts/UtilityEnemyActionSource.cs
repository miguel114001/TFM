using System;
using System.Collections.Generic;
using System.Text;
using AnadaEterna.Combat;
using AnadaEterna.Core;
using UnityEngine;

namespace AnadaEterna.EnemyAI
{
    public class UtilityEnemyActionSource : IEnemyActionSource
    {
        //threshold para considerar candidatos acciones con puntuacion >= best * 0.95
        private const float TieTolerance = 0.95f; 
        private readonly RandomStream randomStream;
        //fallback para enemigos sin archetype
        private readonly IEnemyActionSource fallbackSource;
        //para llamar al warning solo 1 vez por enemigo
        private readonly HashSet<CombatEnemy> warnedEnemies = new HashSet<CombatEnemy>();
        private readonly Dictionary<CombatEnemy, int> currentPhases = new Dictionary<CombatEnemy, int>();
        public bool LogDecisions { get; set; }

        public UtilityEnemyActionSource(RunSeed seed, int combatIndex, IEnemyActionSource fallbackSource)
        {
            if(combatIndex < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(combatIndex), combatIndex, "Index out of range");
            }
            if(fallbackSource == null)
            {
                throw new ArgumentNullException(nameof(fallbackSource));
            }
            this.randomStream = seed.CreateStream(CombatSetup.AiContext, combatIndex);
            this.fallbackSource = fallbackSource;
        }
        public EnemyActionData ChooseAction(EnemyActionContext context)
        {
            if(context == null || context.Enemy == null)
            {
                Debug.LogWarning("UtilityEnemyActionSource: context or enemy is null");
                return null;
            }
            EnemyData enemyData = context.Enemy.Data;
            EnemyArchetypeData archetype = this.GetEnemyArchetype(context, out PhaseInfo phaseInfo);
            if(archetype == null)
            {
                if (this.warnedEnemies.Add(context.Enemy))
                {
                    Debug.LogWarning($"Enemy '{enemyData.name}' has no archetype, using fallback", enemyData);
                }
                return this.fallbackSource.ChooseAction(context);
            }

            StringBuilder log = null;
            int headerLength = 0;
            if(this.LogDecisions)
            {
                log = new StringBuilder();
                log.Append($"[AI] Turn {context.TurnNumber} · {enemyData.name} ({archetype.name}");
                if(phaseInfo.HasPhases)
                {
                    log.Append($", phase {phaseInfo.Index + 1}/{phaseInfo.Count + 1}");
                }
                log.Append(")");
                headerLength = log.Length;
                if(phaseInfo.Changed)
                {
                    log.Append($"\n  phase change: {phaseInfo.PreviousIndex + 1} → {phaseInfo.Index + 1} (health {phaseInfo.HealthRatio:0.00} < {phaseInfo.Threshold:0.00})");
                }
            }

            EnemyActionData chosen = null;
            IReadOnlyList<EnemyActionData> actions = enemyData.Actions;
            if(actions == null || actions.Count == 0)
            {
                Debug.LogWarning($"UtilityEnemyActionSource: enemy '{enemyData.name}' has no actions", enemyData);
            }
            else
            {
                chosen = this.ChooseFromActions(archetype, actions, context, log);
            }

            if(log != null)
            {
                string chosenName = chosen != null ? chosen.name : "none";
                log.Insert(headerLength, $" → {chosenName}");
                Debug.Log(log.ToString(), enemyData);
            }
            return chosen;
        }

        private EnemyActionData ChooseFromActions(EnemyArchetypeData archetype, IReadOnlyList<EnemyActionData> actions, EnemyActionContext context, StringBuilder log)
        {
            //score every no null action and track best score
            var scoredActions = new List<EnemyActionData>(actions.Count);
            var scores = new List<float>(actions.Count);
            StringBuilder lineLog = log != null ? new StringBuilder() : null;
            float bestScore = 0f;
            for(int i = 0; i < actions.Count; i++)
            {
                EnemyActionData action = actions[i];
                if(action == null)
                {
                    continue;
                }
                if(lineLog != null)
                {
                    lineLog.Clear();
                }
                float score = UtilityScorer.ScoreAction(archetype, action, context, lineLog);
                if(log != null)
                {
                    log.Append($"\n  {action.name} = {score:0.00}  ").Append(lineLog);
                }
                scoredActions.Add(action);
                scores.Add(score);
                bestScore = Mathf.Max(bestScore, score);
            }
            //all scored 0 fallback action
            if(bestScore <= 0)
            {
                if(log != null)
                {
                    log.Append("\n  all scores 0: safe fallback to first attack");
                }
                for(int i = 0; i < scoredActions.Count; i++)
                {
                    if((scoredActions[i].Intent & IntentCategory.Attack) != 0)
                    {
                        return scoredActions[i];
                    }
                }
                return null;
            }

            //actions candidates with best score chosen in list order
            float threshold = bestScore * TieTolerance;
            var candidates = new List<EnemyActionData>(scoredActions.Count);
            for(int i = 0; i < scoredActions.Count; i++)
            {
                if(scores[i] >= threshold)
                {
                    candidates.Add(scoredActions[i]);
                }
            }
            if(candidates.Count == 1)
            {
                return candidates[0];
            }
            int index = this.randomStream.Next(0, candidates.Count);
            if(log != null)
            {
                log.Append($"\n  tie: {candidates.Count} candidates >= {threshold:0.00}, random pick {index}");
            }
            return candidates[index];
        }

        private EnemyArchetypeData GetEnemyArchetype(EnemyActionContext context, out PhaseInfo phaseInfo)
        {
            phaseInfo = default;
            EnemyBehaviourData behaviour = context.Enemy.Data.Behaviour;
            if(behaviour is EnemyArchetypeData archetype)
            {
                return archetype;
            }
            if(behaviour is PhasedBehaviourData phased)
            {
                IReadOnlyList<BehaviourPhase> phases = phased.Phases;
                int count = phases == null ? 0 : phases.Count;
                float healthRatio = ConsiderationInputs.Compute(ConsiderationInput.OwnHealth, context);

                // Deepest phase whose threshold is above the current ratio (may skip several phases in one hit)
                int reachedIndex = 0;
                for(int i = 0; i < count; i++)
                {
                    BehaviourPhase phase = phases[i];
                    if(healthRatio < phase.HealthThreshold)
                    {
                        reachedIndex = i + 1;
                    }
                }

                // Never go back, even if the enemy heals
                this.currentPhases.TryGetValue(context.Enemy, out int storedIndex);
                int index = Mathf.Max(reachedIndex, storedIndex);
                this.currentPhases[context.Enemy] = index;

                // Threshold of the phase reached; only logged when the phase changes, so index > 0
                float threshold = index > 0 ? phases[index - 1].HealthThreshold : 1f;
                phaseInfo = new PhaseInfo(index, storedIndex, count, healthRatio, threshold);
                return phased.GetArchetype(index);
            }
            return null;
        }

        private readonly struct PhaseInfo
        {
            public int Index { get; }
            public int PreviousIndex { get; }
            public int Count { get; }
            public float HealthRatio { get; }
            public float Threshold { get; }
            public bool HasPhases => this.Count > 0;
            public bool Changed => this.Index != this.PreviousIndex;

            public PhaseInfo(int index, int previousIndex, int count, float healthRatio, float threshold)
            {
                this.Index = index;
                this.PreviousIndex = previousIndex;
                this.Count = count;
                this.HealthRatio = healthRatio;
                this.Threshold = threshold;
            }
        }
    }
}
