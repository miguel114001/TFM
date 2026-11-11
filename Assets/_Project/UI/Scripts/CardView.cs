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
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text costText;
        [SerializeField] private Image artImage;
        [SerializeField] private GameObject selectionHighlight;
        [SerializeField] private GameObject hoverHighlight;
        [SerializeField] private Canvas hoverCanvas;
        [SerializeField, Min(1f)] private float hoverScale = 1.12f;
        [SerializeField] private int hoverSortingOrder = 10;

        private CardInstance card;
        private bool hovered;
        private bool hoverEnabled = true;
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
            this.RefreshDescription();
            this.costText.text = card.CardCost.ToString();

            Sprite sprite = card.Data.CardImage;
            this.artImage.sprite = sprite;
            this.artImage.enabled = (sprite != null);

            this.SetSelected(false);
        }

        public void SetSelected(bool selected)
        {
            this.selectionHighlight.SetActive(selected);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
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
            float scale = value ? this.hoverScale : 1f;
            this.transform.localScale = new Vector3(scale, scale, 1f);
            this.hoverCanvas.overrideSorting = value;
            this.hoverCanvas.sortingOrder = value ? this.hoverSortingOrder : 0;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!this.hoverEnabled || this.card == null)
            {
                return;
            }
            this.SetHovered(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            this.SetHovered(false);
        }

        public void SetHoverEnabled(bool value)
        {
            this.hoverEnabled = value;
            if (!this.hoverEnabled)
            {
                this.SetHovered(false);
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
    }
}
