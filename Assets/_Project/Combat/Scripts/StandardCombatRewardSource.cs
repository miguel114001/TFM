using System;
using System.Collections.Generic;
using AnadaEterna.Cards;
using AnadaEterna.Core;

namespace AnadaEterna.Combat
{
    public class StandardCombatRewardSource : ICombatRewardSource
    {
        private const int CardChoiceCount = 3;
        private readonly RunSeed seed;
        private readonly int combatIndex;

        public StandardCombatRewardSource(RunSeed seed, int combatIndex)
        {
            if (combatIndex < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(combatIndex), combatIndex, "Index out of range");
            }
            this.seed = seed;
            this.combatIndex = combatIndex;
        }

        public CombatReward GetReward(CombatController controller)
        {
            if (controller == null)
            {
                throw new ArgumentNullException(nameof(controller));
            }

            int gold = 0;
            foreach (CombatEnemy enemy in controller.Enemies)
            {
                gold += enemy.Data.GoldReward;
            }
            return new CombatReward(gold, this.DrawCardChoices(controller.PlayerData.CardPool));
        }

        //The stream is created on every call, not kept, so the same call always starts from the same sequence
        private List<CardData> DrawCardChoices(CardPoolData pool)
        {
            if (pool == null)
            {
                return new List<CardData>();
            }

            RandomStream stream = this.seed.CreateStream(CombatSetup.RewardContext, this.combatIndex);
            return pool.Draw(stream, CardChoiceCount);
        }
    }
}
