using System;
using System.Collections;
using AnadaEterna.Cards;
using AnadaEterna.Combat;
using AnadaEterna.Core;
using AnadaEterna.Run;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    //End of combat screen
    public class CombatResultView : CombatView
    {
        private const string VictoryTextKey = "ui.result.victory.text";
        private const string DefeatTextKey = "ui.result.defeat.text";
        private const string ContinueLabelKey = "ui.result.continue.label";
        private const string VictorySubtitleKey = "ui.result.victory.subtitle";
        private const string BossSubtitleKey = "ui.result.boss.subtitle";
        private const string DefeatSubtitleKey = "ui.result.defeat.subtitle";
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private RewardView rewardView;
        [SerializeField] private Button exitButton;
        [SerializeField] private TMP_Text exitLabel;
        [SerializeField, Min(0f)] private float showDelaySeconds = 0.8f;
        [SerializeField] private TMP_Text subtitleText;
        [SerializeField] private GameObject box;
        [SerializeField] private Color victoryTitleColor = new Color32(0xE6, 0xC1, 0x4A, 0xFF);
        [SerializeField] private Color defeatTitleColor = new Color32(0xFF, 0x8A, 0x7A, 0xFF);
        private CombatController controller;
        private ICombatRewardSource rewardSource;
        private Coroutine waitTimerCoroutine;
        private RelicData relicReward;

        public event Action<int> GoldClaimed;
        public event Action<CardData> CardClaimed;
        public event Action<CombatResult> ContinueRequested;
        public event Action<RelicData> RelicClaimed;

        public void SetRewardSource(ICombatRewardSource source)
        {
            this.rewardSource = source;
        }

        private static string GetTitleKey(CombatResult result)
        {
            switch (result)
            {
                case CombatResult.Victory:
                    return VictoryTextKey;
                case CombatResult.Defeat:
                    return DefeatTextKey;
                default:
                    return string.Empty;
            }
        }

        public override void Bind(CombatController controller)
        {
            Unbind();
            if (this.panel == null || this.titleText == null || this.rewardView == null
                || this.exitButton == null || this.exitLabel == null
                || this.subtitleText == null || this.box == null)
            {
                Debug.LogWarning("CombatResultView: panel, titleText, rewardView, exitButton, exitLabel, subtitleText or box is not assigned.", this);
                return;
            }
            this.controller = controller;
            this.panel.SetActive(false);
            this.exitButton.interactable = true;

            this.exitButton.onClick.AddListener(OnExitClicked);
            this.rewardView.GoldClaimed += OnRewardGoldClaimed;
            this.rewardView.CardClaimed += OnRewardCardClaimed;
            this.rewardView.StateChanged += OnRewardStateChanged;
            this.controller.CombatEnded += OnCombatEnded;
            this.rewardView.RelicClaimed += OnRewardRelicClaimed;

            if (this.controller.Phase == CombatPhase.Ended)
            {
                ShowResult(this.controller.Result);
            }
        }

        public override void Unbind()
        {
            if (this.waitTimerCoroutine != null)
            {
                StopCoroutine(this.waitTimerCoroutine);
                this.waitTimerCoroutine = null;
            }
            if (this.exitButton != null)
            {
                this.exitButton.onClick.RemoveListener(OnExitClicked);
            }
            if (this.rewardView != null)
            {
                this.rewardView.GoldClaimed -= OnRewardGoldClaimed;
                this.rewardView.CardClaimed -= OnRewardCardClaimed;
                this.rewardView.StateChanged -= OnRewardStateChanged;
                this.rewardView.RelicClaimed -= OnRewardRelicClaimed;
            }
            if (this.controller != null)
            {
                this.controller.CombatEnded -= OnCombatEnded;
            }
            if (this.panel != null)
            {
                this.panel.SetActive(false);
            }
            this.controller = null;
        }

        private void OnCombatEnded(CombatResult result)
        {
            if (this.showDelaySeconds <= 0f || !this.isActiveAndEnabled)
            {
                this.ShowResult(result);
                return;
            }
            if (this.waitTimerCoroutine == null)
            {
                this.waitTimerCoroutine = this.StartCoroutine(this.ShowResultAfterDelay(result));
            }
        }

        private IEnumerator ShowResultAfterDelay(CombatResult result)
        {
            yield return new WaitForSeconds(this.showDelaySeconds);
            this.waitTimerCoroutine = null;
            this.ShowResult(result);
        }

        private void ShowResult(CombatResult result)
        {
            if (this.controller == null)
            {
                return;
            }
            this.panel.SetActive(true);
            //The box always starts visible, even if a previous combat closed with the card choice open
            this.box.SetActive(true);
            this.titleText.text = TextTable.Get(GetTitleKey(result));
            bool victory = result == CombatResult.Victory;
            this.titleText.color = victory ? this.victoryTitleColor : this.defeatTitleColor;
            if (victory)
            {
                CombatReward reward = null;
                if (this.rewardSource != null)
                {
                    reward = this.rewardSource.GetReward(this.controller);
                }
                this.rewardView.Show(reward, this.relicReward);
                //No reward source means the boss: it ends the run and gives no reward
                this.subtitleText.text = TextTable.Get(reward != null ? VictorySubtitleKey : BossSubtitleKey);
            }
            else
            {
                this.rewardView.Hide();
                this.subtitleText.text = TextTable.Get(DefeatSubtitleKey);
            }
            this.exitLabel.text = TextTable.Get(ContinueLabelKey);
        }

        //The box hides while the reward view shows the card choice
        private void OnRewardStateChanged()
        {
            this.box.SetActive(!this.rewardView.IsChoosingCard);
        }

        private void OnExitClicked()
        {
            if (this.controller == null)
            {
                return;
            }
            CombatResult result = this.controller.Result;
            this.exitButton.interactable = false;
            //this.rewardView.Hide();
            ContinueRequested?.Invoke(result);
        }

        private void OnRewardGoldClaimed(int gold)
        {
            GoldClaimed?.Invoke(gold);
        }

        private void OnRewardCardClaimed(CardData card)
        {
            CardClaimed?.Invoke(card);
        }
        public void SetRelicReward(RelicData relic)
        {
            this.relicReward = relic;
        }
        private void OnRewardRelicClaimed(RelicData relic)
        {
            RelicClaimed?.Invoke(relic);
        }
    }
}
