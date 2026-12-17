using AnadaEterna.Cards;
using AnadaEterna.Combat;
using AnadaEterna.EnemyAI;
using AnadaEterna.Run;
using UnityEngine;

namespace AnadaEterna.UI
{
    public class CombatSceneController : MonoBehaviour
    {
        [SerializeField] private CombatScreen screen;
        [SerializeField] private CombatResultView resultView;
        [SerializeField] private bool logAIDecisions = false;
        private CombatRequest request;
        private CombatController controller;
        private int goldClaimed;
        private CardData cardClaimed;
        private bool subscribed;
        private bool relicClaimed;

        private void Start()
        {
            RunState state = RunSession.Current;
            if(state == null || !state.HasPendingCombat)
            {
                return;
            }
            if(this.screen == null || this.resultView == null)
            {
                Debug.LogWarning("Combat screen or combat result view not assigned");
                return;
            }
            this.request = state.PendingCombat;
            var source = new UtilityEnemyActionSource(this.request.Seed, this.request.CombatIndex, new CycleEnemyActionSource());
            source.LogDecisions = this.logAIDecisions;
            this.controller = CombatSetup.Create(this.request, source);
            if(this.request.Kind == CombatKind.Boss)
            {
                //boss acaba partida, no dona recompensa
                this.resultView.SetRewardSource(null);
            }
            else
            {
                this.resultView.SetRewardSource(new StandardCombatRewardSource(this.request.Seed, this.request.CombatIndex));
                this.resultView.SetRelicReward(state.PendingRelicReward);
            }
            this.resultView.GoldClaimed += OnGoldClaimed;
            this.resultView.CardClaimed += OnCardClaimed;
            this.resultView.ContinueRequested += OnContinueRequested;
            this.resultView.RelicClaimed += OnRelicClaimed;
            this.subscribed = true;
            this.screen.Begin(this.controller);
            Debug.Log($"Combat started from run: {this.request.Kind}, index {this.request.CombatIndex}, HP {this.request.CurrentHealth}/{this.request.MaxHealth}, {this.request.Deck.Count} cards, relic reward {state.PendingRelicReward?.name ?? "none"}", this);
        }

        private void OnGoldClaimed(int gold)
        {
            this.goldClaimed += gold;
        }
        private void OnCardClaimed(CardData card)
        {
            this.cardClaimed = card;
        }
        private void OnContinueRequested(CombatResult result)
        {
            RunState state = RunSession.Current;
            if(state == null)
            {
                Debug.LogWarning("continue requested with state null");
                RunScenes.LoadMap();
                return;
            }
            var outcome = new CombatOutcome(result, this.controller.PlayerCharacter.CurrentHealth, this.goldClaimed, this.cardClaimed, this.relicClaimed);
            state.ApplyCombatOutcome(outcome);
            if (state.IsOver)
            {
                Debug.Log($"Run over: {state.Result}", this);
            }
            else
            {
                Debug.Log($"Outcome applied: HP {state.CurrentHealth}/{state.MaxHealth} · Gold {state.Gold} · Deck {state.Deck.Count} cards", this);
            }
            RunScenes.LoadMap();
        }
        private void OnDestroy()
        {
            if (this.subscribed && this.resultView != null)
            {
                this.resultView.GoldClaimed -= OnGoldClaimed;
                this.resultView.CardClaimed -= OnCardClaimed;
                this.resultView.ContinueRequested -= OnContinueRequested;
                this.resultView.RelicClaimed -= OnRelicClaimed;
            }
        }
        private void OnRelicClaimed(RelicData relic)
        {
            this.relicClaimed = true;
        }
    }
}
