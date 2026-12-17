using AnadaEterna.Core;
using AnadaEterna.MapGeneration;
using AnadaEterna.Run;
using AnadaEterna.Combat;
using AnadaEterna.Cards;
using UnityEngine;
using System.Collections.Generic;

namespace AnadaEterna.UI
{
    public class MapSceneController : MonoBehaviour
    {
        [SerializeField] private RunConfigData runConfig;
        [SerializeField] private MapScreen mapScreen;
        [SerializeField] private MapMessageView messageView;
        [SerializeField] private RunEndView endView;
        [SerializeField] private RunHudView hud;
        [SerializeField] private SibylView sibylView;
        [SerializeField] private int debugSeed;
        [SerializeField] private RestView restView;
        [SerializeField] private ShopView shopView;
        [SerializeField] private EventView eventView;


        private const string encounterSampleContext = "encounter-sample";
        private const int encounterSampleCount = 10;

        private void OnEnable()
        {
            this.mapScreen.NodeChosen += OnNodeChosen;
            this.endView.NewRunRequested += OnNewRunRequested;
            this.sibylView.SingRequested += OnSingRequested;
            this.restView.RestChosen += OnRestChosen;
            this.restView.CardRemovalChosen += OnCardRemovalChosen;
            this.shopView.CardPurchaseRequested += OnCardPurchaseRequested;
            this.shopView.RemovalRequested += OnCardRemovalRequested;
            this.shopView.LeaveRequested += OnShopLeaveRequested;
            this.eventView.OptionChosen += OnEventOptionChosen;
            this.eventView.ContinueRequested += OnEventContinueRequested;
            this.endView.MainMenuRequested += OnMainMenuRequested;
        }
        private void OnDisable()
        {
            if (this.mapScreen != null) 
            { 
                this.mapScreen.NodeChosen -= OnNodeChosen; 
            }
            if (this.endView != null) 
            { 
                this.endView.NewRunRequested -= OnNewRunRequested; 
                this.endView.MainMenuRequested -= OnMainMenuRequested;
            }
            if (this.sibylView != null) 
            { 
                this.sibylView.SingRequested -= OnSingRequested; 
            }
            if (this.restView != null)
            {
                this.restView.RestChosen -= OnRestChosen;
                this.restView.CardRemovalChosen -= OnCardRemovalChosen;
            }
            if (this.shopView != null)
            {
                this.shopView.CardPurchaseRequested -= OnCardPurchaseRequested;
                this.shopView.RemovalRequested -= OnCardRemovalRequested;
                this.shopView.LeaveRequested -= OnShopLeaveRequested;
            }
            if (this.eventView != null)
            {
                this.eventView.OptionChosen -= OnEventOptionChosen;
                this.eventView.ContinueRequested -= OnEventContinueRequested;
            }
        }
        private void Start()
        {
            if (!RunSession.HasRun)
            {
                RunSeed seed = ResolveSeed();
                RunState newState = RunState.Create(this.runConfig, seed);
                RunSession.Begin(newState);
                Debug.Log($"New run · seed {seed.Value} · {newState.Deck.Count} cards · {newState.CurrentHealth} HP", this);
            }

            RunState state = RunSession.Current;
            this.mapScreen.Show(state.Progress, state.IsTypeVisible);
            this.hud.Show(state);
            this.sibylView.Show(state);
            if (state.IsOver)
            {
                this.endView.Show(state);
            }
        }

        private RunSeed ResolveSeed()
        {
            int seedValue = this.debugSeed;
            if (seedValue == 0)
            {
                seedValue = Random.Range(int.MinValue, int.MaxValue);
                if (seedValue == 0)
                {
                    seedValue = 1;
                }
            }
            return new RunSeed(seedValue);
        }

        private void RefreshRunViews(RunState state)
        {
            this.hud.Show(state);
            this.sibylView.Show(state);
            this.mapScreen.Refresh();
        }

        private void OnNodeChosen(MapNode node)
        {
            RunState state = RunSession.Current;
            if (state == null)
            {
                Debug.LogWarning("MapSceneController: no current run.", this);
                return;
            }
            if (state.IsOver)
            {
                return;
            }
            state.Progress.MoveTo(node);
            this.sibylView.Show(state);

            switch (node.Type.Category)
            {
                case NodeCategory.Combat:
                case NodeCategory.Elite:
                case NodeCategory.Boss:
                    CombatRequest request = state.StartCombat(node.Type.Category);
                    List<string> enemyNames = new List<string>(request.Enemies.Count);
                    foreach (EnemyData enemy in request.Enemies)
                    {
                        enemyNames.Add(enemy != null ? enemy.name : "null");
                    }
                    Debug.Log($"Encounter ({node.Type.Category}): {state.LastEncounter.name} [{string.Join(", ", enemyNames)}]", this);
                    RunScenes.LoadCombat();
                    break;
                case NodeCategory.Rest:
                    this.restView.Show(state);
                    break;
                case NodeCategory.Shop:
                    state.OpenShop();
                    this.shopView.Show(state);
                    break;
                case NodeCategory.Event:
                    EventData opened = state.OpenEvent();
                    Debug.Log($"Event: {opened.name}", this);
                    this.eventView.Show(state);
                    break;
                default:
                    Debug.LogWarning($"Node type {node.Type.Category} is not implemented yet.", this);
                    break;
            }
        }

