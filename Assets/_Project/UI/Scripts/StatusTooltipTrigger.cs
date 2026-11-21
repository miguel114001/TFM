using UnityEngine;
using AnadaEterna.Combat;
using UnityEngine.EventSystems;

namespace AnadaEterna.UI
{
    public class StatusTooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private TooltipView tooltip;
        private CombatCharacter character;
        private bool showing;

        public void Bind(TooltipView tooltip, CombatCharacter character)
        {
            this.tooltip = tooltip;
            this.character = character;
        }
        public void Unbind()
        {
            if(this.showing)
            {
                this.tooltip.Hide();
                this.showing = false;
            }
            this.character = null;
            this.tooltip = null;
        }
        public void OnPointerEnter(PointerEventData eventData)
        {
            if(this.tooltip != null && this.character != null)
            {
                string statusText = StatusTextFormatter.FormatStatusTooltip(this.character);
                if(!string.IsNullOrEmpty(statusText))
                {
                    this.tooltip.Show(statusText, eventData.position);
                    this.showing = true;
                }
            }
        }
        public void OnPointerExit(PointerEventData eventData)
        {
            if(this.showing)
            {
                this.tooltip.Hide();
                this.showing = false;
            }
        }

        private void OnDisable()
        {
            if(this.showing)
            {
                this.tooltip.Hide();
                this.showing = false;
            }
        }
    }
}
