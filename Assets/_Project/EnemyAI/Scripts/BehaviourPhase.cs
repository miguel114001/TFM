using System;
using UnityEngine;

namespace AnadaEterna.EnemyAI
{
    [Serializable]
    public class BehaviourPhase
    {
        [SerializeField, Range(0, 1)] private  float healthThreshold;
        [SerializeField] private EnemyArchetypeData archetype;
        public float HealthThreshold => this.healthThreshold;
        public EnemyArchetypeData Archetype => this.archetype;
    }
}
