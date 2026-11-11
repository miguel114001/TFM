using AnadaEterna.Cards;
using AnadaEterna.Combat;
using AnadaEterna.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AnadaEterna.UI
{
    public class CardPlayInput : CombatView
    {
        private const string SelectTargetKey = "ui.play.selecttarget.text";
        private const string NotEnoughEnergyKey = "ui.play.notenoughenergy.text";
        private const string NotPlayerTurnKey = "ui.play.notplayerturn.text";
        private const string CardNotInHandKey = "ui.play.cardnotinhand.text";
        private const string SelectionRequiredKey = "ui.play.selectionrequired.text";
        private const string InvalidTargetKey = "ui.play.invalidtarget.text";
        private const string CombatEndedKey = "ui.play.combatended.text";
        [SerializeField] private HandView handView;
        [SerializeField] private EnemyListView enemyListView;
        [SerializeField] private PlayMessageView messageView;
        [SerializeField, Min(0.1f)] private float rejectionSeconds = 1.5f;
        private CombatController controller;
        //The card waiting for the player to choose an enemy, or null
        private CardInstance selectedCard;

        //Only the rejections have a text. Played returns the empty key and shows nothing.
        private static string GetRejectionKey(PlayCardResult result)
        {
            switch (result)
            {
                case PlayCardResult.NotPlayerTurn:
                    return NotPlayerTurnKey;
                case PlayCardResult.CardNotInHand:
                    return CardNotInHandKey;
                case PlayCardResult.NotEnoughEnergy:
                    return NotEnoughEnergyKey;
                case PlayCardResult.SelectionRequired:
                    return SelectionRequiredKey;
                case PlayCardResult.InvalidTarget:
                    return InvalidTargetKey;
                case PlayCardResult.CombatEnded:
                    return CombatEndedKey;
                default:
                    return string.Empty;
            }
        }

        public override void Bind(CombatController controller)
        {
            this.Unbind();
            if (this.handView == null || this.enemyListView == null || this.messageView == null)
            {
                Debug.LogWarning("CardPlayInput: handView, enemyListView or messageView is not assigned.", this);
                return;
            }
            this.controller = controller;
            this.handView.CardClicked += this.OnCardClicked;
            this.enemyListView.EnemyClicked += this.OnEnemyClicked;
            this.enemyListView.HoveredEnemyChanged += this.OnHoveredEnemyChanged;
            this.controller.CombatDeck.PilesChanged += this.OnPilesChanged;
            this.controller.CombatEnded += this.OnCombatEnded;
        }

        public override void Unbind()
        {
            if (this.handView != null)
            {
                this.handView.CardClicked -= this.OnCardClicked;
            }
            if (this.enemyListView != null)
            {
                this.enemyListView.EnemyClicked -= this.OnEnemyClicked;
                this.enemyListView.HoveredEnemyChanged -= this.OnHoveredEnemyChanged;
                this.enemyListView.SetTargeting(false);
            }
            if (this.controller != null)
            {
                this.controller.CombatDeck.PilesChanged -= this.OnPilesChanged;
                this.controller.CombatEnded -= this.OnCombatEnded;
            }
            this.selectedCard = null;
            if (this.messageView != null)
            {
                this.messageView.Clear();
            }
            this.controller = null;
        }

        private void Update()
        {
            if (this.selectedCard == null)
            {
                return;
            }
            //Right click anywhere cancels the selection. Mouse.current is null if there is no mouse.
            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.wasPressedThisFrame)
            {
                this.ClearSelection();
            }
        }

        private void OnCardClicked(CardInstance card)
        {
            if (this.controller == null)
            {
                return;
            }
            //Clicking the selected card again deselects it
            if (card == this.selectedCard)
            {
                this.ClearSelection();
                return;
            }
            //Clicking another card changes the selection
            this.ClearSelection();
            //TryPlayCard checks everything before changing anything, so a card that cannot be paid
            //is rejected right away, without asking for a target.
            PlayCardResult result = this.controller.TryPlayCard(card, null);
            this.HandleResult(card, result);
        }

        private void OnEnemyClicked(CombatEnemy enemy)
        {
            if (this.controller == null || this.selectedCard == null)
            {
                return;
            }
            //The selection is cleared before playing, so the PilesChanged raised during TryPlayCard
            //does not find an outdated selection.
            CardInstance card = this.selectedCard;
            this.ClearSelection();
            PlayCardResult result = this.controller.TryPlayCard(card, enemy.Character);
            this.HandleResult(card, result);
        }

        private void HandleResult(CardInstance card, PlayCardResult result)
        {
            switch (result)
            {
                case PlayCardResult.SelectionRequired:
                    this.selectedCard = card;
                    this.handView.SetSelectedCard(card);
                    this.enemyListView.SetTargeting(true);
                    this.UpdatePreview();
                    this.messageView.Show(TextTable.Get(SelectTargetKey), 0f);
                    break;
                case PlayCardResult.Played:
                    this.messageView.Clear();
                    break;
                default:
                    this.messageView.Show(TextTable.Get(GetRejectionKey(result)), this.rejectionSeconds);
                    break;
            }
        }

        //The selected card leaves the hand when the turn ends
        private void OnPilesChanged()
        {
            if (this.selectedCard != null && !this.controller.CombatDeck.IsInHand(this.selectedCard))
            {
                this.ClearSelection();
            }
        }

        //The victory and defeat messages are not handled here
        private void OnCombatEnded(CombatResult result)
        {
            this.ClearSelection();
        }

        private void ClearSelection()
        {
            this.selectedCard = null;
            this.handView.SetSelectedCard(null);
            this.messageView.Clear();
            this.enemyListView.SetTargeting(false);
            this.UpdatePreview();
        }

        private void UpdatePreview()
        {
            CombatEnemy hovered = this.enemyListView.HoveredEnemy;
            if(this.selectedCard != null && hovered != null && hovered.Character.IsAlive)
            {
                this.handView.SetPreviewTarget(this.selectedCard, hovered.Character);
            }
            else
            {
                this.handView.SetPreviewTarget(null, null);
            }
        }
        private void OnHoveredEnemyChanged(CombatEnemy enemy)
        {
            this.UpdatePreview();
        }
    }
}
