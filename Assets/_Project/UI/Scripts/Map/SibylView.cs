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
        [SerializeField] private TMP_Text descriptionLabel;
        [SerializeField] private CanvasGroup goldGroup;
        [SerializeField] private CanvasGroup healthGroup;
        [SerializeField, Range(0f, 1f)] private float disabledAlpha = 0.45f;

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
            this.descriptionLabel.text = state.CanRevealMore
                ? TextTable.Get("ui.sibyl.description").Replace("{floors}", state.Config.MapConfig.RevealFloorCount.ToString())
                : TextTable.Get("ui.sibyl.done");
            this.goldLabel.text = state.GetSibylCost(SibylPayment.Gold).ToString();
            this.healthLabel.text = state.GetSibylCost(SibylPayment.Health).ToString();
            bool canGold = state.CanSingSibyl(SibylPayment.Gold);
            bool canHealth = state.CanSingSibyl(SibylPayment.Health);
            this.goldButton.interactable = canGold;
            this.healthButton.interactable = canHealth;
            this.goldGroup.alpha = canGold ? 1f : this.disabledAlpha;
            this.healthGroup.alpha = canHealth ? 1f : this.disabledAlpha;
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
