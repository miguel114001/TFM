using System;
using System.Collections.Generic;
using AnadaEterna.Combat;
using UnityEngine;

namespace AnadaEterna.EnemyAI
{
    [Serializable]
    public class IntentProfile
    {
        [SerializeField] private IntentCategory category = IntentCategory.Attack;
        [SerializeField, Min(0f)] private float weight = 1f;
        [SerializeField] private List<ConsiderationData> considerations = new List<ConsiderationData>();
        public IntentCategory Category => this.category;
        public float Weight => this.weight;
        public IReadOnlyList<ConsiderationData> Considerations => this.considerations;
    }
}
