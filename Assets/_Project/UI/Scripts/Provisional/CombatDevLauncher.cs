using System.Collections.Generic;
using AnadaEterna.Cards;
using AnadaEterna.Combat;
using UnityEngine;
using AnadaEterna.Core;
using AnadaEterna.EnemyAI;
using AnadaEterna.Run;

namespace AnadaEterna.UI
{
    public class CombatDevLauncher : MonoBehaviour
    {
        [SerializeField] private CombatScreen screen;
        [SerializeField] private CombatResultView resultView;
        [SerializeField] private PlayerCharacterData playerData;
        [SerializeField] private List<EnemyData> enemyDataList = new List<EnemyData>();
        [SerializeField] private int runSeedValue;
        [SerializeField, Min(0)] private int combatIndex;
        [SerializeField] private bool useUtilityAI = true;
        [SerializeField] private bool logAIDecisions = false;
        [SerializeField] private CombatKind combatKind = CombatKind.Normal;
        [SerializeField] private List<RelicData> relics = new List<RelicData>();
        [SerializeField] private RelicData relicReward;

        void Start()
        {
            if(RunSession.Current != null && RunSession.Current.HasPendingCombat)
            {
                //Si hay partida en curso el combate lo gestiona CombatSceneController
                return;
            }
            if(this.screen == null)
            {
                Debug.LogWarning("CombatDevLauncher: screen is not assigned.", this);
                return;
            }
            if(this.resultView == null)
            {
                Debug.LogWarning("CombatDevLauncher: result view is not assigned.", this);
                return;
            }
            if(this.playerData == null)
            {
                Debug.LogWarning("CombatDevLauncher: player data is not assigned.", this);
                return;
            }
            if(this.enemyDataList == null)
            {
                Debug.LogWarning("CombatDevLauncher: enemy data list is not assigned.", this);
                return;
            }
            for(int i = 0; i < this.enemyDataList.Count; i++)
            {
                if(this.enemyDataList[i] == null)
                {
                    Debug.LogWarning($"CombatDevLauncher: enemy data list has an empty slot at index {i}.", this);
                    return;
                }
            }
            if(this.relics == null)
            {
                Debug.LogWarning("CombatDevLauncher: relic list is not assigned.", this);
                return;
            }
            for(int i = 0; i < this.relics.Count; i++)
            {
                if(this.relics[i] == null)
                {
                    Debug.LogWarning($"CombatDevLauncher: relic list has an empty slot at index {i}.", this);
                    return;
                }
            }

            RunSeed seed = ResolveSeed();
            CombatRequest request = CombatRequest.ForNewCharacter(this.playerData, this.enemyDataList, seed, this.combatIndex, this.combatKind, this.relics);
            CombatController controller = null;
            if (this.useUtilityAI)
            {
                var utilitySource = new UtilityEnemyActionSource(seed, this.combatIndex, new CycleEnemyActionSource());
                utilitySource.LogDecisions = this.logAIDecisions;
                controller = CombatSetup.Create(request, utilitySource);
            }
            else
            {
                controller = CombatSetup.Create(request, new CycleEnemyActionSource());
            }

            if (this.combatKind == CombatKind.Boss)
            {
                this.resultView.SetRewardSource(null);
            }
            else
            {
                this.resultView.SetRewardSource(new StandardCombatRewardSource(seed, this.combatIndex));
            }
            this.resultView.SetRelicReward(this.combatKind == CombatKind.Boss ? null : this.relicReward);
            this.resultView.GoldClaimed += this.OnGoldClaimed;
            this.resultView.CardClaimed += this.OnCardClaimed;
            this.resultView.RelicClaimed += OnRelicClaimed;
            this.resultView.ContinueRequested += this.OnContinueRequested;
            this.screen.Begin(controller);
            Debug.Log($"Combat started: phase {controller.Phase}, turn {controller.TurnNumber}");
        }

        private void OnGoldClaimed(int gold)
        {
            Debug.Log($"Gold claimed: {gold}");
        }

        private void OnCardClaimed(CardData card)
        {
            Debug.Log($"Card claimed: {card.name}");
        }

        private void OnRelicClaimed(RelicData relic)
        {
            Debug.Log($"Relic claimed: {relic.name}");
        }

        private void OnContinueRequested(CombatResult result)
        {
            Debug.Log($"Continue requested: {result}");
        }

        private void OnDestroy()
        {
            if (this.resultView != null)
            {
                this.resultView.GoldClaimed -= this.OnGoldClaimed;
                this.resultView.CardClaimed -= this.OnCardClaimed;
                this.resultView.RelicClaimed -= OnRelicClaimed;
                this.resultView.ContinueRequested -= this.OnContinueRequested;
            }
        }

        private RunSeed ResolveSeed()
        {
            int seedValue = this.runSeedValue;
            if (seedValue == 0)
            {
                seedValue = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
                if (seedValue == 0)
                {
                    seedValue = 1;
                }
            }
            Debug.Log($"Run seed: {seedValue}");
            return new RunSeed(seedValue);
        }

    }
}
