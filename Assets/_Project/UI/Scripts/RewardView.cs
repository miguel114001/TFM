using System;
using System.Collections.Generic;
using AnadaEterna.Cards;
using AnadaEterna.Combat;
using AnadaEterna.Core;
using AnadaEterna.Run;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class RewardView : MonoBehaviour
    {
        private const string GoldLabelKey = "ui.reward.gold.label";
        private const string AddCardLabelKey = "ui.reward.addcard.label";
        private const string ChooseCardTextKey = "ui.reward.choosecard.text";
        private const string BackLabelKey = "ui.reward.back.label";
        private const string ClaimLabelKey = "ui.reward.claim.label";
        private const string ChooseLabelKey = "ui.reward.choose.label";
        private const string ClaimedLabelKey = "ui.reward.claimed.label";
        private const string ChooseCardSubtitleKey = "ui.reward.choosecard.subtitle";
        private const string RelicLabelKey = "ui.reward.relic.label";
        [SerializeField] private GameObject goldRow;
        [SerializeField] private Button goldButton;
        [SerializeField] private TMP_Text goldLabel;
        [SerializeField] private TMP_Text goldHint;
        [SerializeField] private CanvasGroup goldGroup;
        [SerializeField] private GameObject cardRow;
        [SerializeField] private Button cardButton;
        [SerializeField] private TMP_Text cardLabel;
        [SerializeField] private TMP_Text cardHint;
        [SerializeField] private CanvasGroup cardGroup;
        [SerializeField] private GameObject rowsPanel;
        [SerializeField] private GameObject choicePanel;
        [SerializeField] private TMP_Text choiceTitleText;
        [SerializeField] private TMP_Text choiceSubtitleText;
        [SerializeField] private Transform choiceContainer;
        [SerializeField] private CardView cardViewPrefab;
        [SerializeField] private Button backButton;
        [SerializeField] private TMP_Text backLabel;
        [SerializeField, Range(0, 1)] private float claimedAlpha = 0.45f;
        [SerializeField] private Color actionColor = new Color32(0xE6, 0xC1, 0x4A, 0xFF);
        [SerializeField] private Color claimedColor = new Color32(0xC8, 0xC8, 0xD0, 0xFF);
        [SerializeField] private GameObject relicRow;
        [SerializeField] private Button relicButton;
        [SerializeField] private Image relicIcon;
        [SerializeField] private TMP_Text relicLabel;
        [SerializeField] private TMP_Text relicDescription;
        [SerializeField] private TMP_Text relicHint;
        [SerializeField] private CanvasGroup relicGroup;
        private CombatReward reward;
        private bool goldClaimed;
        private bool cardClaimed;
        private readonly List<CardView> choiceViews = new List<CardView>();
        private RelicData relic;
        private bool relicClaimed;

        public event Action<int> GoldClaimed;
        public event Action<CardData> CardClaimed;
        public event Action StateChanged;
        public event Action<RelicData> RelicClaimed;

        public bool IsChoosingCard => this.choicePanel != null && this.choicePanel.activeSelf;

        public void Show(CombatReward reward, RelicData relic = null)
        {
            Hide();
            this.reward = reward;
            this.goldClaimed = false;
            this.cardClaimed = false;
            this.relic = relic;
            this.relicClaimed = false;
            bool hasRelic = relic != null;
            if (hasRelic)
            {
                this.relicIcon.sprite = relic.Icon;
                this.relicIcon.enabled = relic.Icon != null;
                this.relicLabel.text = $"{TextTable.Get(RelicLabelKey)}: {RelicTextFormatter.GetName(relic)}";
                this.relicDescription.text = RelicTextFormatter.GetDescription(relic);
            }
            SetRowState(this.relicButton, this.relicGroup, this.relicHint, false, ClaimLabelKey);
            this.relicRow.SetActive(hasRelic);
            this.relicButton.onClick.AddListener(OnRelicClicked);

            bool hasGold = reward != null && reward.Gold > 0;
            bool hasCards = reward != null && reward.CardChoices.Count > 0;

            if (hasGold)
            {
                this.goldLabel.text = $"{reward.Gold} {TextTable.Get(GoldLabelKey)}";
            }
            this.cardLabel.text = TextTable.Get(AddCardLabelKey);
            this.choiceTitleText.text = TextTable.Get(ChooseCardTextKey);
            this.choiceSubtitleText.text = TextTable.Get(ChooseCardSubtitleKey);
            this.backLabel.text = TextTable.Get(BackLabelKey);

            SetRowState(this.goldButton, this.goldGroup, this.goldHint, false, ClaimLabelKey);
            SetRowState(this.cardButton, this.cardGroup, this.cardHint, false, ChooseLabelKey);
            this.goldRow.SetActive(hasGold);
            this.cardRow.SetActive(hasCards);

            this.goldButton.onClick.AddListener(OnGoldClicked);
            this.cardButton.onClick.AddListener(OnCardRowClicked);
            this.backButton.onClick.AddListener(OnBackClicked);

            //Without rewards the rows panel is hidden, so it leaves no gap in the box
            this.rowsPanel.SetActive(hasGold || hasCards || hasRelic);
            this.choicePanel.SetActive(false);
        }

        public void Hide()
        {
            if (this.goldButton != null)
            {
                this.goldButton.onClick.RemoveListener(OnGoldClicked);
            }
            if (this.cardButton != null)
            {
                this.cardButton.onClick.RemoveListener(OnCardRowClicked);
            }
            if(this.relicButton != null)
            {
                this.relicButton.onClick.RemoveListener(OnRelicClicked);
            }
            if (this.backButton != null)
            {
                this.backButton.onClick.RemoveListener(OnBackClicked);
            }
            DestroyChoiceViews();
            if (this.rowsPanel != null)
            {
                this.rowsPanel.SetActive(false);
            }
            if (this.choicePanel != null)
            {
                this.choicePanel.SetActive(false);
            }
            this.reward = null;
            this.relic = null;
        }

        private void OnGoldClicked()
        {
            if (this.reward == null || this.goldClaimed)
            {
                return;
            }
            this.goldClaimed = true;
            this.SetRowState(this.goldButton, this.goldGroup, this.goldHint, true, ClaimLabelKey);
            GoldClaimed?.Invoke(this.reward.Gold);
            StateChanged?.Invoke();
        }

        //Swaps the rows for the offered cards. Nothing is claimed yet.
        private void OnCardRowClicked()
        {
            if (this.reward == null || this.cardClaimed)
            {
                return;
            }
            if (this.cardViewPrefab == null || this.choiceContainer == null)
            {
                Debug.LogWarning("RewardView: cardViewPrefab or choiceContainer is not assigned.", this);
                return;
            }
            this.DestroyChoiceViews();
            foreach (CardData data in this.reward.CardChoices)
            {
                CardView view = Instantiate(this.cardViewPrefab, this.choiceContainer);
                //The instance is only used to show the card. The run's deck gets its own when the card is added.
                view.Bind(new CardInstance(data));
                view.Clicked += this.OnOfferClicked;
                this.choiceViews.Add(view);
            }
            this.rowsPanel.SetActive(false);
            this.choicePanel.SetActive(true);
            //The result box hides while the cards are shown
            StateChanged?.Invoke();
        }

        private void OnOfferClicked(CardInstance instance)
        {
            if (this.cardClaimed)
            {
                return;
            }
            this.cardClaimed = true;
            this.CloseChoice();
            this.SetRowState(this.cardButton, this.cardGroup, this.cardHint, true, ChooseLabelKey);
            CardClaimed?.Invoke(instance.Data);
            StateChanged?.Invoke();
        }

        private void OnBackClicked()
        {
            this.CloseChoice();
            StateChanged?.Invoke();
        }

        private void SetRowState(Button button, CanvasGroup group, TMP_Text hint, bool claimed, string actionKey)
        {
            button.interactable = !claimed;
            group.alpha = claimed ? this.claimedAlpha : 1f;
            hint.text = TextTable.Get(claimed ? ClaimedLabelKey : actionKey);
            hint.color = claimed ? this.claimedColor : this.actionColor;
        }

        //Closes the choice panel and goes back to the rows
        private void CloseChoice()
        {
            DestroyChoiceViews();
            this.choicePanel.SetActive(false);
            this.rowsPanel.SetActive(true);
        }

        private void DestroyChoiceViews()
        {
            foreach (CardView view in this.choiceViews)
            {
                if (view == null)
                {
                    continue;
                }
                view.Clicked -= this.OnOfferClicked;
                Destroy(view.gameObject);
            }
            this.choiceViews.Clear();
        }

        private void OnDisable()
        {
            Hide();
        }
        private void OnRelicClicked()
        {
            if(this.relic == null || this.relicClaimed)
            {
                return;
            }
            this.relicClaimed = true;
            SetRowState(this.relicButton, this.relicGroup, this.relicHint, true, ClaimLabelKey);
            RelicClaimed?.Invoke(this.relic);
            StateChanged?.Invoke();
        }
    }
}
