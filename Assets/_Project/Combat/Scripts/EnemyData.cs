using System.Collections.Generic;
using UnityEngine;
using AnadaEterna.Core;

namespace AnadaEterna.Combat
{
    [CreateAssetMenu(fileName = "Enemy_New", menuName = "AnadaEterna/Combat/EnemyData")]
    public class EnemyData : ScriptableObject
    {
        [SerializeField, Min(1)] private int maxHealth = 20;
        [SerializeField] private List<EnemyActionData> actions = new List<EnemyActionData>();
        [SerializeField] private EnemyBehaviourData behaviour;
        [SerializeField] private string enemyNameKey;
        [SerializeField] private Sprite enemySprite;
        [SerializeField, Min(0)] private int goldReward = 0;

        public int MaxHealth => this.maxHealth;
        public IReadOnlyList<EnemyActionData> Actions => this.actions;
        public EnemyBehaviourData Behaviour => this.behaviour;
        public string EnemyNameKey => this.enemyNameKey;
        public Sprite EnemySprite => this.enemySprite;
        public int GoldReward => this.goldReward;

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(this.enemyNameKey))
            {
                Debug.LogWarning($"Enemy '{name}' has an empty name key.", this);
            }
            else if (!TextTable.Contains(this.enemyNameKey))
            {
                Debug.LogWarning($"Enemy '{name}': key '{this.enemyNameKey}' was not found in the text table.", this);
            }
        }

    }
}
