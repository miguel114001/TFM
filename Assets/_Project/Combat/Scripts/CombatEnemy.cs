using UnityEngine;
using System;

namespace AnadaEterna.Combat
{
    public class CombatEnemy
    {
        private readonly EnemyData data;
        private readonly CombatCharacter character;
        private EnemyActionData preparedAction = null;
        public EnemyData Data => this.data;
        public CombatCharacter Character => this.character;
        public EnemyActionData PreparedAction => this.preparedAction;
        public event Action<CombatEnemy> PreparedActionChanged;

        public CombatEnemy(EnemyData enemyData)
        {
            if(enemyData == null)
            {
                throw new ArgumentNullException(nameof(enemyData));
            }
            this.data = enemyData;
            this.character = new CombatCharacter(this.data.MaxHealth);
        }

        public void PrepareAction(EnemyActionData action)
        {
            if(action == null)
            {
                Debug.LogWarning("PrepareAction: action is null.", this.data);
                return;
            }
            if(action == this.preparedAction)
            {
                return;
            }
            this.preparedAction = action;
            PreparedActionChanged?.Invoke(this);
        }
        public void ClearPreparedAction()
        {
            if(this.preparedAction == null)
            {
                return;
            }
            this.preparedAction = null;
            PreparedActionChanged?.Invoke(this);
        }

        

    }
}
