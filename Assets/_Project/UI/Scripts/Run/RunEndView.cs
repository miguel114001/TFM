using System;
using AnadaEterna.Core;
using AnadaEterna.Run;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class RunEndView : MonoBehaviour
    {
        private const string VictoryTitleKey = "ui.runend.victory.title";
        private const string DefeatTitleKey = "ui.runend.defeat.title";
        private const string VictorySubtitleKey = "ui.runend.victory.subtitle";
        private const string DefeatSubtitleKey = "ui.runend.defeat.subtitle";
        private const string FloorKey = "ui.runend.floor";
        private const string CombatsKey = "ui.runend.combats";
        private const string GoldKey = "ui.run.gold";
        private const string DeckKey = "ui.runend.deck";
        private const string SeedKey = "ui.run.seed";
        private const string NewRunKey = "ui.runend.newrun.label";
        private const string MainMenuKey = "ui.runend.menu.label";

        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text subtitleText;
        [SerializeField] private StatRowView floorRow;
        [SerializeField] private StatRowView combatsRow;
        [SerializeField] private StatRowView goldRow;
        [SerializeField] private StatRowView deckRow;
        [SerializeField] private StatRowView seedRow;
        [SerializeField] private Button newRunButton;
        [SerializeField] private TMP_Text newRunLabel;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private TMP_Text mainMenuLabel;

        [SerializeField] private Color victoryTitleColor = new Color32(0xE6, 0xC1, 0x4A, 0xFF);
        [SerializeField] private Color defeatTitleColor = new Color32(0xFF, 0x8A, 0x7A, 0xFF);

        public event Action NewRunRequested;
        public event Action MainMenuRequested;

        private void Awake()
        {
            Hide();
            this.newRunButton.onClick.AddListener(OnNewRunClicked);
            this.mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        private void OnDestroy()
        {
            if(this.newRunButton != null)
            {
                this.newRunButton.onClick.RemoveListener(OnNewRunClicked);
            }
            if (this.mainMenuButton != null)
            {
                this.mainMenuButton.onClick.RemoveListener(OnMainMenuClicked);
            }
        }

        public void Show(RunState state)
        {
            bool victory = state.Result == RunResult.Victory;
            this.titleText.text = TextTable.Get(victory ? VictoryTitleKey : DefeatTitleKey);
            this.titleText.color = victory ? this.victoryTitleColor : this.defeatTitleColor;
            this.subtitleText.text = TextTable.Get(victory ? VictorySubtitleKey : DefeatSubtitleKey);

            this.floorRow.Set(TextTable.Get(FloorKey), $"{state.Progress.Visited.Count} / {state.Progress.Graph.FloorCount + 1}");
            this.combatsRow.Set(TextTable.Get(CombatsKey), state.CombatsWon.ToString());
            this.goldRow.Set(TextTable.Get(GoldKey), state.Gold.ToString());
            this.deckRow.Set(TextTable.Get(DeckKey), state.Deck.Count.ToString());
            this.seedRow.Set(TextTable.Get(SeedKey), state.Seed.Value.ToString());

            this.newRunLabel.text = TextTable.Get(NewRunKey);
            this.mainMenuLabel.text = TextTable.Get(MainMenuKey);
            this.panel.SetActive(true);
        }

        public void Hide()
        {
            this.panel.SetActive(false);
        }

        private void OnNewRunClicked()
        {
            NewRunRequested?.Invoke();
        }
        private void OnMainMenuClicked()
        {
            MainMenuRequested?.Invoke();
        }
    }
}
