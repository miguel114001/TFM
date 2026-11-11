using System.Collections.Generic;
using AnadaEterna.Cards;
using AnadaEterna.Combat;
using UnityEngine;
using AnadaEterna.Core;
using AnadaEterna.EnemyAI;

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

        void Start()
        {
            if(this.screen == null)
            {
                Debug.LogWarning("SCREEN IS NULL", this);
                return;
            }
            if(this.resultView == null)
            {
                Debug.LogWarning("RESULT VIEW IS NULL", this);
                return;
            }
            if(this.playerData == null)
            {
                Debug.LogWarning("PLAYER DATA IS NULL", this);
                return;
            }
            if(this.enemyDataList == null)
            {
                Debug.LogWarning("ENEMY DATA LIST IS NULL", this);
                return;
            }
            for(int i = 0; i < this.enemyDataList.Count; i++)
            {
                if(this.enemyDataList[i] == null)
                {
                    Debug.LogWarning($"ENEMY DATA LIST HAS AN EMPTY SLOT AT INDEX {i}", this);
                    return;
                }
            }

            RunSeed seed = ResolveSeed();
            CombatController controller = null;
            if (this.useUtilityAI)
            {
               var utilitySource = new UtilityEnemyActionSource(seed, this.combatIndex, new CycleEnemyActionSource());
                utilitySource.LogDecisions = this.logAIDecisions;
                controller = CombatSetup.Create(this.playerData, this.enemyDataList, seed, this.combatIndex, utilitySource);
            }
            else
            {
                controller = CombatSetup.Create(this.playerData, this.enemyDataList, seed, this.combatIndex, new CycleEnemyActionSource());
            }
            
            this.resultView.SetRewardSource(new StandardCombatRewardSource(seed, this.combatIndex));
            this.resultView.GoldClaimed += this.OnGoldClaimed;
            this.resultView.CardClaimed += this.OnCardClaimed;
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
