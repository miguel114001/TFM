using UnityEngine;
using AnadaEterna.Core;

namespace AnadaEterna.Cards
{
    public abstract class CardEffectData : ScriptableObject
    {
        public abstract string PlaceholderName { get; }
        public abstract void ApplyEffect(EffectContext context);

        public virtual int GetEffectiveAmount(int amount, ICharacter source, ICharacter target)
        {
            return amount;
        }

    }
}
