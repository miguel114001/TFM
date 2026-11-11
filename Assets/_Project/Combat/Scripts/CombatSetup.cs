using UnityEngine;
using System;
using System.Collections.Generic;
using AnadaEterna.Core;
using AnadaEterna.Cards;

namespace AnadaEterna.Combat
{
    public static class CombatSetup
    {
        private const string shuffleStreamContext = "shuffle";
        private const string combatStreamContext = "combat";
        //Public because StandardCombatRewardSource draws the reward cards from this context
        public const string RewardContext = "reward";
        public const string AiContext = "ai";

        //Builds a combat that has not started. It does not call StartCombat: whoever uses it must subscribe to the events first,
        //because with no enemies the victory is raised inside StartCombat.
        //The shuffle and the combat effects use two different streams, so a random target never changes the order of the deck.
        public static CombatController Create(PlayerCharacterData playerData, IReadOnlyList<EnemyData> enemyDataList, RunSeed runSeed, int combatIndex, IEnemyActionSource enemyActionSource)
        {
            if(playerData == null)
            {
                throw new ArgumentNullException(nameof(playerData));
            }
            if(enemyDataList == null)
            {
                throw new ArgumentNullException(nameof(enemyDataList));
            }
            if(combatIndex < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(combatIndex), combatIndex, "Index out of range");
            }
            if(enemyActionSource == null)
            {
                throw new ArgumentNullException(nameof(enemyActionSource));
            }

            //The enemies go first, so a null element is found before the deck can log anything
            var enemies = new List<CombatEnemy>(enemyDataList.Count);
            foreach(EnemyData enemyData in enemyDataList)
            {
                if(enemyData == null)
                {
                    throw new ArgumentException("The enemy data list contains a null element.", nameof(enemyDataList));
                }
                enemies.Add(new CombatEnemy(enemyData));
            }

            CombatCharacter playerCharacter = new CombatCharacter(playerData.MaxHealth);
            //Built only once: a missing starter deck logs its warning here
            Deck deck = new Deck(playerData.StarterDeck);
            CombatDeck combatDeck = new CombatDeck(deck, runSeed.CreateStream(shuffleStreamContext, combatIndex));
            RandomStream combatStream = runSeed.CreateStream(combatStreamContext, combatIndex);

            return new CombatController(playerData, playerCharacter, enemies, combatDeck, combatStream, enemyActionSource);
        }
    }
}
