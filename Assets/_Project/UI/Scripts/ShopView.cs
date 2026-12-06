using System;
using System.Collections.Generic;
using AnadaEterna.Cards;
using AnadaEterna.Core;
using AnadaEterna.Run;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class ShopView : MonoBehaviour
    {
        private const string TitleKey = "ui.shop.title";
        private const string GoldKey = "ui.run.gold";
        private const string RemoveLabelKey = "ui.shop.remove.label";
        private const string RemoveUsedKey = "ui.shop.remove.used";
        private const string RemoveUnavailableKey = "ui.rest.remove.unavailable";
        private const string LeaveLabelKey = "ui.shop.leave";
        private const string DeckTitleKey = "ui.rest.remove.title";
        private const string DeckSubtitleKey = "ui.rest.remove.subtitle";
        private const string ConfirmLabelKey = "ui.rest.remove.confirm";
        private const float UsedAlpha = 0.45f;

        [SerializeField] private GameObject overlay;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text goldText;

        [SerializeField] private Transform slotsContainer;
        [SerializeField] private ShopCardSlotView slotPrefab;

        [SerializeField] private CanvasGroup removeGroup;
        [SerializeField] private Button removeButton;
        [SerializeField] private TMP_Text removeLabel;
        [SerializeField] private TMP_Text removeHint;

        [SerializeField] private Button leaveButton;
        [SerializeField] private TMP_Text leaveLabel;

        [SerializeField] private DeckPickerView deckPicker;

        private RunState state;
        private readonly List<ShopCardSlotView> slots = new List<ShopCardSlotView>();

        public event Action<int> CardPurchaseRequested;
        public event Action<int> RemovalRequested;
        public event Action LeaveRequested;

        private void Awake()
        {
            this.removeButton.onClick.AddListener(OnRemoveClicked);
            this.leaveButton.onClick.AddListener(OnLeaveClicked);
            this.overlay.SetActive(false);
        }

        private void OnDestroy()
        {
            if (this.removeButton != null)
            {
                this.removeButton.onClick.RemoveListener(OnRemoveClicked);
            }
            if (this.leaveButton != null)
            {
                this.leaveButton.onClick.RemoveListener(OnLeaveClicked);
            }
            if (this.deckPicker != null)
            {
                UnsubscribePicker();
            }
        }

        public void Show(RunState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }
            ShopOffer shop = state.CurrentShop;
            if (shop == null)
            {
                throw new InvalidOperationException("There is no open shop.");
            }
            UnsubscribePicker();
            this.deckPicker.Hide();
            DestroySlots();
            this.state = state;

            this.titleText.text = TextTable.Get(TitleKey);
            this.leaveLabel.text = TextTable.Get(LeaveLabelKey);

            for (int i = 0; i < shop.Cards.Count; i++)
            {
                CardData card = shop.Cards[i];
                ShopCardSlotView slot = Instantiate(this.slotPrefab, this.slotsContainer);
                //The slot's position in slots matches the offer index
                slot.Bind(card, state.GetCardPrice(card));
                slot.BuyClicked += OnSlotBuyClicked;
                this.slots.Add(slot);
            }

            Refresh(state);
            this.overlay.SetActive(true);
        }

        public void Refresh(RunState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }
            ShopOffer shop = state.CurrentShop;
            if (shop == null)
            {
                throw new InvalidOperationException("There is no open shop.");
            }

            this.goldText.text = $"{TextTable.Get(GoldKey)} {state.Gold}";

            for (int i = 0; i < this.slots.Count; i++)
            {
                this.slots[i].SetState(state.CanBuyCard(i), shop.IsSold(i));
            }

            bool used = shop.RemovalUsed;
            bool canBuyRemoval = state.CanBuyRemoval();
            this.removeButton.interactable = canBuyRemoval;
            this.removeLabel.text = used
                ? TextTable.Get(RemoveUsedKey)
                : $"{TextTable.Get(RemoveLabelKey)} · {state.Config.ShopCardRemovalPrice} {TextTable.Get(GoldKey)}";
            this.removeHint.text = (used || canBuyRemoval) ? string.Empty : TextTable.Get(RemoveUnavailableKey);
            this.removeGroup.alpha = used ? UsedAlpha : 1f;
        }

        public void Hide()
        {
            if (this.deckPicker != null)
            {
                UnsubscribePicker();
                this.deckPicker.Hide();
            }
            DestroySlots();
            if (this.overlay != null)
            {
                this.overlay.SetActive(false);
            }
            this.state = null;
        }

        private void OnSlotBuyClicked(ShopCardSlotView slot)
        {
            int index = this.slots.IndexOf(slot);
            if (index < 0)
            {
                return;
            }
            CardPurchaseRequested?.Invoke(index);
        }

        private void OnRemoveClicked()
        {
            if (this.state == null || !this.state.CanBuyRemoval())
            {
                return;
            }

            UnsubscribePicker();
            this.deckPicker.Confirmed += OnPickerConfirmed;
            this.deckPicker.Cancelled += OnPickerCancelled;

            this.deckPicker.Show(
                this.state.Deck,
                this.state.CanRemoveCard,
                TextTable.Get(DeckTitleKey),
                TextTable.Get(DeckSubtitleKey),
                TextTable.Get(ConfirmLabelKey));
        }

        private void OnPickerConfirmed(int index)
        {
            UnsubscribePicker();
            RemovalRequested?.Invoke(index);
        }

        private void OnPickerCancelled()
        {
            UnsubscribePicker();
        }

        private void OnLeaveClicked()
        {
            LeaveRequested?.Invoke();
        }

        private void UnsubscribePicker()
        {
            this.deckPicker.Confirmed -= OnPickerConfirmed;
            this.deckPicker.Cancelled -= OnPickerCancelled;
        }

        private void DestroySlots()
        {
            foreach (ShopCardSlotView slot in this.slots)
            {
                if (slot == null)
                {
                    continue;
                }
                slot.BuyClicked -= OnSlotBuyClicked;
                Destroy(slot.gameObject);
            }
            this.slots.Clear();
        }
    }
}
