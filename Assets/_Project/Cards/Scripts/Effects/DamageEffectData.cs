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
            target.TakeDamage(context.Amount);
        }
    }
}
