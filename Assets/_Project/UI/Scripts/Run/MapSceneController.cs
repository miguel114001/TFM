using AnadaEterna.Core;
using AnadaEterna.MapGeneration;
using AnadaEterna.Run;
using AnadaEterna.Combat;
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
        [SerializeField] private int debugSeed;

        private const string encounterSampleContext = "encounter-sample";
        private const int encounterSampleCount = 10;

        private void OnEnable()
        {
            this.mapScreen.NodeChosen += OnNodeChosen;
            this.endView.NewRunRequested += OnNewRunRequested;
        }
        private void OnDisable()
        {
            this.mapScreen.NodeChosen -= OnNodeChosen;
            this.endView.NewRunRequested -= OnNewRunRequested;
        }
        private void Start()
        {
            if (!RunSession.HasRun)
            {
                RunSeed seed = this.ResolveSeed();
                RunState state = RunState.Create(this.runConfig, seed);
                RunSession.Begin(state);
                Debug.Log($"New run · seed {seed.Value} · {state.Deck.Count} cards · {state.CurrentHealth} HP", this);
            }

            this.mapScreen.Show(RunSession.Current.Progress);
            this.hud.Show(RunSession.Current);
            if (RunSession.Current.IsOver)
            {
                this.endView.Show(RunSession.Current);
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
                    int healed = state.Rest();
                    this.hud.Show(state);
                    this.messageView.Show($"{TextTable.Get("ui.rest.message")}: +{healed} {TextTable.Get("ui.run.health")}");
                    break;
                default:
                    Debug.LogWarning($"Node type {node.Type.Category} is not implemented yet.", this);
                    break;
            }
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
    }
}
