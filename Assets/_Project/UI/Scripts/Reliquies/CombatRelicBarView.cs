using System.Collections.Generic;
using AnadaEterna.Combat;
using AnadaEterna.Run;
using UnityEngine;

namespace AnadaEterna.UI
{
    public class CombatRelicBarView : CombatView
    {
        [SerializeField] private RelicBarView relicView;
        private CombatController controller;
        public override void Bind(CombatController controller)
        {
            Unbind();
            if(this.relicView == null)
            {
                Debug.LogWarning("CombatRelicBarView: bar is not assigned.", this);
                return;
            }
            this.controller = controller;
            var relics = new List<RelicData>();
            foreach(ICombatRelic relic in controller.Relics)
            {
                if(relic is RelicData data)
                {
                    relics.Add(data);
                }
            }
            this.relicView.Show(relics);
            this.controller.RelicTriggered += OnRelicTriggered;
        }
        public override void Unbind()
        {
            if(this.controller != null)
            {
                this.controller.RelicTriggered -= OnRelicTriggered;
            }
            this.controller = null;
            if(this.relicView != null)
            {
                this.relicView.Clear();
            }
        }
        private void OnRelicTriggered(ICombatRelic relic)
        {
            if(relic is RelicData data)
            {
                this.relicView.Pulse(data);
            }
        }
    }
}
