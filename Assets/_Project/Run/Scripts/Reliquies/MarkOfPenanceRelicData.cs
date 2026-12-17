using AnadaEterna.Cards;
using AnadaEterna.Combat;
using UnityEngine;

namespace AnadaEterna.Run
{
    [CreateAssetMenu(fileName = "Relic_MarkOfPenance", menuName = "AnadaEterna/Run/Relics/Mark of Penance")]
    public class MarkOfPenanceRelicData : RelicData
    {
        [SerializeField, Min(1)] private int shield = 4;

        public override bool OnCardPlayed(RelicCombatContext context, CardInstance card)
        {
           if(card == null || card.Data == null || !card.Data.IsCursed || !context.Player.IsAlive)
            {
                return false;
            }
            context.Player.GainShield(this.shield);
            return true;
        }
        public override string FormatDescription(string template)
        {
            return template.Replace("{shield}", this.shield.ToString());
        }
    }
}
