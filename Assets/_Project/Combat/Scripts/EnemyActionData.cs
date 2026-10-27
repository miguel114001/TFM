using UnityEngine;
using System.Collections.Generic;
using AnadaEterna.Cards;
using AnadaEterna.Core;

namespace AnadaEterna.Combat
{
    [CreateAssetMenu(fileName = "EnemyAction_New", menuName = "AnadaEterna/Combat/EnemyActionData")]
    public class EnemyActionData : ScriptableObject
    {
        [SerializeField] private string actionName;
        [SerializeField] private List<EffectEntry> effectEntries = new List<EffectEntry>();     
        [SerializeField] private IntentCategory intents = IntentCategory.Attack;
        public string ActionName => this.actionName;
        public IReadOnlyList<EffectEntry> EffectEntries => this.effectEntries;
        public IntentCategory Intent => this.intents;

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(this.actionName))
            {
                Debug.LogWarning($"Card '{name}' has an empty name key.", this);
            }
            else if (!TextTable.Contains(this.actionName))
            {
                Debug.LogWarning($"Card '{name}': key '{this.actionName}' was not found in the text table.", this);
            }
        }
    }
}
