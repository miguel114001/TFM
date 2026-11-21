using AnadaEterna.Core;
using UnityEngine;

namespace AnadaEterna.Cards
{
    [CreateAssetMenu(fileName = "Effect_LoseHealth", menuName = "AnadaEterna/Cards/Effects/LoseHealth")]
    public class LoseHealthEffectData : CharacterEffectData
    {
        public override string PlaceholderName => "losehealth";
        protected override void ApplyEffectToTarget(EffectContext context, ICharacter target)
        {
            target.LoseHealth(context.Amount);
        }
    }
}
