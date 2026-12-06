using System;
using System.Collections.Generic;
using AnadaEterna.Core;
using UnityEngine;

namespace AnadaEterna.Run
{
    [CreateAssetMenu(fileName = "RelicPool_New", menuName = "AnadaEterna/Run/RelicPoolData")]
    public class RelicPoolData : ScriptableObject
    {
        [SerializeField] private List<RelicData> relics = new List<RelicData>();
        public IReadOnlyList<RelicData> Relics => this.relics;
        
        public RelicData Pick(RandomStream stream, ICollection<RelicData> owned)
        {
            if(stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }
            var candidates = new List<RelicData>(this.relics.Count);
            foreach(RelicData relic in this.relics)
            {
                if(relic != null && (owned == null || !owned.Contains(relic)))
                {
                    candidates.Add(relic);
                }
            }
            if(candidates.Count == 0)
            {
                return null;
            }
            return candidates[stream.Next(0, candidates.Count)];
        }
        private void OnValidate()
        {
            if (this.relics == null)
            {
                Debug.LogWarning($"RelicPoolData '{name}' has a null relics list.", this);
                return;
            }
            var firstIndexes = new Dictionary<RelicData, int>();
            for (int i = 0; i < this.relics.Count; i++)
            {
                RelicData relic = this.relics[i];
                if (relic == null)
                {
                    Debug.LogWarning($"RelicPoolData '{name}' has a null RelicData at index {i}.", this);
                    continue;
                }
                if (firstIndexes.TryGetValue(relic, out int firstIndex))
                {
                    Debug.LogWarning($"RelicPoolData '{name}' has a duplicate relic '{relic.name}' at index {i} (first at index {firstIndex}).", this);
                    continue;
                }
                firstIndexes.Add(relic, i);
            }
        }
    }
}
