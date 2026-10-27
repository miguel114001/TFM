using System;
using UnityEngine;
using System.Collections.Generic;

namespace AnadaEterna.Combat
{
    public sealed class CycleEnemyActionSource : IEnemyActionSource
    {
        public EnemyActionData ChooseAction(EnemyActionContext context)
        {
            if(context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }
            IReadOnlyList<EnemyActionData> enemyActions = context.Enemy.Data.Actions;
            if(enemyActions.Count <= 0)
            {
                Debug.LogWarning("CycleEnemyActionSource : Enemy actions empty", context.Enemy.Data);
                return null;
            }
            int actionIndex = (context.TurnNumber - 1) % enemyActions.Count;
            if(enemyActions[actionIndex] == null)
            {
                Debug.LogWarning("CycleEnemyActionSource : Action index is null", context.Enemy.Data);
                return null;
            }
            return enemyActions[actionIndex];
        }
    }
}
