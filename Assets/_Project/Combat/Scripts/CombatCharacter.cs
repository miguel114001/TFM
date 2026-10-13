using UnityEngine;
using System;
using AnadaEterna.Core;

namespace AnadaEterna.Combat
{
    public class CombatCharacter : ICharacter
    {
        private readonly int maxHealth;
        private int currentHealth;
        public int CurrentHealth => this.currentHealth;
        public int MaxHealth => this.maxHealth;
        public bool IsAlive => this.CurrentHealth > 0;

        //Raised after the current health has changed
        public event Action<CombatCharacter> HealthChanged;

        //Raised once, when the health reaches 0, right after HealthChanged.
        public event Action<CombatCharacter> Died;

        public CombatCharacter(int maxHealth)
        {
            if (maxHealth <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxHealth), "maxHealth must be greater than zero.");
            }
            this.maxHealth = maxHealth;
            this.currentHealth = maxHealth;
        }

        public void TakeDamage(int damage)
        {
            if(damage == 0)
            {
                return;
            }
            if(damage < 0)
            {
                Debug.LogWarning($"TakeDamage called with negative damage value: {damage}. Use Heal() instead.");
                return;
            }
            if(!this.IsAlive)
            {
                return;
            }
            this.currentHealth = Math.Max(0, this.currentHealth - damage);
            //Debug.Log($"took {damage} damage. Health: {this.CurrentHealth}/{this.maxHealth}");
            HealthChanged?.Invoke(this);
            if (!this.IsAlive)
            {
                Died?.Invoke(this);
            }
        }

        public void Heal(int amount)
        {
            if(amount == 0)
            {
                return;
            }
            if(amount < 0)
            {
                Debug.LogWarning($"Heal called with negative amount value: {amount}. Use TakeDamage() instead.");
                return;
            }
            if(!this.IsAlive)
            {
                return;
            }
            int healed = Math.Min(amount, maxHealth - currentHealth);
            if(healed > 0)
            {
                this.currentHealth += healed;
                //Debug.Log($"healed {healed}. Health: {this.CurrentHealth}/{this.MaxHealth}");
                HealthChanged?.Invoke(this);
            }
        }
    }
}
