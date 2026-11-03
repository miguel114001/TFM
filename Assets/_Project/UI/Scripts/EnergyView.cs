using AnadaEterna.Combat;
using TMPro;
using UnityEngine;

namespace AnadaEterna.UI
{
    public class EnergyView : CombatView
    {
        [SerializeField] private TMP_Text energyText;
        private CombatController controller;

        public override void Bind(CombatController controller)
        {
            this.Unbind();
            this.controller = controller;
            this.controller.EnergyChanged += this.Refresh;
            this.Refresh();
        }

        public override void Unbind()
        {
            if (this.controller == null)
            {
                return;
            }
            this.controller.EnergyChanged -= this.Refresh;
            this.controller = null;
        }

        private void Refresh()
        {
            this.energyText.text = $"{this.controller.CurrentEnergy}/{this.controller.MaxEnergy}";
        }
    }
}
