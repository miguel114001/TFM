using System;
using UnityEngine;
using System.Collections.Generic;
using AnadaEterna.Combat;

namespace AnadaEterna.EnemyAI
{
    [Serializable]
    public class BehaviourPhase
    {
        [SerializeField, Range(0, 1)] private  float healthThreshold;
        [SerializeField] private EnemyArchetypeData archetype;
        [SerializeField] private List<EnemyActionData> actions = new List<EnemyActionData>();
        public float HealthThreshold => this.healthThreshold;
        public EnemyArchetypeData Archetype => this.archetype;
        public IReadOnlyList<EnemyActionData> Actions => this.actions;
    }
}
