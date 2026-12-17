using AnadaEterna.Cards;
using AnadaEterna.Combat;
using AnadaEterna.Core;
using UnityEngine;

namespace AnadaEterna.Run
{
    [CreateAssetMenu(fileName = "Relic_DeathKnell", menuName = "AnadaEterna/Run/Relics/Death knell")]
    public class DeathKnellRelicData : RelicData
    {
        [SerializeField] private StatusType status = StatusType.Weak;
        [SerializeField, Min(1)] private int turns = 1;

        public override bool OnCombatStart(RelicCombatContext context)
        {
           bool applied = false;
           foreach(CombatCharacter enemy in context.Enemies)
            {
                if (enemy.IsAlive)
                {
                    enemy.ApplyStatusEffect(this.status, this.turns);
                    applied = true;
                }
            }
            return applied;
        }
        public override string FormatDescription(string template)
        {
            return template.Replace("{" + this.status.ToString().ToLowerInvariant() + "}", this.turns.ToString());
        }
        protected override void OnValidate()
        {
            base.OnValidate();
            if(this.status == StatusType.None)
            {
                Debug.LogWarning($"Relic '{name}': status is None.", this);
            }
        }
    }
}
