using System.Collections.Generic;
using AnadaEterna.Core;
using UnityEngine;

namespace AnadaEterna.Run
{
    [CreateAssetMenu(fileName = "EncounterPool_New", menuName = "AnadaEterna/Run/EncounterPool")]
    public class EncounterPoolData : ScriptableObject
    {
        [SerializeField] private List<EncounterData> encounters = new List<EncounterData>();
        public List<EncounterData> Encounters => this.encounters;
        public EncounterData Pick(RandomStream random, EncounterData exclude)
        {
            //Avoid duplicates
            List<EncounterData> candidates = new List<EncounterData>(this.encounters.Count);
            foreach (EncounterData encounter in this.encounters)
            {
                if (encounter != null && encounter.Enemies.Count > 0 && !candidates.Contains(encounter))
                {
                    candidates.Add(encounter);
                }
            }

            if (candidates.Count > 1)
            {
                candidates.Remove(exclude);
            }

            if (candidates.Count == 0)
            {
                return null;
            }

            return candidates[random.Next(0, candidates.Count)];
        }

        private void OnValidate()
        {
            if (this.encounters == null || this.encounters.Count == 0)
            {
                Debug.LogWarning($"EncounterPool '{name}' has no encounters.", this);
                return;
            }

            for (int i = 0; i < this.encounters.Count; i++)
            {
                EncounterData encounter = this.encounters[i];
                if (encounter == null)
                {
                    Debug.LogWarning($"EncounterPool '{name}': slot {i} has no encounter assigned.", this);
                    continue;
                }

                int firstIndex = this.encounters.IndexOf(encounter);
                if (firstIndex < i)
                {
                    Debug.LogWarning($"EncounterPool '{name}' has a duplicate encounter '{encounter.name}' at index {i} (first at index {firstIndex}).", this);
                }
            }
        }
    }
}
