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
        [SerializeField] private TooltipView tooltipView;
        private List<EnemyView> enemyViewList = new List<EnemyView>();
        private CombatEnemy hoveredEnemy;
        public CombatEnemy HoveredEnemy => this.hoveredEnemy;

        public event Action<CombatEnemy> HoveredEnemyChanged;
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
                view.HoverChanged += this.OnEnemyViewHoverChanged;
                view.Bind(enemy,controller.PlayerCharacter, this.tooltipView);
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
                view.HoverChanged -= this.OnEnemyViewHoverChanged;
                view.Unbind();
                Destroy(view.gameObject);
            }
            this.hoveredEnemy = null;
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
        private void OnEnemyViewHoverChanged(CombatEnemy enemy, bool hovered)
        {
            if (hovered)
            {
                this.hoveredEnemy = enemy;
            }
            else if (this.hoveredEnemy == enemy)
            {
                this.hoveredEnemy = null;
            }
            else
            {
                return;
            }
            HoveredEnemyChanged?.Invoke(this.hoveredEnemy);
        }
    }
}
