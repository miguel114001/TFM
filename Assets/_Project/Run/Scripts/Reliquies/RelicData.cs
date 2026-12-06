using UnityEngine;
using AnadaEterna.Combat;
using AnadaEterna.Cards;
using AnadaEterna.Core;

namespace AnadaEterna.Run
{
    public abstract class RelicData : ScriptableObject, ICombatRelic
    {
        [SerializeField] private string nameKey;
        [SerializeField] private string descriptionKey;
        [SerializeField] private Sprite icon;
        public string NameKey => this.nameKey;
        public string DescriptionKey => this.descriptionKey;
        public Sprite Icon => this.icon;

        public virtual void OnAcquire(RunState runState)
        {
            
        }
        public virtual bool OnCombatStart(RelicCombatContext context)
        {
            return false;
        }
        public virtual bool OnCardPlayed(RelicCombatContext context, CardInstance card)
        {
            return false;
        }
        public virtual string FormatDescription(string template)
        {
            return template;
        }
        protected virtual void OnValidate()
        {
            ValidateKey(this.nameKey, "name key");
            ValidateKey(this.descriptionKey, "description key");
        }
        private void ValidateKey(string key, string label)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                Debug.LogWarning($"Relic '{name}': {label} is empty.", this);
            }
            else if (!TextTable.Contains(key))
            {
                Debug.LogWarning($"Relic '{name}': {label} '{key}' was not found in the text table.", this);
            }
        }
    }
}
