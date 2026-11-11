using UnityEngine;
using TMPro;
using AnadaEterna.Core;
using UnityEngine.UI;
using AnadaEterna.Combat;

namespace AnadaEterna.UI
{
    public class HealthBarView : MonoBehaviour
    {
        private const string ShieldLabelKey = "ui.shield.label";
        [SerializeField] private Image fillImage;
        [SerializeField] private TMP_Text valueText;
        [SerializeField] private TMP_Text shieldText;
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private StatusTooltipTrigger statusTooltip;


        public void Show(int current, int max)
        {
            float fraction = 0f;
            if(max > 0)
            {
                fraction = (float)current / max;
            }
            this.fillImage.fillAmount = Mathf.Clamp01(fraction);
            this.valueText.text = $"{current}/{max}";
        }

        public void ShowShield(int shieldAmount)
        {
            if (shieldAmount > 0)
            {
                this.shieldText.gameObject.SetActive(true);
                string shieldLabel = TextTable.Get(ShieldLabelKey);
                this.shieldText.text = $"{shieldLabel}: {shieldAmount}";
            }
            else
            {
                this.shieldText.gameObject.SetActive(false);
            }
        }

        public void ShowStatus(string status)
        {
            if (!string.IsNullOrEmpty(status))
            {
                this.statusText.gameObject.SetActive(true);
                this.statusText.text = status;
            }
            else
            {
                this.statusText.gameObject.SetActive(false);
            }
        }

        public void BindStatusTooltip(TooltipView tooltip, CombatCharacter character)
        {
            if(this.statusTooltip != null)
            {
                this.statusTooltip.Bind(tooltip, character);
            }
        }
        public void UnbindStatusTooltip()
        {
            if(this.statusTooltip != null)
            {
                this.statusTooltip.Unbind();
            }
        }

    }
}
