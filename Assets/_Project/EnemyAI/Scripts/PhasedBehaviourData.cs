using System;
using System.Collections.Generic;
using AnadaEterna.Combat;
using UnityEngine;

namespace AnadaEterna.EnemyAI
{
    [CreateAssetMenu(fileName = "PhasedBehaviour_New", menuName = "AnadaEterna/EnemyAI/PhasedBehaviour")]
    public class PhasedBehaviourData : EnemyBehaviourData
    {
        [SerializeField] private EnemyArchetypeData initialArchetype;
        [SerializeField] private List<BehaviourPhase> phases = new List<BehaviourPhase>();
        [SerializeField] private List<EnemyActionData> initialActions = new List<EnemyActionData>();
        public EnemyArchetypeData InitialArchetype => this.initialArchetype;
        public IReadOnlyList<BehaviourPhase> Phases => this.phases;
        public IReadOnlyList<EnemyActionData> InitialActions => this.initialActions;

        public EnemyArchetypeData GetArchetype(int phaseIndex)
        {
            CheckPhaseIndex(phaseIndex);
            return phaseIndex == 0 ? this.initialArchetype : this.phases[phaseIndex - 1].Archetype;
        }

        public IReadOnlyList<EnemyActionData> GetActions(int phaseIndex)
        {
            CheckPhaseIndex(phaseIndex);
            return phaseIndex == 0 ? this.initialActions : this.phases[phaseIndex - 1].Actions;
        }

        private void OnValidate()
        {
            if(this.initialArchetype == null)
            {
                Debug.LogWarning($"Phased behaviour '{name}' has no initial archetype.", this);
            }
            ValidateActions(this.initialActions, "initial phase");
            if(this.phases == null || this.phases.Count == 0)
            {
                Debug.LogWarning($"Phased behaviour '{name}' has no phases. Use a plain archetype instead.", this);
                return;
            }
            float previousThreshold = float.PositiveInfinity;
            for(int i = 0; i < this.phases.Count; i++)
            {
                BehaviourPhase phase = this.phases[i];
                if(phase == null)
                {
                    continue;
                }
                if(phase.Archetype == null)
                {
                    Debug.LogWarning($"Phased behaviour '{name}': phase {i} has no archetype.", this);
                }
                ValidateActions(phase.Actions, $"phase {i}");
                float threshold = phase.HealthThreshold;
                if(threshold <= 0f || threshold >= 1f)
                {
                    Debug.LogWarning($"Phased behaviour '{name}': phase {i} threshold must be greater than 0 and less than 1.", this);
                }
                if(threshold >= previousThreshold)
                {
                    Debug.LogWarning($"Phased behaviour '{name}': phase {i} threshold must be strictly lower than the previous phase threshold.", this);
                }
                previousThreshold = threshold;
            }
        }
        private void ValidateActions(IReadOnlyList<EnemyActionData> actions, string label)
        {
            if(actions == null || actions.Count == 0)
            {
                return;
            }
            HashSet<EnemyActionData> seen = new HashSet<EnemyActionData>();
            bool hasAttack = false;
            for(int i = 0; i < actions.Count; i++)
            {
                EnemyActionData action = actions[i];
                if(action == null)
                {
                    Debug.LogWarning($"Phased behaviour '{name}': {label} action {i} is null.", this);
                    continue;
                }
                if(!seen.Add(action))
                {
                    Debug.LogWarning($"Phased behaviour '{name}': {label} action '{action.name}' is duplicated (entry {i}).", this);
                }
                if((action.Intent & IntentCategory.Attack) != 0)
                {
                    hasAttack = true;
                }
            }
            if(!hasAttack)
            {
                Debug.LogWarning($"Phased behaviour '{name}': {label} has no action with Attack intent.", this);
            }
        }
        private void CheckPhaseIndex(int phaseIndex)
        {
            int count = this.phases == null ? 0 : this.phases.Count;
            if(phaseIndex < 0 || phaseIndex > count)
            {
                throw new ArgumentOutOfRangeException(nameof(phaseIndex), phaseIndex, "Index out of range");
            }
        }
    }
}
