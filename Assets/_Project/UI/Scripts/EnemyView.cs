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
        [SerializeField] private StatusRowView statusRow;
        [SerializeField] private IntentView intentView;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField, Range(0, 1)] private float deadAlpha = 0.35f;
        [SerializeField] private Outline frame;
        [SerializeField] private Color targetableColor = new Color(1f, 1f, 1f, 0.5f);
        [SerializeField] private Color hoveredColor = new Color(1f, 0.92f, 0.2f, 1f);
        [SerializeField] private Color actingColor = new Color(1f, 0.3f, 0.2f, 1f);
        private CombatEnemy enemy;
        private CombatCharacter opponent;
        private bool hovered;
        private bool targeting;
        private bool acting;

        public event Action<CombatEnemy> Clicked;
        public event Action<CombatEnemy, bool> HoverChanged;

        public CombatEnemy Enemy => this.enemy;

        public void Bind(CombatEnemy cEnemy, CombatCharacter opponent, TooltipView tooltip)
        {
            if(cEnemy == null)
            {
                throw new ArgumentNullException(nameof(cEnemy));
            }
            if(opponent == null)
            {
                throw new ArgumentNullException(nameof(opponent));
            }
            Unbind();
            this.enemy = cEnemy;
            this.opponent = opponent;

            this.nameText.text = TextTable.Get(this.enemy.Data.EnemyNameKey);
            Sprite sprite = this.enemy.Data.EnemySprite;
            this.portraitImage.sprite = sprite;
            this.portraitImage.enabled = (sprite != null);

            this.enemy.Character.HealthChanged += OnHealthChanged;
            this.enemy.Character.ShieldChanged += OnShieldChanged;
            this.enemy.Character.Died += OnDied;
            this.enemy.PreparedActionChanged += OnPreparedActionChanged;
            this.enemy.Character.StatusChanged += OnStatusChanged;
            this.opponent.StatusChanged += OnOpponentStatusChanged;

            RefreshHealth();
            RefreshShield();
            RefreshStatus();
            RefreshAlive();
            RefreshIntent();
            RefreshHighlight();
            this.statusRow.BindStatusTooltip(tooltip, this.enemy.Character);
        }

        public void Unbind()
        {
            if(this.enemy == null)
            {
                return;
            }
            this.enemy.Character.HealthChanged -= OnHealthChanged;
            this.enemy.Character.ShieldChanged -= OnShieldChanged;
            this.enemy.Character.Died -= OnDied;
            this.enemy.PreparedActionChanged -= OnPreparedActionChanged;
            this.enemy.Character.StatusChanged -= OnStatusChanged;
            if (this.opponent != null)
            {
                this.opponent.StatusChanged -= OnOpponentStatusChanged;
                this.opponent = null;
            }
            this.statusRow.UnbindStatusTooltip();
            this.enemy = null;
            //The flags are reset here
            this.hovered = false;
            this.targeting = false;
            this.acting = false;
            RefreshHighlight();
        }

        public void SetTargeting(bool value)
        {
            this.targeting = value;
            RefreshHighlight();
        }

        public void SetActing(bool value)
        {
            this.acting = value;
            RefreshHighlight();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            this.hovered = true;
            RefreshHighlight();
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
            RefreshHighlight();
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
            RefreshHealth();
        }

        private void OnDied(CombatCharacter sender)
        {
            RefreshAlive();
            RefreshIntent();
            RefreshStatus();
            RefreshHighlight();
        }

        private void OnPreparedActionChanged(CombatEnemy sender)
        {
            RefreshIntent();
        }

        private void OnStatusChanged(CombatCharacter sender)
        {
            RefreshStatus();
            RefreshIntent();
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
            EnemyActionData action = this.enemy.Character.IsAlive ? this.enemy.PreparedAction : null;
            IntentPreview preview = action != null
                ? IntentPreview.Build(action, this.enemy.Character, this.opponent)
                : null;
            this.intentView.Show(action, preview);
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
            this.statusRow.ShowStatuses(StatusTextFormatter.FormatStatusEntries(this.enemy.Character));
        }

        private void OnDisable()
        {
            Unbind();
        }

        private void OnShieldChanged(CombatCharacter sender)
        {
            RefreshShield();
        }
        private void RefreshShield()
        {
            this.statusRow.ShowShield(this.enemy.Character.Shield);
        }
        private void OnOpponentStatusChanged(CombatCharacter sender)
        {
            RefreshIntent();
        }

    }
}
