using System.Collections;
using AnadaEterna.Combat;
using UnityEngine;

namespace AnadaEterna.UI
{
    public class EnemyTurnView : CombatView
    {
        [SerializeField] private EnemyListView enemyListView;
        [SerializeField, Min(0f)] private float startPauseSeconds = 0.5f;
        //Time the enemy stays marked before it acts
        [SerializeField, Min(0f)] private float leadSeconds = 0.6f;
        //Time after the action, before the mark is removed
        [SerializeField, Min(0f)] private float trailSeconds = 0.6f;
        //Pause before the turn is closed, when no enemy is left to act
        [SerializeField, Min(0f)] private float endPauseSeconds = 0.4f;
        private CombatController controller;
        private Coroutine turnCoroutine;

        private bool IsEnemyTurn => this.controller != null && this.controller.Phase == CombatPhase.EnemyTurn;

        public override void Bind(CombatController controller)
        {
            this.Unbind();
            if (this.enemyListView == null)
            {
                Debug.LogWarning("EnemyTurnView: enemyListView is not assigned.", this);
                return;
            }
            if (!this.isActiveAndEnabled)
            {
                Debug.LogWarning("EnemyTurnView: the object is not active, so it cannot run the enemy turn.", this);
                return;
            }
            this.controller = controller;
            this.controller.PhaseChanged += this.OnPhaseChanged;
            if (this.IsEnemyTurn)
            {
                this.StartTurn();
            }
        }

        public override void Unbind()
        {
            if (this.turnCoroutine != null)
            {
                this.StopCoroutine(this.turnCoroutine);
                this.turnCoroutine = null;
            }
            if (this.enemyListView != null)
            {
                this.enemyListView.SetActingEnemy(null);
            }
            if (this.controller != null)
            {
                this.controller.PhaseChanged -= this.OnPhaseChanged;
                this.controller = null;
            }
        }

        private void OnPhaseChanged(CombatPhase phase)
        {
            if (phase == CombatPhase.EnemyTurn)
            {
                this.StartTurn();
            }
        }

        //Only one coroutine runs at a time
        private void StartTurn()
        {
            if (this.turnCoroutine != null)
            {
                return;
            }
            this.turnCoroutine = this.StartCoroutine(this.RunEnemyTurn());
        }

        private IEnumerator RunEnemyTurn()
        {
            //The first statement is a wait, so nothing touches the model inside the PhaseChanged handler
            //and the coroutine reference is stored before the coroutine can finish.
            //WaitForSeconds always waits at least one frame, even with 0 seconds.
            yield return new WaitForSeconds(this.startPauseSeconds);
            while (this.IsEnemyTurn)
            {
                CombatEnemy enemy = this.controller.NextEnemyToAct;
                if (enemy == null)
                {
                    //Nobody is left to act: this step closes the turn
                    yield return new WaitForSeconds(this.endPauseSeconds);
                    if (this.IsEnemyTurn)
                    {
                        this.controller.AdvanceEnemyTurn();
                    }
                    continue;
                }

                this.enemyListView.SetActingEnemy(enemy);
                yield return new WaitForSeconds(this.leadSeconds);
                if (this.IsEnemyTurn)
                {
                    this.controller.AdvanceEnemyTurn();
                }
                //If the action ended the combat, there is no trailing pause
                if (this.IsEnemyTurn)
                {
                    yield return new WaitForSeconds(this.trailSeconds);
                }
                this.enemyListView.SetActingEnemy(null);
            }
            this.enemyListView.SetActingEnemy(null);
            this.turnCoroutine = null;
        }
    }
}
