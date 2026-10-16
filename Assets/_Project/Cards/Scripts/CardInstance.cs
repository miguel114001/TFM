using System.Collections.Generic;

namespace AnadaEterna.Cards
{
    public class CardInstance
    {
        private readonly CardData data;
        public CardData Data => data;
        public int CardCost => data.CardCost;
        public IReadOnlyList<EffectEntry> EffectEntries => data.EffectEntries;
        public bool RequiresSelection => data.RequiresSelection;

        public CardInstance(CardData data)
        {
            if(data == null)
            {
                throw new System.ArgumentNullException(nameof(data), "CardData cannot be null.");
            }
            this.data = data;
        }
    }
}
