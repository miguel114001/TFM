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
        private readonly IReadOnlyList<CombatEnemy> enemies;
        private readonly IReadOnlyList<CombatCharacter> enemyCharacters;
        private readonly RandomStream randomStream;
        private CombatPhase phase = CombatPhase.NotStarted;
        private int turnNumber;
        private int currentEnergy;

        private readonly IEnemyActionSource enemyActionSource;
        //Llistat que reben els enemics amb instancies del jugador (per casos on pugui haber més d'un personatge tot i que ara nomes hi hagi 1)
        private readonly IReadOnlyList<ICharacter> playerInstances;
        private CombatResult combatResult = CombatResult.None;
        private int enemyTurnIndex = 0;
        private readonly IReadOnlyList<ICombatRelic> relics;
        private readonly RelicCombatContext relicContext;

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
        public PlayerCharacterData PlayerData => this.playerData;
        //The enemies of this combat. It is the controller's own copy of the list given to the constructor
        public IReadOnlyList<CombatEnemy> Enemies => this.enemies;
        public CombatResult Result => this.combatResult;
        public IReadOnlyList<ICombatRelic> Relics => this.relics;
        
        //The enemy that acts next in the enemy turn. Null if it is not the enemy turn or nobody is left to act.
        public CombatEnemy NextEnemyToAct
        {
            get
            {
                if (this.phase != CombatPhase.EnemyTurn)
                {
                    return null;
                }
                int index = FindNextActingIndex();
                if (index < 0)
                {
                    return null;
                }
                return this.enemies[index];
            }
        }

        public event Action<CombatEnemy, EnemyActionData> EnemyActionExecuted;
        public event Action<CombatResult> CombatEnded;
        public event Action EnergyChanged;
        public event Action<CombatPhase> PhaseChanged;
        public event Action<ICombatRelic> RelicTriggered;

        //Creates the controller of one combat. The combat does not start until "StartCombat" is called
        public CombatController(PlayerCharacterData playerData, CombatCharacter playerCharacter, IReadOnlyList<CombatEnemy> enemies, CombatDeck deck, RandomStream randomStream, IEnemyActionSource enemyActionSource, IReadOnlyList<ICombatRelic> relics = null)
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
            if (enemyActionSource == null)
            {
                throw new ArgumentNullException(nameof(enemyActionSource));
            }
            var enemyList = new List<CombatEnemy>(enemies.Count);
            var characterList = new List<CombatCharacter>(enemies.Count);
            foreach(CombatEnemy enemy in enemies)
            {
                if(enemy == null)
                {
                    throw new ArgumentException("The enemies list contains a null element.", nameof(enemies));
                }
                enemyList.Add(enemy);
                characterList.Add(enemy.Character);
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
            this.enemies = enemyList;
            this.enemyCharacters = characterList;
            this.randomStream = randomStream;
            this.enemyActionSource = enemyActionSource;
            this.playerInstances = new List<ICharacter> { playerCharacter };
            var relicList = new List<ICombatRelic>();
            if(relics != null)
            {
                foreach(ICombatRelic relic in relics)
                {
                    if(relic == null)
                    {
                        throw new ArgumentException("The relics list contains a null element.", nameof(relics));
                    }
                    relicList.Add(relic);
                }
            }
            this.relics = relicList;
            this.relicContext = new RelicCombatContext(playerCharacter, characterList);
        }

        public void StartCombat()
        {
            if (this.phase != CombatPhase.NotStarted)
            {
                Debug.LogWarning($"Cannot start the combat in phase {this.phase}.");
                return;
            }
            TriggerCombatStartRelics();
            StartPlayerTurn();
            CheckCombatEnd();
        }

        //Starts a player turn: phase, turn number, turn-start effects, energy and draw.
        //The enemies prepare their actions last, so their intents are ready when the player can act (first turn included)
        private void StartPlayerTurn()
        {
            this.phase = CombatPhase.PlayerTurn;
            this.turnNumber++;
            this.playerCharacter.OnTurnStart();
            int lastEnergyValue = this.currentEnergy;
            this.currentEnergy = this.MaxEnergy;
            if(lastEnergyValue != this.currentEnergy)
            {
                EnergyChanged?.Invoke();
            }
            this.playerDeck.DrawCards(this.playerData.TurnCardDrawAmount);
            PrepareEnemyActions();
            PhaseChanged?.Invoke(this.phase);
        }

        private void PrepareEnemyActions()
        {
            foreach (CombatEnemy enemy in this.enemies)
            {
                if (!enemy.Character.IsAlive)
                {
                    enemy.ClearPreparedAction();
                    continue;
                }
                var context = new EnemyActionContext(enemy, this.playerCharacter, this.enemies, this.turnNumber);
                EnemyActionData action = this.enemyActionSource.ChooseAction(context);
                if (action == null)
                {
                    enemy.ClearPreparedAction();
                }
                else
                {
                    enemy.PrepareAction(action);
                }
            }
        }

        //Ends the player turn and plays the whole enemy turn at once. A presenter that wants to show
        //the enemy actions one by one calls BeginEnemyTurn and AdvanceEnemyTurn itself instead.
        public void EndPlayerTurn()
        {
            if (!BeginEnemyTurn())
            {
                return;
            }
            while (this.phase == CombatPhase.EnemyTurn)
            {
                AdvanceEnemyTurn();
            }
        }

        //Does one step of the enemy turn: the next enemy with a prepared action acts
        public void AdvanceEnemyTurn()
        {
            if (this.phase != CombatPhase.EnemyTurn)
            {
                Debug.LogWarning($"Cannot advance the enemy turn in phase {this.phase}.");
                return;
            }
            int index = FindNextActingIndex();
            if (index >= 0)
            {
                CombatEnemy enemy = this.enemies[index];
                EnemyActionData action = enemy.PreparedAction;
                this.enemyTurnIndex = index + 1;
                EffectExecutor.Execute(action, enemy.Character, this.playerCharacter, this.playerInstances, this.enemyCharacters, this.randomStream);
                enemy.ClearPreparedAction();
                EnemyActionExecuted?.Invoke(enemy, action);
                CheckCombatEnd();
                return;
            }
            foreach(CombatEnemy enemy in this.enemies)
            {
                enemy.Character.OnTurnEnd();
            }
            this.playerCharacter.OnTurnEnd();
            if (CheckCombatEnd())
            {
                return;
            }
            StartPlayerTurn();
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
            if (!CanSpendEnergy(amount))
            {
                return false;
            }

            this.currentEnergy -= amount;
            if(amount > 0)
            {
                EnergyChanged?.Invoke();
            }
            
            return true;
        }
        //Tries to play a card from the hand. All checks are done first, so a rejected play changes nothing
        //Order of checks: combat ended, player turn, card in hand, energy, selected enemy (only if the card requires one).
        //On success it spends the energy, executes the card's effects and moves the card to the discard pile.
        public PlayCardResult TryPlayCard(CardInstance card, CombatCharacter selectedEnemy)
        {
            if (this.phase == CombatPhase.Ended)
            {
                return PlayCardResult.CombatEnded;
            }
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
            if (!CanSpendEnergy(card.CardCost))
            {
                return PlayCardResult.NotEnoughEnergy;
            }
            if (card.RequiresSelection)
            {
                if(selectedEnemy == null)
                {
                    return PlayCardResult.SelectionRequired;
                }
                if(!IsEnemy(selectedEnemy) || !selectedEnemy.IsAlive)
                {
                   return PlayCardResult.InvalidTarget;
                }
            }

            PlayCardResult playResult = PlayCard(card, selectedEnemy);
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
            EffectExecutor.Execute(card, this.playerCharacter, target, this.enemyCharacters, this.randomStream);
            TriggerCardPlayedRelics(card);
            this.playerDeck.DiscardCard(card);
            //The card is played and paid even if it ends the combat, so the result stays Played
            CheckCombatEnd();
            return PlayCardResult.Played;
        }

        private bool IsEnemy(CombatCharacter character)
        {
            for (int i = 0; i < this.enemyCharacters.Count; i++)
            {
                if (ReferenceEquals(this.enemyCharacters[i], character))
                {
                    return true;
                }
            }
            return false;
        }

        //Ends the combat once: later calls do nothing, so CombatEnded is raised a single time
        private void EndCombat(CombatResult result)
        {
            if(this.phase == CombatPhase.Ended)
            {
                return;
            }
            this.phase = CombatPhase.Ended;
            this.combatResult = result;
            //Nobody keeps an intent once the combat is over. The listeners of PreparedActionChanged already see the phase Ended
            foreach (CombatEnemy enemy in this.enemies)
            {
                enemy.ClearPreparedAction();
            }
            PhaseChanged?.Invoke(CombatPhase.Ended);
            CombatEnded?.Invoke(result);
        }

        //Ends the combat if it has to end. The defeat is checked first, so if both sides die at once the player loses
        private bool CheckCombatEnd()
        {
            if(this.phase == CombatPhase.Ended)
            {
                return true;
            }
            if (!this.playerCharacter.IsAlive)
            {
                EndCombat(CombatResult.Defeat);
                return true;
            }
            if(!this.AnyEnemyAlive())
            {
                EndCombat(CombatResult.Victory);
                return true;
            }
            return false;
        }
        private bool AnyEnemyAlive()
        {
            bool anyAlive = false;
            foreach (CombatCharacter enemy in this.enemyCharacters)
            {
                if (enemy.IsAlive)
                {
                    anyAlive = true;
                    break;
                }
            }
            return anyAlive;
        }

        //Starts the enemy turn: discards the hand, changes the phase and runs the turn-start effects of the living enemies.
        public bool BeginEnemyTurn()
        {
            if (this.phase != CombatPhase.PlayerTurn)
            {
                Debug.LogWarning($"Cannot end the player turn in phase {this.phase}.");
                return false;
            }
            this.playerDeck.DiscardHand();
            this.playerCharacter.BeginStatusDeferral();
            this.phase = CombatPhase.EnemyTurn;
            this.enemyTurnIndex = 0;

            foreach (CombatEnemy enemy in this.enemies)
            {
                if (enemy.Character.IsAlive)
                {
                    enemy.Character.OnTurnStart();
                    enemy.Character.BeginStatusDeferral();
                }
            }
            if (this.CheckCombatEnd())
            {
                return true;
            }
            PhaseChanged?.Invoke(this.phase);
            return true;
        }

        //Index of the first living enemy with a prepared action
        private int FindNextActingIndex()
        {
            for (int i = this.enemyTurnIndex; i < this.enemies.Count; i++)
            {
                CombatEnemy enemy = this.enemies[i];
                if (enemy.Character.IsAlive && enemy.PreparedAction != null)
                {
                    return i;
                }
            }
            return -1;
        }
        private void TriggerCombatStartRelics()
        {
            foreach(ICombatRelic relic in this.relics)
            {
                if(relic.OnCombatStart(this.relicContext))
                {
                    RelicTriggered?.Invoke(relic);
                }
            }
        }
        private void TriggerCardPlayedRelics(CardInstance card)
        {
            foreach(ICombatRelic relic in this.relics)
            {
                if(relic.OnCardPlayed(this.relicContext, card))
                {
                    RelicTriggered?.Invoke(relic);
                }
            }
        }
    }
}
