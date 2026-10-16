using System;
using System.Collections.Generic;
using AnadaEterna.Core;
using UnityEngine;
using AnadaEterna.Cards;

namespace AnadaEterna.Combat
{
    //Runs the turn flow of one combat: phase, turn number and the player's energy.
    public class CombatController
    {
        private readonly PlayerCharacterData playerData;
        private readonly CombatDeck playerDeck;
        private readonly CombatCharacter playerCharacter;
        private readonly IReadOnlyList<CombatCharacter> enemies;
        private readonly RandomStream randomStream;
        private CombatPhase phase = CombatPhase.NotStarted;
        private int turnNumber;
        private int currentEnergy;
        //Current phase of the combat
        public CombatPhase Phase => this.phase;
        //Number of the current turn: 0 before the combat starts, 1 during the first player turn
        public int TurnNumber => this.turnNumber;
        //Energy the player has left in the current turn
        public int CurrentEnergy => this.currentEnergy;
        //Energy the player recovers at the start of every turn
        public int MaxEnergy => this.playerData.TurnEnergyAmount;
        //The player's deck for this combat: draw pile, discard pile and hand
        public CombatDeck CombatDeck => this.playerDeck;
        //The player's character in this combat
        public CombatCharacter PlayerCharacter => this.playerCharacter;
        //The enemies of this combat. It is the controller's own copy of the list given to the constructor
        public IReadOnlyList<CombatCharacter> Enemies => this.enemies;

        //Creates the controller of one combat. The combat does not start until "StartCombat" is called
        public CombatController(PlayerCharacterData playerData, CombatCharacter playerCharacter, IReadOnlyList<CombatCharacter> enemies, CombatDeck deck, RandomStream randomStream)
        {
            if (playerData == null)
            {
                throw new ArgumentNullException(nameof(playerData));
            }
            if (playerCharacter == null)
            {
                throw new ArgumentNullException(nameof(playerCharacter));
            }
            if(enemies == null)
            {
                throw new ArgumentNullException(nameof(enemies));
            }
            foreach(CombatCharacter cc in enemies)
            {
                if(cc == null)
                {
                    throw new ArgumentException("The enemies list contains a null element.", nameof(enemies));
                }
            }
            if (deck == null)
            {
                throw new ArgumentNullException(nameof(deck));
            }
            if(randomStream == null)
            {
                throw new ArgumentNullException(nameof(randomStream));
            }

            this.playerData = playerData;
            this.playerDeck = deck;
            this.playerCharacter = playerCharacter;
            this.enemies = new List<CombatCharacter>(enemies);
            this.randomStream = randomStream;
        }

        public void StartCombat()
        {
            if (this.phase != CombatPhase.NotStarted)
            {
                Debug.LogWarning($"Cannot start the combat in phase {this.phase}.");
                return;
            }
            StartPlayerTurn();
        }

        //Ends the player's turn: discards the hand, runs the enemy turn and starts the next player turn
        private void StartPlayerTurn()
        {
            this.phase = CombatPhase.PlayerTurn;
            this.turnNumber++;
            this.playerCharacter.OnTurnStart();
            this.currentEnergy = this.MaxEnergy;
            this.playerDeck.DrawCards(this.playerData.TurnCardDrawAmount);
        }

        public void EndPlayerTurn()
        {
            if (this.phase != CombatPhase.PlayerTurn)
            {
                Debug.LogWarning($"Cannot end the player turn in phase {this.phase}.");
                return;
            }
            this.playerDeck.DiscardHand();
            this.phase = CombatPhase.EnemyTurn;
            RunEnemyTurn();
            StartPlayerTurn();
        }

        private void RunEnemyTurn()
        {
            //se llamara al OnTurnStart de cada enemigo vivo antes de las acciones
        }

        public bool CanSpendEnergy(int amount)
        {
            return this.phase == CombatPhase.PlayerTurn
                && amount >= 0
                && amount <= this.currentEnergy;
        }

        //Spends energy if the player has enough. A cost of 0 is always playable during the player turn.
        public bool TrySpendEnergy(int amount)
        {
            if (this.phase != CombatPhase.PlayerTurn)
            {
                Debug.LogWarning($"Cannot spend energy in phase {this.phase}.");
                return false;
            }
            if (amount < 0)
            {
                Debug.LogWarning($"Cannot spend a negative amount of energy: {amount}.");
                return false;
            }
            //Not enough energy is a normal rejection, so no warning
            if (!this.CanSpendEnergy(amount))
            {
                return false;
            }

            this.currentEnergy -= amount;
            return true;
        }
        //Tries to play a card from the hand. All checks are done first, so a rejected play changes nothing
        //Order of checks: phase, card in hand, energy, selected enemy (only if the card requires one).
        //On success it spends the energy, executes the card's effects and moves the card to the discard pile.
        public PlayCardResult TryPlayCard(CardInstance card, CombatCharacter selectedEnemy)
        {
            if(this.phase != CombatPhase.PlayerTurn)
            {
                return PlayCardResult.NotPlayerTurn;
            }
            if(card == null)
            {
                Debug.LogWarning("TryPlayCard: card is null");
                return PlayCardResult.CardNotInHand;
            }
            if (!this.playerDeck.IsInHand(card))
            {
                return PlayCardResult.CardNotInHand;
            }
            if (!this.CanSpendEnergy(card.CardCost))
            {
                return PlayCardResult.NotEnoughEnergy;
            }
            if (card.RequiresSelection)
            {
                if(selectedEnemy == null)
                {
                    return PlayCardResult.SelectionRequired;
                }
                if(!this.IsEnemy(selectedEnemy) || !selectedEnemy.IsAlive)
                {
                   return PlayCardResult.InvalidTarget;
                }
            }

            PlayCardResult playResult = this.PlayCard(card, selectedEnemy);
            return playResult;

        }

        private PlayCardResult PlayCard(CardInstance card, CombatCharacter selectedEnemy)
        {
            bool spendEnergyResult = TrySpendEnergy(card.CardCost);
            if (!spendEnergyResult)
            {
                //No hauria de passar pero per si de cas
                return PlayCardResult.NotEnoughEnergy;
            }
            CombatCharacter target = null;
            if (card.RequiresSelection)
            {
                target = selectedEnemy;
            }
            CardExecutor.Execute(card, this.playerCharacter, target, this.enemies, this.randomStream);
            this.playerDeck.DiscardCard(card);
            return PlayCardResult.Played;
        }

        private bool IsEnemy(CombatCharacter character)
        {
            for (int i = 0; i < this.enemies.Count; i++)
            {
                if (ReferenceEquals(this.enemies[i], character))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
