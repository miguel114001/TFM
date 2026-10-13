using AnadaEterna.Core;
using UnityEngine;

namespace AnadaEterna.Combat
{
    public class ProvisionalCharacter : MonoBehaviour, ICharacter
    {
        [SerializeField] private int maxHealth = 20;
        public int CurrentHealth { get; private set; }
        public int MaxHealth => this.maxHealth;
        public bool IsAlive => this.CurrentHealth > 0;

        private void Awake()
        {
            this.CurrentHealth = this.maxHealth;
        }

        public void TakeDamage(int damage)
        {
            this.CurrentHealth -= damage;
            if (this.CurrentHealth < 0)
            {
                this.CurrentHealth = 0;
            }
            Debug.Log($"{this.name} took {damage} damage. Health: {this.CurrentHealth}/{this.maxHealth}", this);
        }

        public void Heal(int amount)
        {
            this.CurrentHealth += amount;
            if (this.CurrentHealth > this.maxHealth)
            {
                this.CurrentHealth = this.maxHealth;
            }
            Debug.Log($"{this.name} healed {amount}. Health: {this.CurrentHealth}/{this.maxHealth}", this);
        }

        [ContextMenu("Hurt self")]
        public void HurtSelf()
        {
            this.TakeDamage(10);
        }

    }
}