        private void OnSingRequested(SibylPayment payment)
        {
            RunState state = RunSession.Current;
            if (state == null || !state.CanSingSibyl(payment))
            {
                return;
            }

            int floors = state.SingSibyl(payment);
            RefreshRunViews(state);
            this.messageView.Show($"{TextTable.Get("ui.sibyl.message")}: {floors} {TextTable.Get("ui.sibyl.floors")}");
        }

        [ContextMenu("Debug: sample encounters")]
        private void SampleEncounters()
        {
            if (this.runConfig == null)
            {
                Debug.LogWarning("MapSceneController: no run config assigned.", this);
                return;
            }

            LogEncounterSample("Normal", this.runConfig.NormalEncounters);
            LogEncounterSample("Elite", this.runConfig.EliteEncounters);
            LogEncounterSample("Boss", this.runConfig.BossEncounters);
        }

        private void LogEncounterSample(string label, EncounterPoolData pool)
        {
            if (pool == null)
            {
                Debug.LogWarning($"{label}: no encounter pool assigned.", this);
                return;
            }

            RandomStream stream = new RunSeed(1).CreateStream(encounterSampleContext, 0);
            string[] names = new string[encounterSampleCount];
            EncounterData previous = null;
            for (int i = 0; i < encounterSampleCount; i++)
            {
                previous = pool.Pick(stream, previous);
                names[i] = previous != null ? previous.name : "null";
            }

            Debug.Log($"{label}: {string.Join(", ", names)}", this);
        }
        private void OnNewRunRequested()
        {
            RunSession.End();
            RunScenes.LoadMap();
        }
        private void OnRestChosen()
        {
            RunState state = RunSession.Current;
            if (state == null)
            {
                return;
            }
            int healed = state.Rest();
            this.restView.Hide();
            RefreshRunViews(state);
            this.messageView.Show($"{TextTable.Get("ui.rest.message")}: +{healed} {TextTable.Get("ui.run.health")}");
        }
        private void OnCardRemovalChosen(int index)
        {
            RunState state = RunSession.Current;
            if (state == null || !state.CanRemoveCard(index))
            {
                return;
            }
            CardData removed = state.RemoveCard(index);
            this.restView.Hide();
            RefreshRunViews(state);
            this.messageView.Show($"{TextTable.Get("ui.rest.removed")}: {CardTextFormatter.GetName(removed)}");
        }
        private void OnCardPurchaseRequested(int offerIndex)
        {
            RunState state = RunSession.Current;
            if (state == null || !state.CanBuyCard(offerIndex))
            {
                return;
            }
            CardData purchased = state.BuyCard(offerIndex);
            this.shopView.Refresh(state);
            RefreshRunViews(state);
            this.messageView.Show($"{TextTable.Get("ui.shop.purchased")}: {CardTextFormatter.GetName(purchased)}");
        }
        private void OnCardRemovalRequested(int deckIndex)
        {
            RunState state = RunSession.Current;
            if (state == null || !state.CanBuyRemoval() || !state.CanRemoveCard(deckIndex))
            {
                return;
            }
            CardData removed = state.BuyRemoval(deckIndex);
            this.shopView.Refresh(state);
            RefreshRunViews(state);
            this.messageView.Show($"{TextTable.Get("ui.shop.removed")}: {CardTextFormatter.GetName(removed)}");
        }
        private void OnShopLeaveRequested()
        {
            RunState state = RunSession.Current;
            if (state == null || state.CurrentShop == null)
            {
                return;
            }
            state.CloseShop();
            this.shopView.Hide();
            RefreshRunViews(state);
        }
        private void OnEventOptionChosen(int optionIndex)
        {
            RunState state = RunSession.Current;
            if (state == null || !state.CanChooseEventOption(optionIndex))
            {
                return;
            }
            EventResolution resolution = state.ChooseEventOption(optionIndex);
            this.eventView.ShowResult(resolution);
            RefreshRunViews(state);
        }
        private void OnEventContinueRequested()
        {
            RunState state = RunSession.Current;
            if (state == null || state.CurrentEvent == null || !state.IsEventResolved)
            {
                return;
            }
            state.CloseEvent();
            this.eventView.Hide();
            RefreshRunViews(state);
        }
        private void OnMainMenuRequested()
        {
            RunSession.End();
            RunScenes.LoadMenu();
        }
    }
}
