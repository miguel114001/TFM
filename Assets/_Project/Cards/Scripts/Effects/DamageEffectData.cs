using UnityEngine;
using AnadaEterna.Core;

namespace AnadaEterna.Cards
{
    [CreateAssetMenu(fileName = "Effect_Damage", menuName = "AnadaEterna/Cards/Effects/Damage")]
    public class DamageEffectData : CardEffectData
    {
        public override string PlaceholderName => "damage";

        public override void ApplyEffect(EffectContext context)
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
                target.TakeDamage(context.Damage);
            }
        }
    }
}
