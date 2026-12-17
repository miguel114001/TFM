using System;
using AnadaEterna.Cards;
using AnadaEterna.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class ShopCardSlotView : MonoBehaviour
    {
        private const string GoldKey = "ui.run.gold";
        private const string SoldKey = "ui.shop.sold";

        [SerializeField] private CardView card;
        [SerializeField] private Button buyButton;
        [SerializeField] private TMP_Text priceLabel;
        [SerializeField] private Image priceIcon;


        private int price;

        public event Action<ShopCardSlotView> BuyClicked;

        private void Awake()
        {
            this.buyButton.onClick.AddListener(OnBuyClicked);
        }

        private void OnDestroy()
        {
            if (this.buyButton != null)
            {
                this.buyButton.onClick.RemoveListener(OnBuyClicked);
            }
        }

        public void Bind(CardData data, int price)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }
            this.card.Bind(new CardInstance(data));
            this.price = price;
            this.priceLabel.text = FormatPrice();
        }

        public void SetState(bool canBuy, bool sold)
        {
            this.buyButton.interactable = canBuy && !sold;
            this.priceLabel.text = sold ? TextTable.Get(SoldKey) : FormatPrice();
            this.priceIcon.gameObject.SetActive(!sold);
            this.card.SetInteractable(!sold);
        }

        private void OnBuyClicked()
        {
            BuyClicked?.Invoke(this);
        }

        private string FormatPrice()
        {
            return $"{this.price}";
        }
    }
}
