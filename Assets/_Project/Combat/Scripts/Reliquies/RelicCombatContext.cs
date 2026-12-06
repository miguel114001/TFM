using System;
using System.Collections.Generic;

namespace AnadaEterna.Combat
{
    public sealed class RelicCombatContext
    {
        public CombatCharacter Player { get; }
        public IReadOnlyList<CombatCharacter> Enemies { get; }
        public RelicCombatContext(CombatCharacter player, IReadOnlyList<CombatCharacter> enemies)
        {
           Player = player ?? throw new ArgumentNullException(nameof(player));
           Enemies = enemies ?? throw new ArgumentNullException(nameof(enemies));
        }

    }
}
