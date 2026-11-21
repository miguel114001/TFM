using System;
using System.Collections.Generic;
using AnadaEterna.Cards;
using AnadaEterna.Combat;
using AnadaEterna.Core;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class HandView : CombatView
    {
        [SerializeField] private CardView cardViewPrefab;
        [SerializeField] private Transform container;
        [SerializeField] private HorizontalLayoutGroup layout;
        [SerializeField] private float preferredSpacing = 16f;
        private CombatDeck deck;
        private CombatController controller;
        private bool hoverEnabled = true;

        private readonly Dictionary<CardInstance, CardView> cardViews = new Dictionary<CardInstance, CardView>();
        private CardInstance selectedCard;
        private CombatCharacter playerCharacter;

        public event Action<CardInstance> CardClicked;

        public override void Bind(CombatController controller)
        {
            this.Unbind();
            if (this.cardViewPrefab == null || this.container == null)
            {
                Debug.LogWarning("HandView: cardViewPrefab or container is not assigned.", this);
                return;
            }
            this.controller = controller;
            this.playerCharacter = controller.PlayerCharacter;
            this.controller.PhaseChanged += this.OnPhaseChanged;
            this.hoverEnabled = this.controller.Phase != CombatPhase.Ended;
            this.playerCharacter.StatusChanged += this.OnPlayerStatusChanged;
            this.deck = controller.CombatDeck;
            this.deck.PilesChanged += Refresh;
            Refresh();
        }

        public override void Unbind()
        {
            if(this.controller != null)
            {
                this.controller.PhaseChanged -= this.OnPhaseChanged;
                this.controller = null;
            }
            if(this.playerCharacter != null)
            {
                this.playerCharacter.StatusChanged -= this.OnPlayerStatusChanged;
                this.playerCharacter = null;
            }
            if (this.deck != null)
            {
                this.deck.PilesChanged -= Refresh;
                this.deck = null;
            }
            foreach (CardView view in this.cardViews.Values)
            {
                if (view == null)
                {
                    continue;
                }
                view.Clicked -= this.OnCardViewClicked;
                Destroy(view.gameObject);
            }
            this.cardViews.Clear();
            this.selectedCard = null;
            this.hoverEnabled = true;
        }

        //Highlights the given card, or none if null
        public void SetSelectedCard(CardInstance card)
        {
            this.selectedCard = card;
            foreach (KeyValuePair<CardInstance, CardView> pair in this.cardViews)
            {
                pair.Value.SetSelected(pair.Key == card);
            }
        }

        private void Refresh()
        {
            if (this.deck == null)
            {
                return;
            }

            //Removes the views of the cards that left the hand
            foreach (CardInstance card in new List<CardInstance>(this.cardViews.Keys))
            {
                if (this.deck.IsInHand(card))
                {
                    continue;
                }
                CardView view = this.cardViews[card];
                this.cardViews.Remove(card);
                if (view == null)
                {
                    continue;
                }
                view.Clicked -= this.OnCardViewClicked;
                view.gameObject.SetActive(false);
                Destroy(view.gameObject);
            }

            IReadOnlyList<CardInstance> hand = this.deck.Hand;
            for (int i = 0; i < hand.Count; i++)
            {
                CardInstance card = hand[i];
                if (!this.cardViews.TryGetValue(card, out CardView view))
                {
                    view = Instantiate(this.cardViewPrefab, this.container);
                    view.Bind(card);
                    view.SetDescriptionSource(this.playerCharacter);
                    view.SetHoverEnabled(this.hoverEnabled);
                    view.Clicked += this.OnCardViewClicked;
                    this.cardViews.Add(card, view);
                }
                view.transform.SetSiblingIndex(i);
                view.SetSelected(card == this.selectedCard);
            }
            UpdateSpacing(hand.Count);
        }

        private void OnCardViewClicked(CardInstance card)
        {
            CardClicked?.Invoke(card);
        }

        private void OnPhaseChanged(CombatPhase phase)
        {
            if (phase != CombatPhase.Ended)
            {
                return;
            }
            this.hoverEnabled = false;
            foreach (CardView view in this.cardViews.Values)
            {
                if (view == null)
                {
                    continue;
                }
                view.SetHoverEnabled(false);
            }
        }
        private void OnPlayerStatusChanged(CombatCharacter sender)
        {
            foreach (CardView view in this.cardViews.Values)
            {
                if (view == null)
                {
                    continue;
                }
                view.RefreshDescription();
            }
        }
        public void SetPreviewTarget(CardInstance card, ICharacter target)
        {
            foreach (CardView view in this.cardViews.Values)
            {
                if (view == null)
                {
                    continue;
                }
                if(view.Card == card)
                {
                    view.SetPreviewTarget(target);
                }
                else
                {
                    view.SetPreviewTarget(null);
                }
            }
        }
        private void UpdateSpacing(int count)
        {
            if(this.layout == null)
            {
                return;
            }
            float cardWidth = ((RectTransform)this.cardViewPrefab.transform).rect.width;
            float available = ((RectTransform)this.container).rect.width;
            float spacing = this.preferredSpacing;
            if(count > 1)
            {
                float needed = count * cardWidth + (count - 1) * this.preferredSpacing;
                if(needed > available)
                {
                    spacing = (available - count * cardWidth) / (count - 1);
                }
            }
            this.layout.spacing = spacing;
        }

    }
}
