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

        public static CombatController Create(PlayerCharacterData playerData, IReadOnlyList<EnemyData> enemyDataList, RunSeed runSeed, int combatIndex, IEnemyActionSource enemyActionSource)
        {
            return Create(CombatRequest.ForNewCharacter(playerData, enemyDataList, runSeed, combatIndex), enemyActionSource);
        }


        public static CombatController Create(CombatRequest request, IEnemyActionSource enemyActionSource)
        {
            if(request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            if(enemyActionSource == null)
            {
                throw new ArgumentNullException(nameof(enemyActionSource));
            }
            var enemies = new List<CombatEnemy>(request.Enemies.Count);
            foreach(EnemyData enemyData in request.Enemies)
            {
                enemies.Add(new CombatEnemy(enemyData));
            }
            CombatCharacter playerCharacter = new CombatCharacter(request.MaxHealth, request.CurrentHealth);
            Deck deck = new Deck();
            foreach(CardData card in request.Deck)
            {
                deck.AddCard(card);
            }
            CombatDeck combatDeck = new CombatDeck(deck, request.Seed.CreateStream(shuffleStreamContext, request.CombatIndex));
            RandomStream combatStream = request.Seed.CreateStream(combatStreamContext, request.CombatIndex);
            return new CombatController(request.Player, playerCharacter, enemies, combatDeck, combatStream, enemyActionSource, request.Relics);
        }
    }
}
