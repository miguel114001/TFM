using System.Collections.Generic;
using AnadaEterna.Core;
using UnityEngine;

namespace AnadaEterna.Combat
{
    public class CombatTestBench : MonoBehaviour
    {
        [SerializeField] private PlayerCharacterData playerData;
        [SerializeField] private PlayerCharacterData victoryPlayerData;
        [SerializeField] private List<EnemyData> enemyDataList = new List<EnemyData>();
        [SerializeField] private int runSeedValue;
        [SerializeField, Min(0)] private int combatIndex;

        private const int maxAutoTurns = 50;

        [ContextMenu("Play Full Combat (Victory)")]
        private void PlayFullCombatVictory()
        {
            RunFullCombat(this.victoryPlayerData, true, CombatResult.Victory);
        }

        [ContextMenu("Play Full Combat (Defeat)")]
        private void PlayFullCombatDefeat()
        {
            RunFullCombat(this.playerData, false, CombatResult.Defeat);
        }

        private void RunFullCombat(PlayerCharacterData data, bool playCards, CombatResult expected)
        {
            RunSeed seed = ResolveSeed();
            CombatController autoController = CreateController(data, seed);
            if (autoController == null)
            {
                return;
            }

            Debug.Log(CombatAutoPlayer.Play(autoController, playCards, maxAutoTurns));

            string got = autoController.Phase == CombatPhase.Ended ? autoController.Result.ToString() : "Turn limit reached";
            string detail = $"Full combat ({(playCards ? "greedy" : "passive")}): got {got}, expected {expected}";
            if (autoController.Result == expected)
            {
                Debug.Log($"OK   {detail}");
            }
            else
            {
                Debug.LogError($"FAIL {detail}");
            }
        }

        //A value of 0 generates a new seed. UnityEngine.Random only picks the seed, it never plays.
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

        //Returns a combat that has not started, or null with a warning if the setup is not valid.
        private CombatController CreateController(PlayerCharacterData data, RunSeed seed)
        {
            if (data == null)
            {
                Debug.LogWarning("CombatTestBench: the player data needed by this menu is not assigned.", this);
                return null;
            }
            if (this.enemyDataList == null)
            {
                Debug.LogWarning("CombatTestBench: the enemy list is null.", this);
                return null;
            }
            foreach (EnemyData enemyData in this.enemyDataList)
            {
                if (enemyData == null)
                {
                    Debug.LogWarning("CombatTestBench: the enemy list has an empty slot.", this);
                    return null;
                }
            }
            return CombatSetup.Create(data, this.enemyDataList, seed, this.combatIndex, new CycleEnemyActionSource());
        }
    }
}
