using AnadaEterna.Combat;
using AnadaEterna.Core;
using TMPro;
using UnityEngine;

namespace AnadaEterna.UI
{
    public class TurnIndicatorView : CombatView
    {
        private const string PlayerTurnKey = "ui.turn.player";
        private const string EnemyTurnKey = "ui.turn.enemy";
        [SerializeField] private TMP_Text turnText;
        private CombatController controller;

        public override void Bind(CombatController controller)
        {
            this.Unbind();
            this.controller = controller;
            this.controller.PhaseChanged += this.OnPhaseChanged;
            this.Refresh();
        }

        public override void Unbind()
        {
            if (this.controller == null)
            {
                return;
            }
            this.controller.PhaseChanged -= this.OnPhaseChanged;
            this.controller = null;
        }

        private void OnPhaseChanged(CombatPhase phase)
        {
            this.Refresh();
        }

        private void Refresh()
        {
            switch (this.controller.Phase)
            {
                case CombatPhase.PlayerTurn:
                    this.turnText.text = TextTable.Get(PlayerTurnKey);
                    break;
                case CombatPhase.EnemyTurn:
                    this.turnText.text = TextTable.Get(EnemyTurnKey);
                    break;
                default:
                    this.turnText.text = string.Empty;
                    break;
            }
        }
    }
}
