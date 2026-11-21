using System.Collections.Generic;

namespace AnadaEterna.Core
{
    public readonly struct EffectContext
    {
        private readonly ICharacter source;
        private readonly IReadOnlyList<ICharacter> targets;
        private readonly int amount;

        public ICharacter Source => this.source;
        public IReadOnlyList<ICharacter> Targets => this.targets;
        public int Amount => this.amount;

        public EffectContext(ICharacter source, IReadOnlyList<ICharacter> targets, int amount)
        {
            this.source = source;
            this.targets = targets;
            this.amount = amount;
        }
    }
}

