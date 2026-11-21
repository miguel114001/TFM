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
        //Evitar bucles d'accions que no son d'atac en alguns casos concrets
        private const int MaxNonAttackRepeats = 2;
        private readonly Dictionary<CombatEnemy, ActionHistory> histories = new Dictionary<CombatEnemy, ActionHistory>();
        private readonly RandomStream randomStream;
        //fallback para enemigos sin archetype
        private readonly IEnemyActionSource fallbackSource;
        //para llamar al warning solo 1 vez por enemigo
        private readonly HashSet<CombatEnemy> warnedEnemies = new HashSet<CombatEnemy>();
        private readonly Dictionary<CombatEnemy, int> currentPhases = new Dictionary<CombatEnemy, int>();
        //para avisar solo 1 vez por enemigo cuando la lista de la fase no coincide con sus acciones
        private readonly HashSet<CombatEnemy> warnedEmptyPhaseActions = new HashSet<CombatEnemy>();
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

            IReadOnlyList<EnemyActionData> allActions = enemyData.Actions;
            IReadOnlyList<EnemyActionData> actions = this.GetAllowedActions(enemyData, context.Enemy, phaseInfo.Index);

            StringBuilder log = null;
            int headerLength = 0;
            if(this.LogDecisions)
            {
                log = new StringBuilder();
                log.Append($"[AI] Turn {context.TurnNumber} · {enemyData.name} ({archetype.name}");
                if(phaseInfo.HasPhases)
                {
                    log.Append($", phase {phaseInfo.Index + 1}/{phaseInfo.Count + 1}");
                    int allowedCount = actions == null ? 0 : actions.Count;
                    int totalCount = allActions == null ? 0 : allActions.Count;
                    log.Append($" · {allowedCount}/{totalCount} actions");
                }
                log.Append(")");
                headerLength = log.Length;
                if(phaseInfo.Changed)
                {
                    log.Append($"\n  phase change: {phaseInfo.PreviousIndex + 1} → {phaseInfo.Index + 1} (health {phaseInfo.HealthRatio:0.00} < {phaseInfo.Threshold:0.00})");
                }
            }

            EnemyActionData chosen = null;
            if(actions == null || actions.Count == 0)
            {
                Debug.LogWarning($"UtilityEnemyActionSource: enemy '{enemyData.name}' has no actions", enemyData);
            }
            else
            {
                chosen = ChooseFromActions(archetype, context.Enemy, actions, context, log);
            }

            this.RecordChoice(context.Enemy, chosen);

            if(log != null)
            {
                string chosenName = chosen != null ? chosen.name : "none";
                log.Insert(headerLength, $" → {chosenName}");
                Debug.Log(log.ToString(), enemyData);
            }
            return chosen;
        }

        private EnemyActionData ChooseFromActions(EnemyArchetypeData archetype, CombatEnemy enemy, IReadOnlyList<EnemyActionData> actions, EnemyActionContext context, StringBuilder log)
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
                bool onCooldown = this.IsOnCooldown(enemy, action);
                if(onCooldown)
                {
                    score = 0;
                }
                if(log != null)
                {
                    log.Append($"\n  {action.name} = {score:0.00}  ").Append(lineLog);
                    if(onCooldown)
                    {
                        log.Append($" (cooldown: repeated {this.histories[enemy].Repeats} turns)");
                    }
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
                //no attack available: fallback to first action so the enemy never gets stuck
                if(scoredActions.Count > 0)
                {
                    if(log != null)
                    {
                        log.Append("\n  no attack available: fallback to first action");
                    }
                    return scoredActions[0];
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
        private IReadOnlyList<EnemyActionData> GetAllowedActions(EnemyData enemyData, CombatEnemy enemy, int phaseIndex)
        {
            IReadOnlyList<EnemyActionData> allActions = enemyData.Actions;
            if(allActions == null || allActions.Count == 0)
            {
                return allActions;
            }
            //plain archetypes keep using every enemy action
            if(!(enemyData.Behaviour is PhasedBehaviourData phased))
            {
                return allActions;
            }
            //empty phase list = all the enemy actions
            IReadOnlyList<EnemyActionData> phaseActions = phased.GetActions(phaseIndex);
            if(phaseActions == null || phaseActions.Count == 0)
            {
                return allActions;
            }

            HashSet<EnemyActionData> phaseSet = new HashSet<EnemyActionData>(phaseActions);
            List<EnemyActionData> allowed = new List<EnemyActionData>(allActions.Count);
            for(int i = 0; i < allActions.Count; i++)
            {
                EnemyActionData action = allActions[i];
                if(action != null && phaseSet.Contains(action))
                {
                    allowed.Add(action);
                }
            }

            if(allowed.Count == 0)
            {
                if(this.warnedEmptyPhaseActions.Add(enemy))
                {
                    Debug.LogWarning($"Enemy '{enemyData.name}': phase {phaseIndex + 1} actions do not match any enemy action, using all actions", enemyData);
                }
                return allActions;
            }
            return allowed;
        }
        private bool IsOnCooldown(CombatEnemy enemy, EnemyActionData action)
        {
            if(!this.histories.TryGetValue(enemy, out ActionHistory history))
            {
                return false;
            }
            return history.LastAction == action && (action.Intent & IntentCategory.Attack) == 0 && history.Repeats >= MaxNonAttackRepeats;
        }
        private void RecordChoice(CombatEnemy enemy, EnemyActionData chosen)
        {
            if(chosen == null)
            {
                return;
            }
            this.histories.TryGetValue(enemy, out ActionHistory history);
            if(history.LastAction == chosen)
            {
                history.Repeats++;
            }
            else
            {
                history.LastAction = chosen;
                history.Repeats = 1;
            }
            this.histories[enemy] = history;
        }

        private readonly struct PhaseInfo
        {
            private readonly int index;
            private readonly int previousIndex;
            private readonly int count;
            private readonly float healthRatio;
            private readonly float threshold;

            public int Index => this.index;
            public int PreviousIndex => this.previousIndex;
            public int Count => this.count;
            public float HealthRatio => this.healthRatio;
            public float Threshold => this.threshold;
            public bool HasPhases => this.count > 0;
            public bool Changed => this.index != this.previousIndex;

            public PhaseInfo(int index, int previousIndex, int count, float healthRatio, float threshold)
            {
                this.index = index;
                this.previousIndex = previousIndex;
                this.count = count;
                this.healthRatio = healthRatio;
                this.threshold = threshold;
            }
        }
        private struct ActionHistory
        {
            public EnemyActionData LastAction;
            public int Repeats;
        }
    }
}
