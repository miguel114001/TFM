using UnityEngine;
using System.Collections.Generic;

namespace AnadaEterna.Core
{
    public readonly struct EffectContext
    {
        public ICharacter Source { get; }
        public IReadOnlyList<ICharacter> Targets { get; }
        public int Damage { get; }

        public EffectContext(ICharacter source, IReadOnlyList<ICharacter> targets, int damage)
        {
            Source = source;
            Targets = targets;
            Damage = damage;
        }
    }
}

