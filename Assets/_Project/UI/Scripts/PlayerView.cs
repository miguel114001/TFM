using AnadaEterna.Combat;
using AnadaEterna.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class PlayerView : CombatView
    {
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private Image portraitImage;
        [SerializeField] private HealthBarView healthBar;
        [SerializeField] private TooltipView tooltipView;
        private CombatCharacter character;

        public override void Bind(CombatController controller)
        {
            this.Unbind();
            this.character = controller.PlayerCharacter;

            this.nameText.text = TextTable.Get(controller.PlayerData.CharacterNameKey);
            Sprite sprite = controller.PlayerData.CharacterSprite;
            this.portraitImage.sprite = sprite;
            this.portraitImage.enabled = (sprite != null);

            this.character.HealthChanged += this.OnHealthChanged;
            this.character.ShieldChanged += this.OnShieldChanged;
            this.character.StatusChanged += this.OnStatusChanged;
            this.RefreshHealth();
            this.RefreshShield();
            this.RefreshStatus();
            this.healthBar.BindStatusTooltip(this.tooltipView, this.character);
        }

        public override void Unbind()
        {
            if (this.character == null)
            {
                return;
            }
            this.character.HealthChanged -= this.OnHealthChanged;
            this.character.ShieldChanged -= this.OnShieldChanged;
            this.character.StatusChanged -= this.OnStatusChanged;
            this.healthBar.UnbindStatusTooltip();
            this.character = null;
        }

        private void OnHealthChanged(CombatCharacter sender)
        {
            this.RefreshHealth();
        }

        private void OnStatusChanged(CombatCharacter sender)
        {
            this.RefreshStatus();
        }

        private void RefreshHealth()
        {
            this.healthBar.Show(this.character.CurrentHealth, this.character.MaxHealth);
        }

        private void RefreshStatus()
        {
            this.healthBar.ShowStatus(StatusTextFormatter.FormatStatusText(this.character));
        }

        private void OnShieldChanged(CombatCharacter sender)
        {
            this.RefreshShield();
        }

        private void RefreshShield()
        {
            this.healthBar.ShowShield(this.character.Shield);
        }
    }
}
