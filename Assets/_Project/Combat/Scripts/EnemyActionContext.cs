using System;
using System.Collections.Generic;

namespace AnadaEterna.Combat
{
    public sealed class EnemyActionContext
    {
        private readonly CombatEnemy enemy;
        private readonly CombatCharacter player;
        private readonly IReadOnlyList<CombatEnemy> enemies;
        private readonly int turnNumber;

        public CombatEnemy Enemy => this.enemy;
        public CombatCharacter Player => this.player;
        /// <summary>
        /// All enemies in the combat, including the one choosing and the dead ones. The source filters.
        /// </summary>
        public IReadOnlyList<CombatEnemy> Enemies => this.enemies;
        /// <summary>
        /// Number of the current player turn (1 on the first one).
        /// </summary>
        public int TurnNumber => this.turnNumber;

        public EnemyActionContext(CombatEnemy enemy, CombatCharacter player, IReadOnlyList<CombatEnemy> enemies, int turnNumber)
        {
            if(enemy == null)
            {
                throw new ArgumentNullException(nameof(enemy));
            }
            if(player == null)
            {
                throw new ArgumentNullException(nameof(player));
            }
            if(enemies == null)
            {
                throw new ArgumentNullException(nameof(enemies));
            }
            if(turnNumber < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(turnNumber));
            }

            this.enemy = enemy;
            this.player = player;
            this.enemies = enemies;
            this.turnNumber = turnNumber;
        }
    }
}
