using UnityEngine;
using System;
using AnadaEterna.Core;
using System.Collections.Generic;

namespace AnadaEterna.Combat
{
    public class CombatCharacter : ICharacter
    {
        private const int WeakDamagePercent = 75;
        private const int VulnerableDamagePercent = 150;

        private readonly int maxHealth;
        private int currentHealth;
        private int shield = 0;
        private readonly Dictionary<StatusType, int> statusTurns = new Dictionary<StatusType, int>();
        public int CurrentHealth => this.currentHealth;
        public int MaxHealth => this.maxHealth;
        public bool IsAlive => this.CurrentHealth > 0;
        public int Shield => this.shield;
 
        //Raised after the current health has changed
        public event Action<CombatCharacter> HealthChanged;
        //Raised after the shield has changed
        public event Action<CombatCharacter> ShieldChanged;
        //Raised after any status changed
        public event Action<CombatCharacter> StatusChanged;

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

        public int GetStatusTurns(StatusType statusType)
        {
            if (this.statusTurns.TryGetValue(statusType, out int turns))
            {
                return turns;
            }
            return 0;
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
            int absorbedDamage = Math.Min(this.shield, damage);
            if(absorbedDamage > 0)
            {
                this.shield -= absorbedDamage;
                ShieldChanged?.Invoke(this);
            }
            int remainingDamage = damage - absorbedDamage;
            if(remainingDamage == 0)
            {
                return;
            }
            this.currentHealth = Math.Max(0, this.currentHealth - remainingDamage);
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
                HealthChanged?.Invoke(this);
            }
        }

        //Hook called by the CombatController at the start of this character's turn
        public void OnTurnStart()
        {
            //lo llama CombatCOntroller al inicio del turno
            if(!this.IsAlive)
            {
                return;
            }
            if(this.shield > 0)
            {
                this.shield = 0;
                ShieldChanged?.Invoke(this);
            }
        }

        //Hook called by the CombatController at the end of this character's turn
        public void OnTurnEnd()
        {
            //lo llama CombatController al final del turno
            if(!this.IsAlive)
            {
                return;
            }
            bool hasStatusChanged = false;
            // Iterate over a copy of the keys: the dictionary is modified inside the loop.
            List<StatusType> statuses = new List<StatusType>(this.statusTurns.Keys);
            foreach (StatusType status in statuses)
            {
                int remainingTurns = this.statusTurns[status] - 1;
                if (remainingTurns <= 0)
                {
                    this.statusTurns.Remove(status);
                }
                else
                {
                    this.statusTurns[status] = remainingTurns;
                }
                hasStatusChanged = true;
            }
            if (hasStatusChanged)
            {
                StatusChanged?.Invoke(this);
            }
        }

        public void GainShield(int amount)
        {
            if(amount == 0)
            {
                return;
            }
            if(amount < 0)
            {
                Debug.LogWarning($"GainShield called with negative amount value: {amount}.");
                return;
            }
            if(!this.IsAlive)
            {
                return;
            }
            this.shield += amount;
            ShieldChanged?.Invoke(this);
        }

        public void ApplyStatusEffect(StatusType status, int turns)
        {
            if(status == StatusType.None)
            {
                Debug.LogWarning("ApplyStatusEffect called with StatusType.None.");
                return;
            }
            if(turns <= 0)
            {
                Debug.LogWarning($"ApplyStatusEffect called with non-positive turns value: {turns}.");
                return;
            }
            if(!this.IsAlive)
            {
                return;
            }
            this.statusTurns[status] = GetStatusTurns(status) + turns;
            StatusChanged?.Invoke(this);
        }

        public int ModifyOutgoingDamage(int damage)
        {
            if(damage <= 0)
            {
                return damage;
            }
            if(GetStatusTurns(StatusType.Weak) > 0)
            {
                damage = (damage * WeakDamagePercent) / 100;
            }
            return damage;
        }

        public int ModifyIncomingDamage(int damage)
        {
            if(damage <= 0)
            {
                return damage;
            }
            if(GetStatusTurns(StatusType.Vulnerable) > 0)
            {
                damage = (damage * VulnerableDamagePercent) / 100;
            }
            return damage;
        }
        
    }
}
