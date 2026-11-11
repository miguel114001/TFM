using UnityEngine;
using System.Collections.Generic;
using AnadaEterna.Cards;
using AnadaEterna.Core;

namespace AnadaEterna.Combat
{
    [CreateAssetMenu(fileName = "EnemyAction_New", menuName = "AnadaEterna/Combat/EnemyActionData")]
    public class EnemyActionData : ScriptableObject
    {
        // Intent categories validated against the effects; Buff is not checked yet
        private const IntentCategory CheckedIntents = IntentCategory.Attack | IntentCategory.Defend | IntentCategory.Heal | IntentCategory.Hex;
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
                Debug.LogWarning($"Enemy action '{name}' has an empty name key.", this);
            }
            else if (!TextTable.Contains(this.actionName))
            {
                Debug.LogWarning($"Enemy action '{name}': key '{this.actionName}' was not found in the text table.", this);
            }
            if(this.EffectEntries.Count == 0)
            {
                Debug.LogWarning($"Enemy action '{name}': has no effect entries.", this);
                return;
            }
            for (int i = 0; i < this.effectEntries.Count; i++)
            {
                if (this.effectEntries[i].Effect == null)
                {
                    Debug.LogWarning($"Enemy action '{name}': entry {i} has no effect assigned.", this);
                    continue;
                }
                if (this.effectEntries[i].Target == EffectTarget.None)
                {
                    Debug.LogWarning($"Enemy action '{name}': entry {i} has target None and will be skipped.", this);
                }
            }

            IntentCategory expected = GetExpectedIntent();
            IntentCategory missing = expected & ~this.intents;
            if(missing != IntentCategory.None)
            {
                Debug.LogWarning($"Enemy action '{name}': effects imply {missing} but the intent does not include it.", this);
            }
            IntentCategory extra = this.intents & CheckedIntents & ~expected;
            if(extra != IntentCategory.None)
            {
                Debug.LogWarning($"Enemy action '{name}': intent {extra} has no matching effect.", this);
            }
        }

        private IntentCategory GetExpectedIntent()
        {
            IntentCategory expected = IntentCategory.None;
            foreach(EffectEntry entry in this.effectEntries)
            {
                if(entry.Effect == null)
                {
                    continue;
                }
                if(entry.Effect is DamageEffectData)
                {
                    expected |= IntentCategory.Attack;
                }
                else if(entry.Effect is ShieldEffectData)
                {
                    expected |= IntentCategory.Defend;
                }
                else if(entry.Effect is HealEffectData)
                {
                    expected |= IntentCategory.Heal;
                }
                else if(entry.Effect is StatusEffectData && IsOpponentTarget(entry.Target))
                {
                    expected |= IntentCategory.Hex;
                }
            }
            return expected;
        }

        private static bool IsOpponentTarget(EffectTarget target)
        {
            return target == EffectTarget.SelectedEnemy || target == EffectTarget.AllEnemies || target == EffectTarget.RandomEnemy;
        }
    }
}
