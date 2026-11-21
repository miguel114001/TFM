using UnityEngine;
using AnadaEterna.Core;

namespace AnadaEterna.Cards
{
    [CreateAssetMenu(fileName = "Effect_Shield", menuName = "AnadaEterna/Cards/Effects/Shield")]
    public class ShieldEffectData : CharacterEffectData
    {
        public override string PlaceholderName => "shield";
        protected override void ApplyEffectToTarget(EffectContext context, ICharacter target)
        {
            target.GainShield(context.Amount);
        }
    }
}
