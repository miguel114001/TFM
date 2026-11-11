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
        public EnemyArchetypeData InitialArchetype => this.initialArchetype;
        public IReadOnlyList<BehaviourPhase> Phases => this.phases;

        public EnemyArchetypeData GetArchetype(int phaseIndex)
        {
            if(phaseIndex == 0)
            {
                return this.initialArchetype;
            }
            else
            {
                return this.phases[phaseIndex - 1].Archetype;
            }
        }

        private void OnValidate()
        {
            if(this.initialArchetype == null)
            {
                Debug.LogWarning($"Phased behaviour '{name}' has no initial archetype.", this);
            }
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

    }
}
