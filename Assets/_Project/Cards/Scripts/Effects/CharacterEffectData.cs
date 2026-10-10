using UnityEngine;
using AnadaEterna.Core;

namespace AnadaEterna.Cards
{
    public abstract class CharacterEffectData : CardEffectData
    {
        public sealed override void ApplyEffect(EffectContext context)
        {
            if(context.Targets == null || context.Targets.Count == 0)
            {
                Debug.LogWarning($"Effect '{name}' has no targets. Nothing was applied.", this);
                return;
            }

            foreach (ICharacter target in context.Targets)
            {
                if (target == null)
                {
                    Debug.LogWarning($"Effect '{name}' skipped a null target.", this);
                    continue;
                }
                ApplyEffectToTarget(context, target);
            }
        }

        protected abstract void ApplyEffectToTarget(EffectContext context, ICharacter target);
    }
}
