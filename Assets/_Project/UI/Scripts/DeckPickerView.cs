using System;
using System.Collections.Generic;
using AnadaEterna.Cards;
using AnadaEterna.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class DeckPickerView : MonoBehaviour
    {
        private const string BackLabelKey = "ui.reward.back.label";

        [SerializeField] private GameObject overlay;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text subtitleText;
        [SerializeField] private ScrollRect deckScroll;
        [SerializeField] private Transform deckContainer;
        [SerializeField] private CardView cardViewPrefab;
        [SerializeField] private Button confirmButton;
        [SerializeField] private TMP_Text confirmLabel;
        [SerializeField] private Button backButton;
        [SerializeField] private TMP_Text backLabel;

        private readonly List<CardView> deckViews = new List<CardView>();
        private Func<int, bool> canPick;
        private int selectedIndex = -1;

        public event Action<int> Confirmed;
        public event Action Cancelled;

        private void Awake()
        {
            this.confirmButton.onClick.AddListener(OnConfirmClicked);
            this.backButton.onClick.AddListener(OnBackClicked);
            this.overlay.SetActive(false);
        }

        private void OnDestroy()
        {
            if (this.confirmButton != null)
            {
                this.confirmButton.onClick.RemoveListener(OnConfirmClicked);
            }
            if (this.backButton != null)
            {
                this.backButton.onClick.RemoveListener(OnBackClicked);
            }
        }

        public void Show(IReadOnlyList<CardData> deck, Func<int, bool> canPick, string title, string subtitle, string confirmLabel)
        {
            if (deck == null)
            {
                throw new ArgumentNullException(nameof(deck));
            }
            if (canPick == null)
            {
                throw new ArgumentNullException(nameof(canPick));
            }
            DestroyDeckViews();
            this.canPick = canPick;

            this.titleText.text = title;
            this.subtitleText.text = subtitle;
            this.confirmLabel.text = confirmLabel;
            this.backLabel.text = TextTable.Get(BackLabelKey);

            for (int i = 0; i < deck.Count; i++)
            {
                CardView view = Instantiate(this.cardViewPrefab, this.deckContainer);
                view.Bind(new CardInstance(deck[i]));
                view.SetInteractable(canPick(i));
                view.Clicked += OnCardClicked;
                this.deckViews.Add(view);
            }

            this.selectedIndex = -1;
            this.confirmButton.interactable = false;
            this.overlay.SetActive(true);

            Canvas.ForceUpdateCanvases();
            this.deckScroll.verticalNormalizedPosition = 1f;
        }

        public void Hide()
        {
            DestroyDeckViews();
            if (this.overlay != null)
            {
                this.overlay.SetActive(false);
            }
            this.canPick = null;
        }

        private void OnCardClicked(CardInstance instance)
        {
            int index = -1;
            for (int i = 0; i < this.deckViews.Count; i++)
            {
                if (this.deckViews[i].Card == instance)
                {
                    index = i;
                    break;
                }
            }
            if (index < 0 || this.canPick == null || !this.canPick(index))
            {
                return;
            }

            if (this.selectedIndex >= 0)
            {
                this.deckViews[this.selectedIndex].SetSelected(false);
            }
            this.selectedIndex = index;
            this.deckViews[index].SetSelected(true);
            this.confirmButton.interactable = true;
        }

        private void OnConfirmClicked()
        {
            if (this.selectedIndex < 0)
            {
                return;
            }
            int index = this.selectedIndex;
            Hide();
            Confirmed?.Invoke(index);
        }

        private void OnBackClicked()
        {
            Hide();
            Cancelled?.Invoke();
        }

        private void DestroyDeckViews()
        {
            foreach (CardView view in this.deckViews)
            {
                if (view == null)
                {
                    continue;
                }
                view.Clicked -= OnCardClicked;
                Destroy(view.gameObject);
            }
            this.deckViews.Clear();
            this.selectedIndex = -1;
        }
    }
}
