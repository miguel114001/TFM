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
        [SerializeField] private StatusRowView statusRow;
        [SerializeField] private TooltipView tooltipView;
        private CombatCharacter character;

        public override void Bind(CombatController controller)
        {
            Unbind();
            this.character = controller.PlayerCharacter;

            this.nameText.text = TextTable.Get(controller.PlayerData.CharacterNameKey);
            Sprite sprite = controller.PlayerData.CharacterSprite;
            this.portraitImage.sprite = sprite;
            this.portraitImage.enabled = (sprite != null);

            this.character.HealthChanged += OnHealthChanged;
            this.character.ShieldChanged += OnShieldChanged;
            this.character.StatusChanged += OnStatusChanged;
            RefreshHealth();
            RefreshShield();
            RefreshStatus();
            this.statusRow.BindStatusTooltip(this.tooltipView, this.character);
        }

        public override void Unbind()
        {
            if (this.character == null)
            {
                return;
            }
            this.character.HealthChanged -= OnHealthChanged;
            this.character.ShieldChanged -= OnShieldChanged;
            this.character.StatusChanged -= OnStatusChanged;
            this.statusRow.UnbindStatusTooltip();
            this.character = null;
        }

        private void OnHealthChanged(CombatCharacter sender)
        {
            RefreshHealth();
        }

        private void OnStatusChanged(CombatCharacter sender)
        {
            RefreshStatus();
        }

        private void RefreshHealth()
        {
            this.healthBar.Show(this.character.CurrentHealth, this.character.MaxHealth);
        }

        private void RefreshStatus()
        {
            this.statusRow.ShowStatuses(StatusTextFormatter.FormatStatusEntries(this.character));
        }

        private void OnShieldChanged(CombatCharacter sender)
        {
            RefreshShield();
        }

        private void RefreshShield()
        {
            this.statusRow.ShowShield(this.character.Shield);
        }
    }
}
