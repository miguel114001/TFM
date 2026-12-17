using UnityEngine;
using System;
using System.Collections.Generic;
using AnadaEterna.Core;

namespace AnadaEterna.Run
{
    [CreateAssetMenu(fileName = "EventPool_New", menuName = "AnadaEterna/Run/EventPoolData")]
    public class EventPoolData : ScriptableObject
    {
        [SerializeField] private List<EventData> events = new List<EventData>();
        public IReadOnlyList<EventData> Events => events;
        public EventData PickRandomEvent(RandomStream stream, ICollection<EventData> seen)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            var unseen = new List<EventData>(this.events.Count);
            var all = new List<EventData>(this.events.Count);
            foreach (EventData gameEvent in this.events)
            {
                if (gameEvent == null)
                {
                    continue;
                }
                all.Add(gameEvent);
                if (seen == null || !seen.Contains(gameEvent))
                {
                    unseen.Add(gameEvent);
                }
            }
            List<EventData> candidates = unseen.Count > 0 ? unseen : all;
            if (candidates.Count == 0)
            {
                return null;
            }

            return candidates[stream.Next(0, candidates.Count)];
        }
        private void OnValidate()
        {
            if (this.events == null)
            {
                Debug.LogWarning($"EventPoolData '{name}' has a null events list.", this);
                return;
            }
            var firstIndexes = new Dictionary<EventData, int>();
            for (int i = 0; i < this.events.Count; i++)
            {
                EventData gameEvent = this.events[i];
                if (gameEvent == null)
                {
                    Debug.LogWarning($"EventPoolData '{name}' has a null EventData at index {i}.", this);
                    continue;
                }
                if (firstIndexes.TryGetValue(gameEvent, out int firstIndex))
                {
                    Debug.LogWarning($"EventPoolData '{name}' has a duplicate event '{gameEvent.name}' at index {i} (first at index {firstIndex}).", this);
                    continue;
                }
                firstIndexes.Add(gameEvent, i);
            }
        }
    }
}
