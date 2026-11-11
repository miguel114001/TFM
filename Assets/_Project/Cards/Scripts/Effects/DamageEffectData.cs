using UnityEngine;
using AnadaEterna.Core;

namespace AnadaEterna.Cards
{
    [CreateAssetMenu(fileName = "Effect_Damage", menuName = "AnadaEterna/Cards/Effects/Damage")]
    public class DamageEffectData : CharacterEffectData
    {
        public override string PlaceholderName => "damage";

        protected override void ApplyEffectToTarget(EffectContext context, ICharacter target)
        {
            int damageAmount = this.GetEffectiveAmount(context.Amount, context.Source, target);
            target.TakeDamage(damageAmount);
        }
        public override int GetEffectiveAmount(int amount, ICharacter source, ICharacter target)
        {
            int finalValue = amount;
            if(source != null)
            {
                finalValue = source.ModifyOutgoingDamage(finalValue);
            }
            if(target != null)
            {
                finalValue = target.ModifyIncomingDamage(finalValue);
            }
            return finalValue;
        }

    }
}
