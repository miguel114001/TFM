using AnadaEterna.Combat;
using AnadaEterna.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class EndTurnView : CombatView
    {
        private const string LabelKey = "ui.endturn.label";
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text label;
        private CombatController controller;

        public override void Bind(CombatController controller)
        {
            this.Unbind();
            this.controller = controller;
            this.label.text = TextTable.Get(LabelKey);
            this.button.onClick.AddListener(this.OnClicked);
            this.controller.PhaseChanged += this.OnPhaseChanged;
            this.Refresh();
        }

        public override void Unbind()
        {
            if (this.button != null)
            {
                this.button.onClick.RemoveListener(this.OnClicked);
            }
            if (this.controller != null)
            {
                this.controller.PhaseChanged -= this.OnPhaseChanged;
            }
            this.controller = null;
        }

        //The button only works during the player turn
        private void Refresh()
        {
            this.button.interactable = this.controller.Phase == CombatPhase.PlayerTurn;
        }

        //PhaseChanged passes the new phase, but Refresh reads it from the controller
        private void OnPhaseChanged(CombatPhase phase)
        {
            this.Refresh();
        }

        private void OnClicked()
        {
            if (this.controller == null || this.controller.Phase != CombatPhase.PlayerTurn)
            {
                return;
            }
            this.controller.BeginEnemyTurn();
        }
    }
}
