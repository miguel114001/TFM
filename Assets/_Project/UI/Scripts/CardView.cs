using System;
using AnadaEterna.Cards;
using AnadaEterna.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class CardView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        private const string CursedLabelKey = "ui.card.cursed";
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text costText;
        [SerializeField] private Image artImage;
        [SerializeField] private GameObject selectionHighlight;
        [SerializeField] private GameObject hoverHighlight;
        [SerializeField] private Canvas hoverCanvas;
        [SerializeField] private RectTransform visual;
        [SerializeField] private float selectedOffset = 30f;
        [SerializeField] private int selectedSortingOrder = 10;
        [SerializeField, Min(1f)] private float hoverScale = 1.12f;
        [SerializeField] private int hoverSortingOrder = 10;
        [SerializeField] private GameObject cursedMark;
        [SerializeField] private TMP_Text cursedLabel;
        [SerializeField] private Outline outerFilet;
        [SerializeField] private Outline innerFilet;
        [SerializeField] private GameObject rule;
        [SerializeField] private Color filetColor = new Color32(0x1F, 0x1A, 0x17, 0xFF);
        [SerializeField] private Color cursedFiletColor = new Color32(0x8E, 0x1F, 0x1F, 0xFF);
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField, Range(0,1)] private float disabledAlpha = 0.45f;
        private bool interactable = true;

        private CardInstance card;
        private bool hovered;
        private bool hoverEnabled = true;
        private bool selected;
        private ICharacter descriptionSource; //who plays the card
        private ICharacter previewTarget; //card's target


        public event Action<CardInstance> Clicked;
        public CardInstance Card => this.card;

        public void Bind(CardInstance card)
        {
            if (card == null)
            {
                throw new ArgumentNullException(nameof(card));
            }
            this.card = card;

            this.nameText.text = CardTextFormatter.GetName(card.Data);
            RefreshDescription();
            this.costText.text = card.CardCost.ToString();
            bool cursed = card.Data.IsCursed;
            if (this.cursedMark != null)
            {
                this.cursedMark.SetActive(cursed);
            }
            if (cursed && this.cursedLabel != null)
            {
                this.cursedLabel.text = TextTable.Get(CursedLabelKey);
            }
            if (this.rule != null)
            {
                this.rule.SetActive(!cursed);
            }
            Color filet = cursed ? this.cursedFiletColor : this.filetColor;
            if (this.outerFilet != null)
            {
                this.outerFilet.effectColor = filet;
            }
            if (this.innerFilet != null)
            {
                this.innerFilet.effectColor = filet;
            }

            Sprite sprite = card.Data.CardImage;
            this.artImage.sprite = sprite;
            this.artImage.enabled = (sprite != null);

            SetSelected(false);
        }

        public void SetSelected(bool selected)
        {
            this.selected = selected;
            this.selectionHighlight.SetActive(selected);
            RefreshPresentation();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if(!this.interactable)
            {
                return;
            }
            if (eventData.button != PointerEventData.InputButton.Left || this.card == null)
            {
                return;
            }
            Clicked?.Invoke(this.card);
        }

        private void SetHovered(bool value)
        {
            if (this.hovered == value)
            {
                return;
            }
            this.hovered = value;
            this.hoverHighlight.SetActive(this.hovered);
            RefreshPresentation();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!this.interactable)
            {
                return;
            }
            if (!this.hoverEnabled || this.card == null)
            {
                return;
            }
            SetHovered(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            SetHovered(false);
        }

        public void SetHoverEnabled(bool value)
        {
            this.hoverEnabled = value;
            if (!this.hoverEnabled)
            {
                SetHovered(false);
            }
        }

        public void RefreshDescription()
        {
            if (this.card == null)
            {
                return;
            }
            this.descriptionText.text = CardTextFormatter.GetDescription(this.card, this.descriptionSource, this.previewTarget);
        }
        public void SetDescriptionSource(ICharacter source)
        {
            this.descriptionSource = source;
            this.RefreshDescription();
        }
        public void SetPreviewTarget(ICharacter target)
        {
            if(ReferenceEquals(this.previewTarget, target))
            {
                return;
            }
            this.previewTarget = target;
            this.RefreshDescription();
        }
        private void RefreshPresentation()
        {
            float scale = this.hovered ? this.hoverScale : 1f;
            this.visual.localScale = new Vector3(scale, scale, 1f);
            this.visual.anchoredPosition = new Vector2(0f, this.selected ? this.selectedOffset : 0f);
            bool onTop = this.hovered || this.selected;
            this.hoverCanvas.overrideSorting = onTop;
            if (this.hovered)
            {
                this.hoverCanvas.sortingOrder = this.hoverSortingOrder;
            }
            else if (this.selected)
            {
                this.hoverCanvas.sortingOrder = this.selectedSortingOrder;
            }
            else
            {
                this.hoverCanvas.sortingOrder = 0;
            }
        }
        public void SetInteractable(bool value)
        {
            this.interactable = value;
            if (this.canvasGroup != null)
            {
                this.canvasGroup.alpha = this.interactable ? 1f : this.disabledAlpha;
            }
            if (!this.interactable)
            {
                SetHovered(false);
            }
        }
    }
}
