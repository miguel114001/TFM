using System;
using AnadaEterna.Core;
using AnadaEterna.Run;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class RestView : MonoBehaviour
    {
        private const string HealthKey = "ui.run.health";
        private const string RemoveUnavailableKey = "ui.rest.remove.unavailable";
        private const string TitleKey = "ui.rest.title";
        private const string RestLabelKey = "ui.rest.heal.label";
        private const string RemoveLabelKey = "ui.rest.remove.label";
        private const string DeckTitleKey = "ui.rest.remove.title";
        private const string DeckSubtitleKey = "ui.rest.remove.subtitle";
        private const string ConfirmLabelKey = "ui.rest.remove.confirm";

        [SerializeField] private GameObject overlay;

        [SerializeField] private GameObject choicePanel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private Button restButton;
        [SerializeField] private TMP_Text restLabel;
        [SerializeField] private TMP_Text restHint;
        [SerializeField] private Button removeButton;
        [SerializeField] private TMP_Text removeLabel;
        [SerializeField] private TMP_Text removeHint;

        [SerializeField] private DeckPickerView deckPicker;

        private RunState state;

        public event Action RestChosen;
        public event Action<int> CardRemovalChosen;

        private void Awake()
        {
            this.restButton.onClick.AddListener(OnRestClicked);
            this.removeButton.onClick.AddListener(OnRemoveClicked);
            this.overlay.SetActive(false);
        }

        private void OnDestroy()
        {
            if (this.restButton != null)
            {
                this.restButton.onClick.RemoveListener(OnRestClicked);
            }
            if (this.removeButton != null)
            {
                this.removeButton.onClick.RemoveListener(OnRemoveClicked);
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
            UnsubscribePicker();
            this.deckPicker.Hide();
            this.state = state;

            this.titleText.text = TextTable.Get(TitleKey);
            this.restLabel.text = TextTable.Get(RestLabelKey);
            this.restHint.text = $"+{state.RestHealAmount} {TextTable.Get(HealthKey)}";

            bool canRemove = state.CanRemoveCards;
            this.removeLabel.text = TextTable.Get(RemoveLabelKey);
            this.removeButton.interactable = canRemove;
            this.removeHint.text = canRemove ? string.Empty : TextTable.Get(RemoveUnavailableKey);

            this.overlay.SetActive(true);
            this.choicePanel.SetActive(true);
        }

        public void Hide()
        {
            if (this.deckPicker != null)
            {
                UnsubscribePicker();
                this.deckPicker.Hide();
            }
            if (this.overlay != null)
            {
                this.overlay.SetActive(false);
            }
            this.state = null;
        }

        private void OnRestClicked()
        {
            RestChosen?.Invoke();
        }

        private void OnRemoveClicked()
        {
            if (this.state == null || !this.state.CanRemoveCards)
            {
                return;
            }

            this.choicePanel.SetActive(false);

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
            CardRemovalChosen?.Invoke(index);
        }

        private void OnPickerCancelled()
        {
            UnsubscribePicker();
            this.choicePanel.SetActive(true);
        }

        private void UnsubscribePicker()
        {
            this.deckPicker.Confirmed -= OnPickerConfirmed;
            this.deckPicker.Cancelled -= OnPickerCancelled;
        }
    }
}
