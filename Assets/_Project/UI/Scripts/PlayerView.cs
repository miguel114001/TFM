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
            this.RefreshHealth();
        }

        public override void Unbind()
        {
            if (this.character == null)
            {
                return;
            }
            this.character.HealthChanged -= this.OnHealthChanged;
            this.character = null;
        }

        private void OnHealthChanged(CombatCharacter sender)
        {
            this.RefreshHealth();
        }

        private void RefreshHealth()
        {
            this.healthBar.Show(this.character.CurrentHealth, this.character.MaxHealth);
        }
    }
}
