using System.Collections.Generic;

namespace AnadaEterna.Core
{
    public readonly struct EffectContext
    {
        public ICharacter Source { get; }
        public IReadOnlyList<ICharacter> Targets { get; }
        public int Amount { get; }

        public EffectContext(ICharacter source, IReadOnlyList<ICharacter> targets, int amount)
        {
            Source = source;
            Targets = targets;
            Amount = amount;
        }
    }
}

