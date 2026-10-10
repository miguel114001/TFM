using AnadaEterna.Core;
using UnityEngine;

namespace AnadaEterna.Combat
{
    public class ProvisionalCharacter : MonoBehaviour, ICharacter
    {
        [SerializeField] private int maxHealth = 20;
        private int currentHealth;
        public int CurrentHealth => this.currentHealth;
        public bool IsAlive => this.currentHealth > 0;

        private void Awake()
        {
            this.currentHealth = this.maxHealth;
        }

        public void TakeDamage(int damage)
        {
            this.currentHealth -= damage;
            if (this.currentHealth < 0)
            {
                this.currentHealth = 0;
            }
            Debug.Log($"{this.name} took {damage} damage. Health: {this.currentHealth}/{this.maxHealth}", this);
        }

        public void Heal(int amount)
        {
            this.currentHealth += amount;
            if (this.currentHealth > this.maxHealth)
            {
                this.currentHealth = this.maxHealth;
            }
            Debug.Log($"{this.name} healed {amount}. Health: {this.currentHealth}/{this.maxHealth}", this);
        }

        [ContextMenu("Hurt self")]
        public void HurtSelf()
        {
            this.TakeDamage(10);
        }

    }
}
