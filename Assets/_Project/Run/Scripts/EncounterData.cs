using System.Collections.Generic;
using AnadaEterna.Combat;
using UnityEngine;

namespace AnadaEterna.Run
{
    [CreateAssetMenu(fileName = "Encounter_New", menuName = "AnadaEterna/Run/Encounter")]
    public class EncounterData : ScriptableObject
    {
        [SerializeField] private List<EnemyData> enemies = new List<EnemyData>();
        public IReadOnlyList<EnemyData> Enemies => this.enemies;
        private void OnValidate()
        {
            if(this.enemies == null || this.enemies.Count == 0)
            {
                Debug.LogWarning($"Encounter '{name}' has no enemies", this);
                return;
            }
            for(int i = 0; i < this.enemies.Count; i++)
            {
                if(this.enemies[i] == null)
                {
                    Debug.LogWarning($"Encounter '{name}': slot {i} has no enemy assigned", this);
                }
            }
        }
    }
}
