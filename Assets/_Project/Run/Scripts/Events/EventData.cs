using UnityEngine;
using System.Collections.Generic;
using AnadaEterna.Core;

namespace AnadaEterna.Run
{
    [CreateAssetMenu(fileName = "Event_New", menuName = "AnadaEterna/Run/EventData")]
    public class EventData : ScriptableObject
    {
        private const int MinOptions = 2;
        private const int MaxOptions = 3;

        [SerializeField] private string titleKey;
        [SerializeField] private string textKey;
        [SerializeField] private Sprite image;
        [SerializeField] private List<EventOption> options = new List<EventOption>();
        public string TitleKey => titleKey;
        public string TextKey => textKey;
        public Sprite Image => image;
        public IReadOnlyList<EventOption> Options => options;

        private void OnValidate()
        {
            ValidateKey(this.titleKey, "title key");
            ValidateKey(this.textKey, "text key");

            if (this.options.Count < MinOptions || this.options.Count > MaxOptions)
            {
                Debug.LogWarning($"Event '{name}' has {this.options.Count} options; expected between {MinOptions} and {MaxOptions}.", this);
            }

            for (int i = 0; i < this.options.Count; i++)
            {
                EventOption option = this.options[i];

                ValidateKey(option.LabelKey, $"option {i} label key");
                ValidateKey(option.ResultKey, $"option {i} result key");

                for (int j = 0; j < option.Outcomes.Count; j++)
                {
                    ValidateOutcome(i, j, option.Outcomes[j]);
                }
            }
        }

        private void ValidateKey(string key, string label)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                Debug.LogWarning($"Event '{name}': {label} is empty.", this);
            }
            else if (!TextTable.Contains(key))
            {
                Debug.LogWarning($"Event '{name}': {label} '{key}' was not found in the text table.", this);
            }
        }

        private void ValidateOutcome(int optionIndex, int outcomeIndex, EventOutcome outcome)
        {
            string prefix = $"Event '{name}': option {optionIndex}, outcome {outcomeIndex}";

            if (outcome.Type == EventOutcomeType.AddCard && outcome.Card == null)
            {
                Debug.LogWarning($"{prefix}: AddCard has no card assigned.", this);
            }

            if (outcome.NeedsAmount && outcome.Amount == 0)
            {
                Debug.LogWarning($"{prefix}: {outcome.Type} has amount 0.", this);
            }

            if (outcome.Type != EventOutcomeType.AddCard && outcome.Card != null)
            {
                Debug.LogWarning($"{prefix}: {outcome.Type} has a card assigned but does not use it.", this);
            }
        }
    }
}
