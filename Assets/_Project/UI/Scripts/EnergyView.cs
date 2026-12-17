using AnadaEterna.Combat;
using AnadaEterna.Core;
using TMPro;
using UnityEngine;

namespace AnadaEterna.UI
{
    public class EnergyView : CombatView
    {
        [SerializeField] private TMP_Text energyText;
        [SerializeField] private TMP_Text label;
        private CombatController controller;

        public override void Bind(CombatController controller)
        {
            Unbind();
            this.controller = controller;
            this.controller.EnergyChanged += Refresh;
            this.label.text = TextTable.Get("ui.energy.label");
            Refresh();
        }

        public override void Unbind()
        {
            if (this.controller == null)
            {
                return;
            }
            this.controller.EnergyChanged -= Refresh;
            this.controller = null;
        }

        private void Refresh()
        {
            this.energyText.text = $"{this.controller.CurrentEnergy}/{this.controller.MaxEnergy}";
        }
    }
}
