using UnityEngine;
using AnadaEterna.Cards;

namespace AnadaEterna.Combat
{
    public interface ICombatRelic
    {
        bool OnCombatStart(RelicCombatContext context);
        bool OnCardPlayed(RelicCombatContext context, CardInstance card);
    }
}
