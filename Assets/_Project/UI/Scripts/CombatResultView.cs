using System;
using System.Collections;
using AnadaEterna.Cards;
using AnadaEterna.Combat;
using AnadaEterna.Core;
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
        private const string SkipLabelKey = "ui.result.skip.label";
        private const string ContinueLabelKey = "ui.result.continue.label";
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private RewardView rewardView;
        [SerializeField] private Button exitButton;
        [SerializeField] private TMP_Text exitLabel;
        [SerializeField, Min(0f)] private float showDelaySeconds = 0.8f;
        private CombatController controller;
        private ICombatRewardSource rewardSource;
        private Coroutine waitTimerCoroutine;

        public event Action<int> GoldClaimed;
        public event Action<CardData> CardClaimed;
        public event Action<CombatResult> ContinueRequested;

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
            this.Unbind();
            if (this.panel == null || this.titleText == null || this.rewardView == null
                || this.exitButton == null || this.exitLabel == null)
            {
                Debug.LogWarning("CombatResultView: panel, titleText, rewardView, exitButton or exitLabel is not assigned.", this);
                return;
            }
            this.controller = controller;
            this.panel.SetActive(false);
            this.exitButton.interactable = true;

            this.exitButton.onClick.AddListener(this.OnExitClicked);
            this.rewardView.GoldClaimed += this.OnRewardGoldClaimed;
            this.rewardView.CardClaimed += this.OnRewardCardClaimed;
            this.rewardView.StateChanged += this.RefreshExitLabel;
            this.controller.CombatEnded += this.OnCombatEnded;

            if (this.controller.Phase == CombatPhase.Ended)
            {
                this.ShowResult(this.controller.Result);
            }
        }

        public override void Unbind()
        {
            if (this.waitTimerCoroutine != null)
            {
                this.StopCoroutine(this.waitTimerCoroutine);
                this.waitTimerCoroutine = null;
            }
            if (this.exitButton != null)
            {
                this.exitButton.onClick.RemoveListener(this.OnExitClicked);
            }
            if (this.rewardView != null)
            {
                this.rewardView.GoldClaimed -= this.OnRewardGoldClaimed;
                this.rewardView.CardClaimed -= this.OnRewardCardClaimed;
                this.rewardView.StateChanged -= this.RefreshExitLabel;
            }
            if (this.controller != null)
            {
                this.controller.CombatEnded -= this.OnCombatEnded;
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
            this.titleText.text = TextTable.Get(GetTitleKey(result));
            if (result == CombatResult.Victory)
            {
                CombatReward reward = null;
                if (this.rewardSource != null)
                {
                    reward = this.rewardSource.GetReward(this.controller);
                }
                this.rewardView.Show(reward);
            }
            else
            {
                this.rewardView.Hide();
            }
            this.RefreshExitLabel();
        }

        //"Skip" warns the player
        private void RefreshExitLabel()
        {
            if (this.controller == null)
            {
                return;
            }
            bool skip = this.controller.Result == CombatResult.Victory && this.rewardView.HasUnclaimedRewards;
            this.exitLabel.text = TextTable.Get(skip ? SkipLabelKey : ContinueLabelKey);
        }

        private void OnExitClicked()
        {
            if (this.controller == null)
            {
                return;
            }
            CombatResult result = this.controller.Result;
            this.exitButton.interactable = false;
            this.rewardView.Hide();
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
    }
}
