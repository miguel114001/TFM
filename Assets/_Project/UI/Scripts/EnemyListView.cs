using System;
using System.Collections.Generic;
using AnadaEterna.Combat;
using UnityEngine;

namespace AnadaEterna.UI
{
    public class EnemyListView : CombatView
    {
        [SerializeField] private EnemyView enemyViewPrefab;
        [SerializeField] private Transform container;
        private List<EnemyView> enemyViewList = new List<EnemyView>();

        public event Action<CombatEnemy> EnemyClicked;

        public override void Bind(CombatController controller)
        {
            this.Unbind();
            if (this.enemyViewPrefab == null || this.container == null)
            {
                Debug.LogWarning("EnemyListView: enemyViewPrefab or container is not assigned.", this);
                return;
            }
            foreach (CombatEnemy enemy in controller.Enemies)
            {
                EnemyView view = Instantiate(this.enemyViewPrefab, this.container);
                this.enemyViewList.Add(view);
                view.Clicked += this.OnEnemyViewClicked;
                view.Bind(enemy);
            }
        }

        public override void Unbind()
        {
            foreach (EnemyView view in this.enemyViewList)
            {
                if (view == null)
                {
                    continue;
                }
                view.Clicked -= this.OnEnemyViewClicked;
                view.Unbind();
                Destroy(view.gameObject);
            }
            this.enemyViewList.Clear();
        }

        private void OnEnemyViewClicked(CombatEnemy enemy)
        {
            EnemyClicked?.Invoke(enemy);
        }

        public void SetActingEnemy(CombatEnemy enemy)
        {
            foreach (EnemyView view in this.enemyViewList)
            {
                if (view == null)
                {
                    continue;
                }
                view.SetActing(enemy != null && view.Enemy == enemy);
            }
        }

        public void SetTargeting(bool value)
        {
            foreach (EnemyView view in this.enemyViewList)
            {
                if (view == null)
                {
                    continue;
                }
                view.SetTargeting(value);
            }
        }
    }
}
