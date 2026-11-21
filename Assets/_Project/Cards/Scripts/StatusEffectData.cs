using UnityEngine;
using AnadaEterna.Core;

namespace AnadaEterna.Cards
{
    [CreateAssetMenu(fileName = "Effect_Status", menuName = "AnadaEterna/Cards/Effects/Status")]
    public class StatusEffectData : CharacterEffectData
    {
        [SerializeField] private StatusType status = StatusType.None;
        public StatusType Status => this.status;
        public override string PlaceholderName => 
            this.status == StatusType.None ? string.Empty : this.status.ToString().ToLowerInvariant();

        protected override void ApplyEffectToTarget(EffectContext context, ICharacter target)
        {
            target.ApplyStatusEffect(this.status, context.Amount);
        }

        private void OnValidate()
        {
            if (this.status == StatusType.None)
            {
                Debug.LogWarning($"StatusEffectData '{name}' has no status type set. It will not apply any effect.", this);
            }
        }

    }
}
