using System;
using AnadaEterna.Cards;

namespace AnadaEterna.Combat
{
    public sealed class CombatOutcome
    {
        private readonly CombatResult result;
        private readonly int finalHealth;
        private readonly int goldClaimed;
        private readonly CardData cardClaimed;
        private readonly bool relicClaimed;
        public CombatResult Result => this.result;
        public int FinalHealth => this.finalHealth;
        public int GoldClaimed => this.goldClaimed;
        public CardData CardClaimed => this.cardClaimed;
        public bool RelicClaimed => this.relicClaimed;

        public CombatOutcome(CombatResult result, int finalHealth, int goldClaimed, CardData cardClaimed, bool relicClaimed = false)
        {
            //A finished combat always has a result
            if(result == CombatResult.None)
            {
                throw new ArgumentOutOfRangeException(nameof(result), result, "The result of a finished combat cannot be None.");
            }
            if(finalHealth < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(finalHealth), finalHealth, "Final health cannot be negative.");
            }
            if(goldClaimed < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(goldClaimed), goldClaimed, "Gold claimed cannot be negative.");
            }

            this.result = result;
            this.finalHealth = finalHealth;
            this.goldClaimed = goldClaimed;
            this.cardClaimed = cardClaimed;
            this.relicClaimed = relicClaimed;
        }
    }
}
