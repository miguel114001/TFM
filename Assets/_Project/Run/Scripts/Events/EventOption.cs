using UnityEngine;
using System.Collections.Generic;
using System;

namespace AnadaEterna.Run
{
    [Serializable]
    public class EventOption
    {
        [SerializeField] private string labelKey;
        [SerializeField] private string resultKey;
        [SerializeField] private List<EventOutcome> outcomes = new List<EventOutcome>();
        public string LabelKey => labelKey;
        public string ResultKey => resultKey;
        public IReadOnlyList<EventOutcome> Outcomes => outcomes;
    }
}
