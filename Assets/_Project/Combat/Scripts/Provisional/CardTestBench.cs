using UnityEngine;
using AnadaEterna.Cards;
using AnadaEterna.Core;
using System.Collections.Generic;

namespace AnadaEterna.Combat
{ //PROVISIONAL: replaced by the real Combat system
    public class CardTestBench : MonoBehaviour
    {
        [SerializeField] private ProvisionalCharacter player;
        [SerializeField] private List<ProvisionalCharacter> enemies;
        [SerializeField] private ProvisionalCharacter selectedEnemy;
        [SerializeField] private CardData card;
        [SerializeField, Min(0)] private int energy = 3;


        public bool TryPlayCard(CardData cardToPlay)
        {
            if (cardToPlay == null)
            {
                Debug.LogWarning("Card to play is null.");
                return false;
            }

            if (player == null)
            {
                Debug.LogWarning("Player is not assigned.");
                return false;
            }

            if (cardToPlay.RequiresSelection && selectedEnemy == null)
            {
                Debug.LogWarning("Card requires a selected enemy, but none is selected.");
                return false;
            }

            if (cardToPlay.RequiresSelection && !selectedEnemy.IsAlive)
            {
                Debug.LogWarning("Selected enemy is dead.");
                return false;
            }

            if (energy < cardToPlay.CardCost)
            {
                Debug.LogWarning("Not enough energy to play the card.");
                return false;
            }

            var validEnemies = new List<ICharacter>();
            foreach (var enemy in enemies)
            {
                if (enemy != null)
                {
                    validEnemies.Add(enemy);
                }
            }

            energy -= cardToPlay.CardCost;
            CardExecutor.Execute(cardToPlay, player, selectedEnemy, validEnemies);

            if (selectedEnemy != null && !selectedEnemy.IsAlive)
            {
                selectedEnemy = null;
            }

            return true;
        }

        public bool TrySelectEnemy(ProvisionalCharacter enemy)
        {
            if (enemy == null)
            {
                Debug.LogWarning("Enemy to select is null.");
                return false;
            }

            if (!enemy.IsAlive)
            {
                Debug.LogWarning("Dead enemies cannot be selected.");
                return false;
            }

            selectedEnemy = enemy;
            return true;
        }

        [ContextMenu("Play Card")]
        private void PlayCard()
        {
            if (TryPlayCard(card))
            {
                Debug.Log($"Played '{CardTextFormatter.GetName(card)}': {CardTextFormatter.GetDescription(card)} Energy left: {energy}");
            }
        }

        [ContextMenu("Log Card Text")]
        private void LogCardText()
        {
            if (card == null)
            {
                Debug.LogWarning("Card is not assigned.");
                return;
            }

            Debug.Log($"{CardTextFormatter.GetName(card)}: {CardTextFormatter.GetDescription(card)}");
        }

    }
}
