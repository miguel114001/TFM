using System;
using AnadaEterna.Combat;
using AnadaEterna.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class EnemyView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        private enum HighlightState
        {
            None,
            Targetable,
            Hovered,
            Acting
        }

        [SerializeField] private TMP_Text nameText;
        [SerializeField] private Image portraitImage;
        [SerializeField] private HealthBarView healthBar;
        [SerializeField] private IntentView intentView;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField, Range(0, 1)] private float deadAlpha = 0.35f;
        [SerializeField] private Outline frame;
        [SerializeField] private Color targetableColor = new Color(1f, 1f, 1f, 0.5f);
        [SerializeField] private Color hoveredColor = new Color(1f, 0.92f, 0.2f, 1f);
        [SerializeField] private Color actingColor = new Color(1f, 0.3f, 0.2f, 1f);
        private CombatEnemy enemy;
        private bool hovered;
        private bool targeting;
        private bool acting;

        public event Action<CombatEnemy> Clicked;
        public event Action<CombatEnemy, bool> HoverChanged;

        public CombatEnemy Enemy => this.enemy;

        public void Bind(CombatEnemy cEnemy, TooltipView tooltip)
        {
            if(cEnemy == null)
            {
                throw new ArgumentNullException(nameof(cEnemy));
            }
            Unbind();
            this.enemy = cEnemy;

            this.nameText.text = TextTable.Get(this.enemy.Data.EnemyNameKey);
            Sprite sprite = this.enemy.Data.EnemySprite;
            this.portraitImage.sprite = sprite;
            this.portraitImage.enabled = (sprite != null);

            this.enemy.Character.HealthChanged += this.OnHealthChanged;
            this.enemy.Character.ShieldChanged += this.OnShieldChanged;
            this.enemy.Character.Died += this.OnDied;
            this.enemy.PreparedActionChanged += this.OnPreparedActionChanged;
            this.enemy.Character.StatusChanged += this.OnStatusChanged;

            this.RefreshHealth();
            this.RefreshShield();
            this.RefreshStatus();
            this.RefreshAlive();
            this.RefreshIntent();
            this.RefreshHighlight();
            this.healthBar.BindStatusTooltip(tooltip, this.enemy.Character);
        }

        public void Unbind()
        {
            if(this.enemy == null)
            {
                return;
            }
            this.enemy.Character.HealthChanged -= this.OnHealthChanged;
            this.enemy.Character.ShieldChanged -= this.OnShieldChanged;
            this.enemy.Character.Died -= this.OnDied;
            this.enemy.PreparedActionChanged -= this.OnPreparedActionChanged;
            this.enemy.Character.StatusChanged -= this.OnStatusChanged;
            this.healthBar.UnbindStatusTooltip();
            this.enemy = null;
            //The flags are reset here
            this.hovered = false;
            this.targeting = false;
            this.acting = false;
            this.RefreshHighlight();
        }

        public void SetTargeting(bool value)
        {
            this.targeting = value;
            this.RefreshHighlight();
        }

        public void SetActing(bool value)
        {
            this.acting = value;
            this.RefreshHighlight();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            this.hovered = true;
            this.RefreshHighlight();
            if(this.enemy != null)
            {
                this.HoverChanged?.Invoke(this.enemy, true);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            this.hovered = false;
            if(this.enemy != null)
            {
                this.HoverChanged?.Invoke(this.enemy, false);
            }
            this.RefreshHighlight();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || this.enemy == null)
            {
                return;
            }
            Clicked?.Invoke(this.enemy);
        }

        private void OnHealthChanged(CombatCharacter sender)
        {
            this.RefreshHealth();
        }

        private void OnDied(CombatCharacter sender)
        {
            this.RefreshAlive();
            this.RefreshIntent();
            this.RefreshStatus();
            this.RefreshHighlight();
        }

        private void OnPreparedActionChanged(CombatEnemy sender)
        {
            this.RefreshIntent();
        }

        private void OnStatusChanged(CombatCharacter sender)
        {
            this.RefreshStatus();
        }

        private void RefreshHealth()
        {
            CombatCharacter character = this.enemy.Character;
            this.healthBar.Show(character.CurrentHealth, character.MaxHealth);
        }

        private void RefreshAlive()
        {
            bool isAlive = this.enemy.Character.IsAlive;
            this.canvasGroup.alpha = isAlive ? 1f : this.deadAlpha;
            this.canvasGroup.blocksRaycasts = isAlive;
        }

        private void RefreshIntent()
        {
            if (this.enemy.Character.IsAlive)
            {
                this.intentView.Show(this.enemy.PreparedAction);
            }
            else
            {
                this.intentView.Show(null);
            }
        }

        private void RefreshHighlight()
        {
            if (this.frame == null)
            {
                return;
            }
            HighlightState state;
            if (this.acting)
            {
                state = HighlightState.Acting;
            }
            else if (this.enemy == null || !this.enemy.Character.IsAlive || !this.targeting)
            {
                state = HighlightState.None;
            }
            else if (this.hovered)
            {
                state = HighlightState.Hovered;
            }
            else
            {
                state = HighlightState.Targetable;
            }

            this.frame.enabled = state != HighlightState.None;
            switch (state)
            {
                case HighlightState.Targetable:
                    this.frame.effectColor = this.targetableColor;
                    break;
                case HighlightState.Hovered:
                    this.frame.effectColor = this.hoveredColor;
                    break;
                case HighlightState.Acting:
                    this.frame.effectColor = this.actingColor;
                    break;
            }
        }

        private void RefreshStatus()
        {
            this.healthBar.ShowStatus(StatusTextFormatter.FormatStatusText(this.enemy.Character));
        }

        private void OnDisable()
        {
            this.Unbind();
        }

        private void OnShieldChanged(CombatCharacter sender)
        {
            this.RefreshShield();
        }
        private void RefreshShield()
        {
            this.healthBar.ShowShield(this.enemy.Character.Shield);
        }

    }
}
