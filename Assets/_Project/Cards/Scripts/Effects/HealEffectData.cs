using UnityEngine;
using AnadaEterna.Core;

namespace AnadaEterna.Cards
{
    [CreateAssetMenu(fileName = "Effect_Heal", menuName = "AnadaEterna/Cards/Effects/Heal")]
    public class HealEffectData : CharacterEffectData
    {
        public override string PlaceholderName => "heal";

        protected override void ApplyEffectToTarget(EffectContext context, ICharacter target)
        {
            target.Heal(context.Amount);
        }
    }
}
