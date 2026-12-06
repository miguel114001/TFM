using System;
using AnadaEterna.Core;
using AnadaEterna.Run;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class SibylView : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private Button goldButton;
        [SerializeField] private TMP_Text goldLabel;
        [SerializeField] private Button healthButton;
        [SerializeField] private TMP_Text healthLabel;

        public event Action<SibylPayment> SingRequested;

        private void Awake()
        {
            this.goldButton.onClick.AddListener(this.OnGoldClicked);
            this.healthButton.onClick.AddListener(this.OnHealthClicked);
        }

        private void OnDestroy()
        {
            if (this.goldButton != null)
            {
                this.goldButton.onClick.RemoveListener(this.OnGoldClicked);
            }
            if (this.healthButton != null)
            {
                this.healthButton.onClick.RemoveListener(this.OnHealthClicked);
            }
        }

        public void Show(RunState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            this.titleLabel.text = TextTable.Get("ui.sibyl.name");
            this.goldLabel.text = $"{state.GetSibylCost(SibylPayment.Gold)} {TextTable.Get("ui.run.gold")}";
            this.healthLabel.text = $"{state.GetSibylCost(SibylPayment.Health)} {TextTable.Get("ui.run.health")}";
            this.goldButton.interactable = state.CanSingSibyl(SibylPayment.Gold);
            this.healthButton.interactable = state.CanSingSibyl(SibylPayment.Health);
        }

        private void OnGoldClicked()
        {
            this.SingRequested?.Invoke(SibylPayment.Gold);
        }

        private void OnHealthClicked()
        {
            this.SingRequested?.Invoke(SibylPayment.Health);
        }
    }
}
